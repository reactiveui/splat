// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests;

/// <summary>Property-based tests for the rectangle math extension methods.</summary>
public partial class RectangleMathExtensionsTests
{
    /// <summary>The largest coordinate magnitude generated; whole numbers this small are exact as <see cref="float"/>.</summary>
    private const int CoordinateLimit = 1000;

    /// <summary>The value that is not a member of <see cref="RectEdge"/>.</summary>
    private const int InvalidEdgeValue = 99;

    /// <summary>Generates rectangles with whole-number coordinates and non-negative sizes.</summary>
    private static readonly Gen<RectangleF> RectangleGen = Gen.Select(
        Gen.Int[-CoordinateLimit, CoordinateLimit],
        Gen.Int[-CoordinateLimit, CoordinateLimit],
        Gen.Int[0, CoordinateLimit],
        Gen.Int[0, CoordinateLimit],
        static (x, y, width, height) => new RectangleF(x, y, width, height));

    /// <summary>Generates a rectangle, a slice amount that fits inside it and an edge to slice from.</summary>
    private static readonly Gen<(RectangleF Rect, float Amount, RectEdge Edge)> DivisionGen = Gen.Select(
        RectangleGen,
        Gen.Int[0, CoordinateLimit],
        Gen.OneOf(RectEdge.Left, RectEdge.Top, RectEdge.Right, RectEdge.Bottom),
        static (rect, amount, edge) => (rect, Math.Min(amount, ExtentAlong(rect, edge)), edge));

    /// <summary>Verifies the center lies half a width and half a height from the origin corner.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CenterIsMidpointOfBoundsForAnyRectangle(CancellationToken cancellationToken) =>
        RectangleGen.SampleAsync(async rect =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var center = rect.Center();

            await Assert.That(center.X - rect.Left).IsEqualTo(rect.Right - center.X);
            await Assert.That(center.Y - rect.Top).IsEqualTo(rect.Bottom - center.Y);
        });

    /// <summary>Verifies the two divided parts are adjacent, cover the original and keep its area.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task DividePartitionsTheRectangleForAnyEdgeAndAmount(CancellationToken cancellationToken) =>
        DivisionGen.SampleAsync(async division =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (rect, amount, edge) = division;
            var (slice, remainder) = rect.Divide(amount, edge);

            await Assert.That(RectangleF.Union(slice, remainder)).IsEqualTo(rect);
            await Assert.That((slice.Width * slice.Height) + (remainder.Width * remainder.Height)).IsEqualTo(rect.Width * rect.Height);
            await Assert.That(ExtentAlong(slice, edge)).IsEqualTo(amount);
        });

    /// <summary>Verifies the slice touches the requested edge and the remainder starts where it ends.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task DivideSliceTouchesRequestedEdge(CancellationToken cancellationToken) =>
        DivisionGen.SampleAsync(async division =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (rect, amount, edge) = division;
            var (slice, remainder) = rect.Divide(amount, edge);

            var (sliceEdge, expectedEdge, remainderEdge, expectedRemainderEdge) = edge switch
            {
                RectEdge.Left => (slice.Left, rect.Left, remainder.Left, slice.Right),
                RectEdge.Top => (slice.Top, rect.Top, remainder.Top, slice.Bottom),
                RectEdge.Right => (slice.Right, rect.Right, remainder.Right, slice.Left),
                _ => (slice.Bottom, rect.Bottom, remainder.Bottom, slice.Top),
            };

            await Assert.That(sliceEdge).IsEqualTo(expectedEdge);
            await Assert.That(remainderEdge).IsEqualTo(expectedRemainderEdge);
        });

    /// <summary>Verifies dividing from a value outside <see cref="RectEdge"/> is refused.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task DivideRejectsEveryUndefinedEdge(CancellationToken cancellationToken) =>
        Gen.Select(RectangleGen, Gen.Int[0, CoordinateLimit]).SampleAsync(async pair =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (rect, amount) = pair;

            await Assert.That(() => rect.Divide(amount, (RectEdge)InvalidEdgeValue)).Throws<ArgumentException>();
        });

    /// <summary>Verifies padded division keeps the plain slice and the plain remainder of the padding.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task DivideWithPaddingComposesTwoPlainDivisions(CancellationToken cancellationToken) =>
        Gen.Select(
            DivisionGen,
            Gen.Int[0, CoordinateLimit],
            static (division, padding) => (division.Rect, division.Amount, Padding: Math.Min(padding, ExtentAlong(division.Rect, division.Edge)), division.Edge))
            .SampleAsync(async input =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                var (rect, amount, padding, edge) = input;
                var padded = rect.DivideWithPadding(amount, padding, edge);

                await Assert.That(padded.Item1).IsEqualTo(rect.Divide(amount, edge).Item1);
                await Assert.That(padded.Item2).IsEqualTo(rect.Divide(padding, edge).Item2);
            });

    /// <summary>Verifies inverting twice within the same container restores the rectangle and never changes its size.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task InvertWithinIsAnInvolutionThatKeepsSize(CancellationToken cancellationToken) =>
        Gen.Select(RectangleGen, RectangleGen).SampleAsync(async pair =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (rect, container) = pair;
            var inverted = rect.InvertWithin(container);

            await Assert.That(inverted.Size).IsEqualTo(rect.Size);
            await Assert.That(inverted.X).IsEqualTo(rect.X);
            await Assert.That(inverted.InvertWithin(container)).IsEqualTo(rect);
        });

    /// <summary>Verifies each single override replaces only its own component.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CopyReplacesOnlyTheRequestedComponent(CancellationToken cancellationToken) =>
        Gen.Select(RectangleGen, Gen.Int[-CoordinateLimit, CoordinateLimit]).SampleAsync(async pair =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (rect, replacement) = pair;
            float value = replacement;

            await Assert.That(rect.Copy(default)).IsEqualTo(rect);
            await Assert.That(rect.Copy(new() { X = value })).IsEqualTo(rect with { X = value });
            await Assert.That(rect.Copy(new() { Y = value })).IsEqualTo(rect with { Y = value });
            await Assert.That(rect.Copy(new() { Width = value })).IsEqualTo(rect with { Width = value });
            await Assert.That(rect.Copy(new() { Height = value })).IsEqualTo(rect with { Height = value });
            await Assert.That(rect.Copy(new() { Top = value })).IsEqualTo(rect with { Y = value });
            await Assert.That(rect.Copy(new() { Bottom = value })).IsEqualTo(rect with { Height = rect.Y + value });
        });

    /// <summary>Verifies conflicting vertical overrides are always refused.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CopyRefusesConflictingVerticalOverrides(CancellationToken cancellationToken) =>
        Gen.Select(RectangleGen, Gen.Int[-CoordinateLimit, CoordinateLimit]).SampleAsync(async pair =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (rect, replacement) = pair;
            float value = replacement;

            await Assert.That(() => rect.Copy(new() { Y = value, Top = value })).Throws<ArgumentException>();
            await Assert.That(() => rect.Copy(new() { Height = value, Bottom = value })).Throws<ArgumentException>();
        });

    /// <summary>Gets the size of a rectangle along the axis an edge belongs to.</summary>
    /// <param name="rect">The rectangle to measure.</param>
    /// <param name="edge">The edge that selects the horizontal or vertical axis.</param>
    /// <returns>The width for the left and right edges, otherwise the height.</returns>
    private static float ExtentAlong(RectangleF rect, RectEdge edge) => edge is RectEdge.Left or RectEdge.Right ? rect.Width : rect.Height;
}
