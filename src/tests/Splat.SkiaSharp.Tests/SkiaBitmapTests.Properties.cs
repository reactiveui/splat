// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.SkiaSharp.Tests;

/// <summary>Tests encoder quality and dimensions across a PNG round trip.</summary>
public sealed partial class SkiaBitmapTests
{
    /// <summary>The number of quality steps per unit.</summary>
    private const float QualitySteps = 10F;

    /// <summary>Checks usable PNG output even for non-finite and out-of-range quality.</summary>
    /// <param name="cancellationToken">Cancels before decoding the result.</param>
    /// <returns>A task that completes after sampling image dimensions and quality.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task PngRoundTripPreservesDimensions(CancellationToken cancellationToken) =>
        Gen.Select(Gen.Int[1, 32], Gen.Int[1, 32], Gen.OneOf(Gen.OneOf(float.NaN, float.PositiveInfinity, float.NegativeInfinity), Gen.Int[-20, 20].Select(static value => value / QualitySteps)))
            .SampleAsync(async sample =>
            {
                var (width, height, quality) = sample;
                using var bitmap = new SkiaBitmap(TestImages.CreateCornerMarked(width, height));
                await using var output = new MemoryStream();
                await bitmap.Save(CompressedBitmapFormat.Png, quality, output);
                using var decoded = new SkiaBitmapLoader().LoadFromMemory(output.ToArray(), null, null, cancellationToken);
                await Assert.That((decoded?.Width, decoded?.Height)).IsEqualTo(((float?)width, (float?)height));
            });
}
