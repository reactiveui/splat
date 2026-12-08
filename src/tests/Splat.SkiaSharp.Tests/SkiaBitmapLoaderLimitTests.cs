// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;

using SkiaSharp;

namespace Splat.SkiaSharp.Tests;

/// <summary>Verifies <see cref="SkiaBitmapLoader"/> refuses images larger than its byte limits before allocating them.</summary>
public sealed class SkiaBitmapLoaderLimitTests
{
    /// <summary>The width of the images the tests decode.</summary>
    private const int SourceWidth = 400;

    /// <summary>The height of the images the tests decode.</summary>
    private const int SourceHeight = 200;

    /// <summary>An encoded-byte limit far smaller than any test image.</summary>
    private const long TinyEncodedLimit = 16;

    /// <summary>A decoded-byte limit smaller than the full-size test image's pixels.</summary>
    private const long SmallDecodedLimit = 100_000;

    /// <summary>How many full-size copies of the decoded pixels the within-limits test allows for.</summary>
    private const int BudgetHeadroom = 2;

    /// <summary>A width far larger than the source, used to ask for an upscale past the decoded limit.</summary>
    private const float HugeWidth = 100_000F;

    /// <summary>Verifies a seekable stream larger than the encoded limit is refused.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LoadRejectsAStreamLargerThanTheEncodedLimit()
    {
        var loader = new SkiaBitmapLoader(SkiaBitmapLoaderTestSampling.Default, TinyEncodedLimit, SkiaBitmapLoader.DefaultMaxDecodedBytes);
        await using var source = TestImages.OpenStream(SourceWidth, SourceHeight, SKEncodedImageFormat.Png);

        await Assert.That(async () => await loader.Load(source, null, null)).Throws<InvalidDataException>();
    }

    /// <summary>Verifies an endless stream that reports no length is refused once it passes the encoded limit.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LoadRejectsAnEndlessStreamOnceItPassesTheEncodedLimit()
    {
        var loader = new SkiaBitmapLoader(SkiaBitmapLoaderTestSampling.Default, TinyEncodedLimit, SkiaBitmapLoader.DefaultMaxDecodedBytes);
        await using var source = new EndlessStream();

        await Assert.That(async () => await loader.Load(source, null, null)).Throws<InvalidDataException>();
    }

    /// <summary>Verifies memory larger than the encoded limit is refused.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LoadFromMemoryRejectsMemoryLargerThanTheEncodedLimit()
    {
        var loader = new SkiaBitmapLoader(SkiaBitmapLoaderTestSampling.Default, TinyEncodedLimit, SkiaBitmapLoader.DefaultMaxDecodedBytes);
        var encoded = TestImages.Encode(SourceWidth, SourceHeight, SKEncodedImageFormat.Png);

        await Assert.That(() => loader.LoadFromMemory(encoded, null, null)).Throws<InvalidDataException>();
    }

    /// <summary>Verifies an image whose decoded pixels exceed the decoded limit is refused.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LoadRejectsAnImageWhosePixelsExceedTheDecodedLimit()
    {
        var loader = new SkiaBitmapLoader(SkiaBitmapLoaderTestSampling.Default, SkiaBitmapLoader.DefaultMaxEncodedBytes, SmallDecodedLimit);
        await using var source = TestImages.OpenStream(SourceWidth, SourceHeight, SKEncodedImageFormat.Png);

        await Assert.That(async () => await loader.Load(source, null, null)).Throws<InvalidDataException>();
    }

    /// <summary>Verifies a requested size that would exceed the decoded limit is refused.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LoadRejectsAnUpscalePastTheDecodedLimit()
    {
        var loader = new SkiaBitmapLoader();
        await using var source = TestImages.OpenStream(SourceWidth, SourceHeight, SKEncodedImageFormat.Png);

        await Assert.That(async () => await loader.Load(source, HugeWidth, null)).Throws<InvalidDataException>();
    }

    /// <summary>Verifies an image within both limits still loads.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LoadAcceptsAnImageWithinTheLimits()
    {
        var encoded = TestImages.Encode(SourceWidth, SourceHeight, SKEncodedImageFormat.Png);
        var loader = new SkiaBitmapLoader(SkiaBitmapLoaderTestSampling.Default, encoded.Length, (long)SourceWidth * SourceHeight * sizeof(int) * BudgetHeadroom);
        await using var source = new MemoryStream(encoded);

        using var bitmap = await loader.Load(source, null, null);

        await Assert.That(bitmap).IsNotNull();
    }

    /// <summary>Verifies a cancelled token stops the stream read.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LoadWithACancelledTokenThrows()
    {
        var loader = new SkiaBitmapLoader();
        await using var source = TestImages.OpenStream(SourceWidth, SourceHeight, SKEncodedImageFormat.Png);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.That(async () => await loader.Load(source, null, null, cancellation.Token)).Throws<OperationCanceledException>();
    }

    /// <summary>Verifies the limits must be positive and the encoded limit must fit in an array.</summary>
    /// <param name="maxEncodedBytes">The encoded-byte limit.</param>
    /// <param name="maxDecodedBytes">The decoded-byte limit.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Arguments(0L, 1L)]
    [Arguments(1L, 0L)]
    [Arguments(-1L, 1L)]
    [Arguments(long.MaxValue, 1L)]
    public async Task ConstructorRejectsInvalidLimits(long maxEncodedBytes, long maxDecodedBytes) =>
        await Assert.That(() => new SkiaBitmapLoader(SkiaBitmapLoaderTestSampling.Default, maxEncodedBytes, maxDecodedBytes))
            .Throws<ArgumentOutOfRangeException>();

    /// <summary>Verifies the default constructor applies the default limits.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DefaultConstructorUsesTheDefaultLimits()
    {
        var loader = new SkiaBitmapLoader();

        using (Assert.Multiple())
        {
            await Assert.That(loader.MaxEncodedBytes).IsEqualTo(SkiaBitmapLoader.DefaultMaxEncodedBytes);
            await Assert.That(loader.MaxDecodedBytes).IsEqualTo(SkiaBitmapLoader.DefaultMaxDecodedBytes);
        }
    }

    /// <summary>The sampling the tests construct loaders with.</summary>
    private static class SkiaBitmapLoaderTestSampling
    {
        /// <summary>Gets linear sampling, matching the loader's default.</summary>
        internal static SKSamplingOptions Default { get; } = new(SKFilterMode.Linear, SKMipmapMode.Linear);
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
