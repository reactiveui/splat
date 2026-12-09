// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;

namespace Splat.Tests;

/// <summary>Verifies <c>EncodedImageReader</c> stops reading once a stream passes its byte limit.</summary>
/// <remarks>Splat.SkiaSharp compiles the same internal type, so a cref to it is ambiguous here.</remarks>
public sealed class EncodedImageReaderTests
{
    /// <summary>The byte limit the tests read with.</summary>
    private const int Limit = 16;

    /// <summary>Verifies a stream within the limit is read in full.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ReadAsyncReturnsAStreamWithinTheLimit()
    {
        byte[] content = [1, 2, 3, 4];
        await using var source = new MemoryStream(content);

        var read = await EncodedImageReader.ReadAsync(source, Limit, CancellationToken.None);

        await Assert.That(read.AsSpan().SequenceEqual(content)).IsTrue();
    }

    /// <summary>Verifies a seekable stream larger than the limit is refused.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ReadAsyncRejectsASeekableStreamLargerThanTheLimit()
    {
        await using var source = new MemoryStream(new byte[Limit + 1]);

        await Assert.That(async () => await EncodedImageReader.ReadAsync(source, Limit, CancellationToken.None))
            .Throws<InvalidDataException>();
    }

    /// <summary>Verifies an endless stream is refused once it passes the limit.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ReadAsyncRejectsAnEndlessStream()
    {
        await using var source = new EndlessStream();

        await Assert.That(async () => await EncodedImageReader.ReadAsync(source, Limit, CancellationToken.None))
            .Throws<InvalidDataException>();
    }

    /// <summary>Verifies a stream that does not report its length is read in full when it needs the buffer to grow.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ReadAsyncGrowsTheBufferForANonSeekableStreamWithinTheLimit()
    {
        // Several times the 80 KiB first read, so the buffer has to grow more than once.
        const int ContentLength = 300_000;
        var content = new byte[ContentLength];
        for (var i = 0; i < content.Length; i++)
        {
            content[i] = (byte)i;
        }

        await using var source = new NonSeekableStream(content);

        var read = await EncodedImageReader.ReadAsync(source, ContentLength, CancellationToken.None);

        await Assert.That(read.AsSpan().SequenceEqual(content)).IsTrue();
    }

    /// <summary>Verifies a stream that does not report its length is refused once it passes the limit.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ReadAsyncRejectsANonSeekableStreamOneBytePastTheLimit()
    {
        const int ContentLength = 200_000;
        await using var source = new NonSeekableStream(new byte[ContentLength + 1]);

        await Assert.That(async () => await EncodedImageReader.ReadAsync(source, ContentLength, CancellationToken.None))
            .Throws<InvalidDataException>();
    }

    /// <summary>A read-only stream over fixed content that hides its length, as a network stream does.</summary>
    /// <param name="content">The bytes the stream returns.</param>
    private sealed class NonSeekableStream(byte[] content) : Stream
    {
        /// <summary>The number of bytes already returned.</summary>
        private int _position;

        /// <inheritdoc />
        public override bool CanRead => true;

        /// <inheritdoc />
        public override bool CanSeek => false;

        /// <inheritdoc />
        public override bool CanWrite => false;

        /// <inheritdoc />
        public override long Length => throw new NotSupportedException();

        /// <inheritdoc />
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        /// <inheritdoc />
        public override void Flush()
        {
        }

        /// <inheritdoc />
        public override int Read(byte[] buffer, int offset, int count)
        {
            var copied = Math.Min(count, content.Length - _position);
            Array.Copy(content, _position, buffer, offset, copied);
            _position += copied;
            return copied;
        }

        /// <inheritdoc />
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        /// <inheritdoc />
        public override void SetLength(long value) => throw new NotSupportedException();

        /// <inheritdoc />
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }

    /// <summary>A read-only, non-seekable stream that never ends.</summary>
    private sealed class EndlessStream : Stream
    {
        /// <inheritdoc />
        public override bool CanRead => true;

        /// <inheritdoc />
        public override bool CanSeek => false;

        /// <inheritdoc />
        public override bool CanWrite => false;

        /// <inheritdoc />
        public override long Length => throw new NotSupportedException();

        /// <inheritdoc />
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        /// <inheritdoc />
        public override void Flush()
        {
        }

        /// <inheritdoc />
        public override int Read(byte[] buffer, int offset, int count) => count;

        /// <inheritdoc />
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

        /// <inheritdoc />
        public override void SetLength(long value) => throw new NotSupportedException();

        /// <inheritdoc />
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
    }
}
