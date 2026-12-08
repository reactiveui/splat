// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using CsCheck;
using SkiaSharp;

namespace Splat.SkiaSharp.Tests;

/// <summary>Tests decode geometry and consistent results for memory and stream inputs.</summary>
public sealed partial class SkiaBitmapLoaderTests
{
    /// <summary>Limits the encoded fixtures to small allocations.</summary>
    private const int LargestFixtureEdge = 48;

    /// <summary>A non-integer pixel request used to exercise truncation.</summary>
    private const float FractionalPixel = 0.5F;

    /// <summary>Samples PNG, JPEG and WebP, which are supported by the native test assets.</summary>
    private static readonly Gen<SKEncodedImageFormat> EncodedFormat =
        Gen.OneOf(SKEncodedImageFormat.Png, SKEncodedImageFormat.Jpeg, SKEncodedImageFormat.Webp);

    /// <summary>Checks that both entry points agree on valid, truncated and unrelated bytes.</summary>
    /// <param name="cancellationToken">Cancels between decodes.</param>
    /// <returns>A task that completes after sampling encoded images.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task StreamAndMemoryDecodersAgree(CancellationToken cancellationToken) =>
        Gen.Select(Gen.Int[1, LargestFixtureEdge], Gen.Int[1, LargestFixtureEdge], EncodedFormat, Gen.Byte.Array[0, LargestFixtureEdge])
            .SampleAsync(async sample =>
            {
                var (width, height, format, noise) = sample;
                var valid = TestImages.Encode(width, height, format);
                var cut = Math.Min(valid.Length - 1, noise.Length);
                byte[][] inputs = [valid, valid[..cut], [.. valid[..cut], .. noise], noise];
                var loader = new SkiaBitmapLoader();
                var target = SkiaBitmapLoader.ChooseTargetSize(new(width, height), height, width);
                foreach (var bytes in inputs)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    using var memory = loader.LoadFromMemory(bytes, height, width, cancellationToken);
                    await using var stream = new MemoryStream(bytes, writable: false);
                    using var streamed = await loader.Load(stream, height, width, cancellationToken);

                    await Assert.That((memory?.Width, memory?.Height)).IsEqualTo((streamed?.Width, streamed?.Height));
                    if (ReferenceEquals(bytes, valid))
                    {
                        await Assert.That((memory?.Width, memory?.Height)).IsEqualTo(((float?)target.Width, (float?)target.Height));
                    }
                }
            });

    /// <summary>Checks that new bitmaps truncate fractional sizes and reject invalid dimensions.</summary>
    /// <returns>A task that completes after sampling construction sizes.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CreateChecksDimensionsBeforeAllocating() =>
        Gen.Select(Gen.Int[0, LargestFixtureEdge], Gen.Int[0, LargestFixtureEdge]).SampleAsync(static async sample =>
        {
            var (width, height) = sample;
            var loader = new SkiaBitmapLoader();
            using var bitmap = loader.Create(width + FractionalPixel, height + FractionalPixel);
            await Assert.That((bitmap.Width, bitmap.Height)).IsEqualTo(((float)Math.Max(1, width), (float)Math.Max(1, height)));
            await Assert.That(() => loader.Create(0F, height + 1F)).Throws<ArgumentOutOfRangeException>();
            await Assert.That(() => loader.Create(width + 1F, -1F)).Throws<ArgumentOutOfRangeException>();
            await Assert.That(() => loader.Create(float.NaN, height + 1F)).Throws<ArgumentOutOfRangeException>();
            await Assert.That(() => loader.Create(width + 1F, float.NaN)).Throws<ArgumentOutOfRangeException>();
        });

    /// <summary>Checks the rounded aspect ratio against an independent scale estimate.</summary>
    /// <returns>A task that completes after sampling decode sizes.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task TargetFitsWithAtMostOnePixelOfRounding() =>
        Gen.Select(Gen.Int[1, LargestFixtureEdge], Gen.Int[1, LargestFixtureEdge], Gen.Int[0, LargestFixtureEdge], Gen.Int[0, LargestFixtureEdge])
            .SampleAsync(static async sample =>
            {
                var (width, height, horizontal, vertical) = sample;
                float? requestedWidth = horizontal == 0 ? null : horizontal + FractionalPixel;
                float? requestedHeight = vertical == 0 ? null : vertical + FractionalPixel;
                var source = new SKSizeI(width, height);
                var target = SkiaBitmapLoader.ChooseTargetSize(source, requestedWidth, requestedHeight);
                var limitWidth = requestedWidth is null ? double.PositiveInfinity : (double)horizontal / width;
                var limitHeight = requestedHeight is null ? double.PositiveInfinity : (double)vertical / height;
                var scale = Math.Min(limitWidth, limitHeight);
                var fitted = double.IsInfinity(scale) ? source : new(Math.Max(1, (int)(width * scale)), Math.Max(1, (int)(height * scale)));

                await Assert.That(Math.Abs(target.Width - fitted.Width) <= 1 && Math.Abs(target.Height - fitted.Height) <= 1).IsTrue();
                await Assert.That(target.Width >= 1 && target.Height >= 1).IsTrue();
                await Assert.That(horizontal == 0 || target.Width <= horizontal).IsTrue();
                await Assert.That(vertical == 0 || target.Height <= vertical).IsTrue();
                await Assert.That(SkiaBitmapLoader.ChooseTargetSize(source, null, null)).IsEqualTo(source);
                await Assert.That(SkiaBitmapLoader.ChooseTargetSize(source, float.NaN, 0F)).IsEqualTo(new(1, 1));
            });

    /// <summary>Checks that the origin matrix maps all corners bijectively onto the upright rectangle.</summary>
    /// <returns>A task that completes after sampling encoded dimensions and orientations.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task OriginMatrixPreservesAllFourCorners() =>
        Gen.Select(Gen.Int[1, LargestFixtureEdge], Gen.Int[1, LargestFixtureEdge], Gen.Int[-1, 10]).SampleAsync(static async sample =>
        {
            var (width, height, code) = sample;
            var origin = (SKEncodedOrigin)code;
            SKEncodedOrigin[] transposed = [SKEncodedOrigin.LeftTop, SKEncodedOrigin.RightTop, SKEncodedOrigin.RightBottom, SKEncodedOrigin.LeftBottom];
            var swap = transposed.Contains(origin);
            var (outputWidth, outputHeight) = swap ? (height, width) : (width, height);
            var matrix = SkiaBitmapLoader.CreateOriginMatrix(origin, width, height);
            SKPoint[] corners = [new(0, 0), new(width, 0), new(0, height), new(width, height)];
            var upright = new HashSet<SKPoint> { new(0, 0), new(outputWidth, 0), new(0, outputHeight), new(outputWidth, outputHeight) };

            await Assert.That(SkiaBitmapLoader.SwapsDimensions(origin)).IsEqualTo(swap);
            await Assert.That(upright.SetEquals(corners.Select(matrix.MapPoint))).IsTrue();
            if (!Enum.IsDefined(origin))
            {
                await Assert.That(matrix).IsEqualTo(SKMatrix.Identity);
            }
        });
}
