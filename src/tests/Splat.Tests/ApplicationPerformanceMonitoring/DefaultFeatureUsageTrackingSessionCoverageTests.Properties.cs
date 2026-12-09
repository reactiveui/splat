// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Splat.ApplicationPerformanceMonitoring;
using Splat.Common.Test;

namespace Splat.Tests.ApplicationPerformanceMonitoring;

/// <summary>Tests names and references along a chain of feature usage sessions.</summary>
public sealed partial class DefaultFeatureUsageTrackingSessionCoverageTests
{
    /// <summary>Checks that each child has a new reference and the right name and parent.</summary>
    /// <returns>A task that completes after sampling feature names.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ChildReferencesLinkBackToTheirParents() =>
        Gen.String.Array[1, 16].SampleAsync(
        static async names =>
        {
            using var scope = new AppLocatorScope();
            using var root = new DefaultFeatureUsageTrackingSession("root");
            var references = new HashSet<Guid> { Guid.Empty, root.FeatureReference };
            var parent = root;
            foreach (var name in names)
            {
                var expected = $"feature:{name}";
                using var child = (DefaultFeatureUsageTrackingSession)parent.SubFeature(expected);
                await Assert.That(child.ParentReference).IsEqualTo(parent.FeatureReference);
                await Assert.That(child.FeatureName).IsEqualTo(expected);
                await Assert.That(references.Add(child.FeatureReference)).IsTrue();
                parent = child;
            }

            await Assert.That(() => root.SubFeature(" \t")).Throws<ArgumentException>();
            await Assert.That(() => root.SubFeature(NullArgument.Of<string>(null))).Throws<ArgumentNullException>();
        },
        threads: 1);
}
