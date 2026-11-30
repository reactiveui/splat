// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests;

/// <summary>Property-based tests for the size math extension methods.</summary>
public partial class SizeMathExtensionsTests
{
    /// <summary>The largest dimension magnitude generated; whole numbers this small are exact as <see cref="float"/>.</summary>
    private const int DimensionLimit = 1000;

    /// <summary>Generates sizes with whole-number dimensions.</summary>
    private static readonly Gen<SizeF> SizeGen = Gen.Select(
        Gen.Int[-DimensionLimit, DimensionLimit],
        Gen.Int[-DimensionLimit, DimensionLimit],
        static (width, height) => new SizeF(width, height));

    /// <summary>Verifies scaling multiplies each dimension and scaling by one changes nothing.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ScaledByMultipliesEachDimension(CancellationToken cancellationToken) =>
        Gen.Select(SizeGen, Gen.Int[-DimensionLimit, DimensionLimit]).SampleAsync(async pair =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (size, factor) = pair;
            var scaled = size.ScaledBy(factor);

            await Assert.That(scaled.Width).IsEqualTo(size.Width * factor);
            await Assert.That(scaled.Height).IsEqualTo(size.Height * factor);
            await Assert.That(size.ScaledBy(1.0F)).IsEqualTo(size);
        });

    /// <summary>Verifies WithinEpsilonOf is symmetric, true only for a positive epsilon against itself, and matches the point distance rule.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task WithinEpsilonOfIsSymmetricAndMatchesPointDistance(CancellationToken cancellationToken) =>
        Gen.Select(SizeGen, SizeGen, Gen.Int[0, DimensionLimit]).SampleAsync(async triple =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (first, second, epsilon) = triple;
            var firstPoint = new PointF(first.Width, first.Height);
            var secondPoint = new PointF(second.Width, second.Height);

            await Assert.That(first.WithinEpsilonOf(second, epsilon)).IsEqualTo(second.WithinEpsilonOf(first, epsilon));
            await Assert.That(first.WithinEpsilonOf(second, epsilon)).IsEqualTo(firstPoint.WithinEpsilonOf(secondPoint, epsilon));
            await Assert.That(first.WithinEpsilonOf(first, epsilon)).IsEqualTo(epsilon > 0);
        });
}
