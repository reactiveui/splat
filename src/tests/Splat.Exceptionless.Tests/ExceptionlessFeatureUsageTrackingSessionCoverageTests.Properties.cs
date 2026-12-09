// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

using Splat.Common.Test;

namespace Splat.Tests.ApplicationPerformanceMonitoring;

/// <summary>Checks identity and parent references in Exceptionless feature sessions.</summary>
public sealed partial class ExceptionlessFeatureUsageTrackingSessionCoverageTests
{
    /// <summary>Checks every nested session points back to its parent and has a unique identifier.</summary>
    /// <returns>A task that completes after sampling feature chains.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task NestedSessionsKeepNamesAndReferences() =>
        Gen.String.Array[1, 12].SampleAsync(
        static async names =>
        {
            ConfigureDefaultClient();
            using var root = new ExceptionlessFeatureUsageTrackingSession("root");
            var parent = root;
            var references = new HashSet<Guid> { Guid.Empty, root.FeatureReference };
            foreach (var name in names)
            {
                var expected = $"feature:{name}";
                using var child = (ExceptionlessFeatureUsageTrackingSession)parent.SubFeature(expected);
                await Assert.That(child.FeatureName).IsEqualTo(expected);
                await Assert.That(child.ParentReference).IsEqualTo(parent.FeatureReference);
                await Assert.That(references.Add(child.FeatureReference)).IsTrue();
                parent = child;
            }

            await Assert.That(() => root.SubFeature(" ")).Throws<ArgumentException>();
            await Assert.That(() => root.SubFeature(NullArgument.Of<string>(null))).Throws<ArgumentNullException>();
        },
        threads: 1);
}
