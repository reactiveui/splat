// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;

namespace Splat;

/// <summary>Reads an encoded image from a stream into memory, refusing streams larger than a byte limit.</summary>
/// <remarks>Splat.SkiaSharp compiles this file too, so both loaders enforce the limit the same way.</remarks>
internal static class EncodedImageReader
{
    /// <summary>The largest encoded image, in bytes, read from a stream (128 MiB).</summary>
    internal const int DefaultMaxEncodedBytes = 128 * 1024 * 1024;

    /// <summary>The largest byte array the runtime allows, the value of <c>Array.MaxLength</c>, which .NET Framework lacks.</summary>
    private const int MaxArrayLength = 0x7FFF_FFC7;

    /// <summary>How much the buffer grows by each time it fills.</summary>
    private const int GrowthFactor = 2;

    /// <summary>The smallest buffer read into when the stream does not report its length.</summary>
    private const int ChunkSize = 81_920;

    /// <summary>Reads the rest of <paramref name="source"/>, failing once more than <paramref name="maxBytes"/> have been read.</summary>
    /// <param name="source">The stream to read.</param>
    /// <param name="maxBytes">The most bytes the stream may hold.</param>
    /// <param name="cancellationToken">Cancellation for reading the stream.</param>
    /// <returns>The bytes read, at the start of a buffer that may be longer.</returns>
    /// <exception cref="InvalidDataException">Thrown when the stream holds more than <paramref name="maxBytes"/>.</exception>
    /// <remarks>
    /// A stream's reported length can be wrong and an endless stream reports none, so the limit is enforced on the
    /// bytes actually read rather than trusted from <see cref="Stream.Length"/>.
    /// </remarks>
    internal static async Task<ArraySegment<byte>> ReadAsync(Stream source, long maxBytes, CancellationToken cancellationToken)
    {
        ArgumentExceptionHelper.ThrowIfNull(source);

        // An array cannot hold more than MaxArrayLength bytes, and one byte past the limit must fit to notice a stream
        // is too large, so the limit never exceeds one less than that.
        var limit = (int)Math.Min(maxBytes, MaxArrayLength - 1L);
        var expected = source.CanSeek ? Math.Max(0L, source.Length - source.Position) : 0L;
        if (expected > limit)
        {
            throw TooLarge(limit);
        }

        // The buffer never grows past limit + 1 bytes, and a read that takes the total past the limit throws below,
        // so a full buffer always has room to grow.
        var capacityLimit = limit + 1;
        var buffer = new byte[(int)Math.Min(Math.Max(expected + 1, ChunkSize), capacityLimit)];
        var length = 0;

        while (true)
        {
            if (length == buffer.Length)
            {
                Array.Resize(ref buffer, (int)Math.Min((long)buffer.Length * GrowthFactor, capacityLimit));
            }

            var read = await ReadChunkAsync(source, buffer, length, cancellationToken).ConfigureAwait(false);
            if (read == 0)
            {
                break;
            }

            length += read;
            if (length > limit)
            {
                throw TooLarge(limit);
            }
        }

        // Callers copy the bytes into native memory, so trimming the buffer here would only add a copy.
        return new(buffer, 0, length);
    }

    /// <summary>Creates the exception reported when an encoded image is larger than the limit.</summary>
    /// <param name="maxBytes">The limit that was passed.</param>
    /// <returns>The exception to throw.</returns>
    internal static InvalidDataException TooLarge(long maxBytes) =>
        new($"The encoded image is larger than the {maxBytes} byte limit.");

    /// <summary>Reads from <paramref name="source"/> into the unused tail of <paramref name="buffer"/>.</summary>
    /// <param name="source">The stream to read.</param>
    /// <param name="buffer">The buffer being filled.</param>
    /// <param name="offset">Where the unused tail of the buffer starts.</param>
    /// <param name="cancellationToken">Cancellation for the read.</param>
    /// <returns>The number of bytes read; zero at the end of the stream.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Task<int> ReadChunkAsync(Stream source, byte[] buffer, int offset, CancellationToken cancellationToken) =>
#if NET
        source.ReadAsync(buffer.AsMemory(offset), cancellationToken).AsTask();
#else
        source.ReadAsync(buffer, offset, buffer.Length - offset, cancellationToken);
#endif
}
