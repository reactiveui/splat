// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests;

/// <summary>Property-based tests for the point math extension methods.</summary>
public partial class PointMathExtensionsTests
{
    /// <summary>The largest coordinate magnitude generated; whole numbers this small are exact as <see cref="float"/>.</summary>
    private const int CoordinateLimit = 1000;

    /// <summary>The tolerance allowed for results that go through square roots and trigonometry.</summary>
    private const float Tolerance = 0.01F;

    /// <summary>The number of degrees in half a turn.</summary>
    private const float HalfTurnDegrees = 180.0F;

    /// <summary>The largest angle magnitude, in degrees, that is generated.</summary>
    private const int AngleLimit = 720;

    /// <summary>Generates points with whole-number coordinates.</summary>
    private static readonly Gen<PointF> PointGen = Gen.Select(
        Gen.Int[-CoordinateLimit, CoordinateLimit],
        Gen.Int[-CoordinateLimit, CoordinateLimit],
        static (x, y) => new PointF(x, y));

    /// <summary>Generates points other than the origin.</summary>
    private static readonly Gen<PointF> NonZeroPointGen = PointGen.Where(static point => point != PointF.Empty);

    /// <summary>Verifies distance is zero to itself, never negative and the same in both directions.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task DistanceToIsSymmetricAndNonNegative(CancellationToken cancellationToken) =>
        Gen.Select(PointGen, PointGen).SampleAsync(async pair =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (first, second) = pair;

            await Assert.That(first.DistanceTo(first)).IsEqualTo(0.0F);
            await Assert.That(first.DistanceTo(second)).IsGreaterThanOrEqualTo(0.0F);
            await Assert.That(first.DistanceTo(second)).IsEqualTo(second.DistanceTo(first));
        });

    /// <summary>Verifies the straight route is never longer than going through a third point.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task DistanceToObeysTheTriangleInequality(CancellationToken cancellationToken) =>
        Gen.Select(PointGen, PointGen, PointGen).SampleAsync(async triple =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (first, second, third) = triple;

            await Assert.That(first.DistanceTo(third)).IsLessThanOrEqualTo(first.DistanceTo(second) + second.DistanceTo(third) + Tolerance);
        });

    /// <summary>Verifies WithinEpsilonOf agrees with comparing the distance to the epsilon.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task WithinEpsilonOfMatchesDistanceComparison(CancellationToken cancellationToken) =>
        Gen.Select(PointGen, PointGen, Gen.Int[0, CoordinateLimit]).SampleAsync(async triple =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (first, second, epsilon) = triple;

            await Assert.That(first.WithinEpsilonOf(second, epsilon)).IsEqualTo(first.DistanceTo(second) < epsilon);
        });

    /// <summary>Verifies the dot product is commutative and a point dotted with itself is its squared length.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task DotProductIsCommutativeAndMatchesSquaredLength(CancellationToken cancellationToken) =>
        Gen.Select(PointGen, PointGen).SampleAsync(async pair =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (first, second) = pair;

            await Assert.That(first.DotProduct(second)).IsEqualTo(second.DotProduct(first));
            await Assert.That(first.DotProduct(first)).IsEqualTo(first.Length() * first.Length()).Within(first.DotProduct(first) * Tolerance);
        });

    /// <summary>Verifies scaling scales the length by the magnitude of the factor.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ScaledByScalesLengthByTheFactorMagnitude(CancellationToken cancellationToken) =>
        Gen.Select(PointGen, Gen.Int[-CoordinateLimit, CoordinateLimit]).SampleAsync(async pair =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (point, factor) = pair;
            var expected = point.Length() * Math.Abs(factor);

            await Assert.That(point.ScaledBy(factor).Length()).IsEqualTo(expected).Within((expected * Tolerance) + Tolerance);
        });

    /// <summary>Verifies normalizing leaves the origin alone.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task NormalizeLeavesTheOriginUnchanged() =>
        await Assert.That(PointF.Empty.Normalize()).IsEqualTo(PointF.Empty);

    /// <summary>Verifies normalizing gives a unit vector in the same direction.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task NormalizeGivesUnitLengthAndKeepsDirection(CancellationToken cancellationToken) =>
        NonZeroPointGen.SampleAsync(async point =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var unit = point.Normalize();

            await Assert.That(unit.Length()).IsEqualTo(1.0F).Within(Tolerance);
            await Assert.That(unit.ScaledBy(point.Length()).DistanceTo(point)).IsLessThan(point.Length() * Tolerance);
        });

    /// <summary>Verifies the angle stays within a half turn either side and matches the quadrant of the point.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task AngleInDegreesStaysWithinHalfTurnAndMatchesQuadrant(CancellationToken cancellationToken) =>
        PointGen.SampleAsync(async point =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var angle = point.AngleInDegrees();

            await Assert.That(angle).IsGreaterThanOrEqualTo(-HalfTurnDegrees);
            await Assert.That(angle).IsLessThanOrEqualTo(HalfTurnDegrees);

            if (point.Y > 0)
            {
                await Assert.That(angle).IsGreaterThan(0.0F);
            }
            else if (point.Y < 0)
            {
                await Assert.That(angle).IsLessThan(0.0F);
            }
        });

    /// <summary>Verifies projecting onto the X axis keeps X and drops Y, and that projecting is repeatable.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ProjectAlongTheXAxisKeepsOnlyX(CancellationToken cancellationToken) =>
        Gen.Select(PointGen, Gen.Int[1, CoordinateLimit]).SampleAsync(async pair =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (point, axisLength) = pair;
            PointF axis = new(axisLength, 0.0F);
            var projected = point.ProjectAlong(axis);

            await Assert.That(projected.X).IsEqualTo(point.X).Within(Tolerance);
            await Assert.That(projected.Y).IsEqualTo(0.0F).Within(Tolerance);
            await Assert.That(projected.ProjectAlong(axis).DistanceTo(projected)).IsLessThan(Tolerance);
        });

    /// <summary>Verifies projecting along an angle is repeatable and never grows the length.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ProjectAlongAngleNeverLengthensThePoint(CancellationToken cancellationToken) =>
        Gen.Select(PointGen, Gen.Int[-AngleLimit, AngleLimit]).SampleAsync(async pair =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (point, angle) = pair;
            var projected = point.ProjectAlongAngle(angle);

            await Assert.That(projected.Length()).IsLessThanOrEqualTo(point.Length() + Tolerance);
            await Assert.That(projected.ProjectAlongAngle(angle).DistanceTo(projected)).IsLessThan(Tolerance);
        });

    /// <summary>Verifies flooring a whole-number point keeps every coordinate.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task FloorKeepsWholeNumberCoordinates(CancellationToken cancellationToken) =>
        Gen.Select(Gen.Int[-CoordinateLimit, CoordinateLimit], Gen.Int[-CoordinateLimit, CoordinateLimit]).SampleAsync(async pair =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (x, y) = pair;
            PointF expected = new(x, y);

            await Assert.That(new Point(x, y).Floor()).IsEqualTo(expected);
        });
}
