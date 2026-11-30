// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;
using Splat.ApplicationPerformanceMonitoring;

namespace Splat.Tests.ApplicationPerformanceMonitoring;

/// <summary>Tests feature graph construction with generated parent and lifecycle choices.</summary>
public static partial class ApplicationInsightsFeatureUsageTrackingSessionTests
{
    /// <summary>Tests the tracked session graph without sending telemetry outside the process.</summary>
    public sealed partial class TelemetryEmissionTests
    {
        /// <summary>Checks that random child sessions keep independent names and correct parent references.</summary>
        /// <returns>A task that completes after sampling session trees.</returns>
        [Test]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public async Task SessionTreesPreserveParentReferences()
        {
            using var configuration = new TelemetryConfiguration { ConnectionString = $"InstrumentationKey={Guid.NewGuid()}", DisableTelemetry = true };
            var client = new TelemetryClient(configuration);
            await Gen.Select(Gen.String, Gen.Int[0, 20], Gen.Bool).Array[1, 12].SampleAsync(async operations =>
            {
                using var root = new ApplicationInsightsFeatureUsageTrackingSession("root", client);
                var sessions = new List<IFeatureUsageTrackingSession<Guid>> { root };
                var references = new HashSet<Guid> { Guid.Empty, root.FeatureReference };
                try
                {
                    foreach (var (name, parentIndex, reportError) in operations)
                    {
                        var parent = sessions[parentIndex % sessions.Count];
                        var child = (IFeatureUsageTrackingSession<Guid>)parent.SubFeature(name);
                        sessions.Add(child);
                        if (reportError)
                        {
                            child.OnException(new InvalidOperationException(name));
                        }

                        await Assert.That(child.FeatureName).IsEqualTo(name);
                        await Assert.That(child.ParentReference).IsEqualTo(parent.FeatureReference);
                        await Assert.That(references.Add(child.FeatureReference)).IsTrue();
                    }
                }
                finally
                {
                    for (var index = sessions.Count - 1; index > 0; index--)
                    {
                        sessions[index].Dispose();
                    }
                }
            });
        }
    }
}
