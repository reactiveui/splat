// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Splat.ApplicationPerformanceMonitoring;

using MsLogging = Microsoft.Extensions.Logging;

namespace Splat.Tests.ApplicationPerformanceMonitoring;

/// <summary>Tests feature graph construction with generated parent and lifecycle choices.</summary>
public static partial class ApplicationInsightsFeatureUsageTrackingSessionTests
{
    /// <summary>Tests the tracked session graph without sending telemetry outside the process.</summary>
    public sealed partial class TelemetryEmissionTests
    {
        /// <summary>Each session emits a start and an end event.</summary>
        private const int LifecycleEventCount = 2;

        /// <summary>Checks parent references and event counts for each generated session tree.</summary>
        /// <returns>A task that completes after sampling session trees.</returns>
        [Test]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public async Task SessionTreesPreserveParentReferencesAndEmitOneStartAndEndPerSession()
        {
            using var recorder = new TelemetryRecorder();
            using var configuration = new TelemetryConfiguration { ConnectionString = $"InstrumentationKey={Guid.NewGuid()}", DisableTelemetry = true };

            // Capture the v3 SDK's structured logs synchronously without enabling Azure export.
            configuration.ConfigureOpenTelemetryBuilder(builder => builder.Services.AddLogging(logging => logging.AddProvider(recorder)));
            var client = new TelemetryClient(configuration);
            await Gen.Select(Gen.String, Gen.Int[0, 20], Gen.Bool).Array[1, 12].SampleAsync(CheckTreeAsync, threads: 1);

            async Task CheckTreeAsync((string, int, bool)[] operations)
            {
                recorder.Records.Clear();
                var root = new ApplicationInsightsFeatureUsageTrackingSession("root", client);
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
                    for (var index = sessions.Count - 1; index >= 0; index--)
                    {
                        sessions[index].Dispose();
                    }
                }

                await Assert.That(recorder.Records.Count).IsEqualTo((LifecycleEventCount * sessions.Count) + operations.Count(static operation => operation.Item3));
                for (var index = 0; index < sessions.Count; index++)
                {
                    var reference = sessions[index].FeatureReference.ToString();
                    var records = recorder.Records.Where(record => record.Reference == reference).ToArray();
                    var expected = index > 0 && operations[index - 1].Item3
                        ? new[] { "Feature Usage Start", "Exception", "Feature Usage End" }
                        : ["Feature Usage Start", "Feature Usage End"];
                    await Assert.That(records.Select(static record => record.Kind).SequenceEqual(expected)).IsTrue();
                }
            }
        }

        /// <summary>Captures the Application Insights client's structured event and exception logs.</summary>
        private sealed class TelemetryRecorder : ILoggerProvider, MsLogging.ILogger
        {
            /// <summary>Gets the records in the order the SDK emitted them.</summary>
            public List<(string? Reference, string? Kind)> Records { get; } = [];

            /// <inheritdoc/>
            public MsLogging.ILogger CreateLogger(string categoryName) => this;

            /// <inheritdoc/>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public IDisposable? BeginScope<TState>(TState state)
                where TState : notnull => null;

            /// <inheritdoc/>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public bool IsEnabled(MsLogging.LogLevel logLevel) => true;

            /// <inheritdoc/>
            public void Log<TState>(MsLogging.LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                if (state is not IReadOnlyList<KeyValuePair<string, object?>> attributes)
                {
                    return;
                }

                var reference = attributes.FirstOrDefault(static attribute => attribute.Key == "Reference").Value as string;
                var eventName = attributes.FirstOrDefault(static attribute => attribute.Key == "microsoft.custom_event.name").Value as string;
                Records.Add((reference, exception is null ? eventName : "Exception"));
            }

            /// <inheritdoc/>
            public void Dispose()
            {
            }
        }
    }
}
