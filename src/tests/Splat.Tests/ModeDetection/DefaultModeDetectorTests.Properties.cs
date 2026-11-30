// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests.ModeDetection;

/// <summary>Tests the comparer and short-circuit rules used for test host names.</summary>
public partial class DefaultModeDetectorTests
{
    /// <summary>Checks host marker matching against the ordinal and culture-aware string models.</summary>
    /// <returns>A task that completes after sampling names, markers and comparisons.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task MarkerMatchingUsesTheRequestedComparison() =>
        Gen.Select(Gen.String.Null(), Gen.String.Array[0, 12], Gen.OneOf(Enum.GetValues<StringComparison>())).SampleAsync(static async sample =>
        {
            var (name, markers, comparison) = sample;
            var expected = name is { Length: > 0 } && Array.Exists(markers, marker => name.Contains(marker, comparison));
            await Assert.That(DefaultModeDetector.NameContainsAnyMarker(name, markers, comparison)).IsEqualTo(expected);
            await Assert.That(DefaultModeDetector.NameContainsAnyMarker($"host-{name}-TEST", ["test"], comparison))
                .IsEqualTo($"host-{name}-TEST".Contains("test", comparison));
        });
}
