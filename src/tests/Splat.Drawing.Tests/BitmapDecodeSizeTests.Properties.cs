// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests;

/// <summary>Checks platform-independent sizing and orientation arithmetic.</summary>
public sealed partial class BitmapDecodeSizeTests
{
    /// <summary>The additional fraction the size calculation must discard.</summary>
    private const float FractionalPixel = 0.5F;

    /// <summary>The multiplier to reach the next larger power of two.</summary>
    private const long NextSampleFactor = 2L;

    /// <summary>Mixes edge cases with small and large measurable pixel counts.</summary>
    private static readonly Gen<int> PixelCount = Gen.OneOf(Gen.OneOf(-1, 0, 1, int.MaxValue), Gen.Int[2, 4096], Gen.Int[1, int.MaxValue]);

    /// <summary>Mixes ordinary requests with missing and non-finite dimensions.</summary>
    private static readonly Gen<float?> RequestedEdge = Gen.OneOf(
        Gen.OneOf<float?>(null, 0F, -1F, FractionalPixel, int.MaxValue, float.NaN, float.PositiveInfinity, float.NegativeInfinity),
        Gen.Int[1, 4096].Select(static value => (float?)(value + FractionalPixel)));

    /// <summary>Checks that the binding edge is honored and the other edge follows the source proportions.</summary>
    /// <returns>A task that completes after sampling sizes.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task FittedSizeUsesTheBindingEdge() =>
        Gen.Select(PixelCount, PixelCount, RequestedEdge, RequestedEdge).SampleAsync(static async sample =>
        {
            var (width, height, desiredWidth, desiredHeight) = sample;
            var fitted = BitmapDecodeSize.ChooseFittedSize(width, height, desiredWidth, desiredHeight);
            var thumbnail = BitmapDecodeSize.ChooseThumbnailPixelSize(width, height, desiredWidth, desiredHeight);
            if (width <= 0 || height <= 0 || (desiredWidth is null && desiredHeight is null))
            {
                await Assert.That(fitted).IsNull();
                await Assert.That(thumbnail).IsNull();
                return;
            }

            var maxWidth = WholePixels(desiredWidth);
            var maxHeight = WholePixels(desiredHeight);
            var widthBinds = desiredHeight is null || (desiredWidth is not null && (decimal)maxWidth / width <= (decimal)maxHeight / height);
            var expected = widthBinds
                ? (maxWidth, (int)Math.Clamp((long)maxWidth * height / width, 1, int.MaxValue))
                : ((int)Math.Clamp((long)maxHeight * width / height, 1, int.MaxValue), maxHeight);

            await Assert.That(fitted).IsEqualTo(expected);
            await Assert.That(thumbnail).IsEqualTo(Math.Max(expected.Item1, expected.Item2));
        });

    /// <summary>Checks that a power-of-two sample is maximal without shrinking below the target.</summary>
    /// <returns>A task that completes after sampling source and target sizes.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task SampleSizeIsTheLargestUsablePowerOfTwo() =>
        Gen.Select(PixelCount, PixelCount, PixelCount, PixelCount).SampleAsync(static async sample =>
        {
            var (width, height, targetWidth, targetHeight) = sample;
            var factor = BitmapDecodeSize.ChooseSampleSize(width, height, targetWidth, targetHeight);
            if (width <= 0 || height <= 0 || targetWidth <= 0 || targetHeight <= 0)
            {
                await Assert.That(factor).IsEqualTo(1);
                return;
            }

            var largestUsableFactor = Math.Max(1, Math.Min(width / targetWidth, height / targetHeight));
            await Assert.That(factor > 0 && (factor & (factor - 1)) == 0).IsTrue();
            await Assert.That(factor <= largestUsableFactor && NextSampleFactor * factor > largestUsableFactor).IsTrue();
        });

    /// <summary>Checks that the four transposing EXIF orientations swap the edges and applying them twice restores them.</summary>
    /// <returns>A task that completes after sampling orientation codes.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task OrientationOnlyTransposesTheDefinedCodes() =>
        Gen.Select(PixelCount, PixelCount, Gen.Int[0, 10]).SampleAsync(static async sample =>
        {
            var (width, height, orientation) = sample;
            var actual = BitmapDecodeSize.OrientedPixelSize(width, height, orientation);
            int[] transposingCodes = [5, 6, 7, 8];
            await Assert.That(actual).IsEqualTo(transposingCodes.Contains(orientation) ? (height, width) : (width, height));
            await Assert.That(BitmapDecodeSize.OrientedPixelSize(actual.Width, actual.Height, orientation)).IsEqualTo((width, height));
        });

    /// <summary>Converts a requested bound to a whole pixel count for the size model.</summary>
    /// <param name="requested">The optional requested dimension.</param>
    /// <returns>The clamped whole pixel count, or an unbounded edge if missing.</returns>
    private static int WholePixels(float? requested) => requested switch
    {
        null => int.MaxValue,
        float.NaN => 1,
        { } value => (int)Math.Clamp((double)value, 1, int.MaxValue),
    };
}
