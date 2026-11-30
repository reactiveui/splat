// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;

using Splat.ApplicationPerformanceMonitoring;

namespace Splat.ApplicationInsights;

/// <summary>
/// Provides a feature usage tracking session that records feature usage events and exceptions to Azure Application
/// Insights using a specified telemetry client.
/// </summary>
/// <remarks>This class is typically used to track the start and end of feature usage, as well as any exceptions
/// that occur during the session. Feature usage events are sent to Application Insights when the session is created and
/// disposed. Sub-features can be tracked by creating nested sessions. This class is not thread-safe; each instance
/// should be used on a single thread.</remarks>
[System.Diagnostics.DebuggerDisplay("ApplicationInsightsFeatureUsageTrackingSession: {FeatureReference}")]
public sealed class ApplicationInsightsFeatureUsageTrackingSession : IFeatureUsageTrackingSession<Guid>
{
    /// <summary>The Application Insights client that feature-usage telemetry is sent to.</summary>
    private readonly TelemetryClient _telemetryClient;

    /// <summary>Initializes a new instance of the <see cref="ApplicationInsightsFeatureUsageTrackingSession"/> class.</summary>
    /// <param name="featureName">The name of the feature.</param>
    /// <param name="telemetryClient">The Application Insights telemetry client instance to use.</param>
    public ApplicationInsightsFeatureUsageTrackingSession(
        string featureName,
        TelemetryClient telemetryClient)
        : this(featureName, Guid.Empty, telemetryClient)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="ApplicationInsightsFeatureUsageTrackingSession"/> class for a sub-feature with a parent reference.</summary>
    /// <param name="featureName">The name of the feature.</param>
    /// <param name="parentReference">The reference of the parent feature, or <see cref="Guid.Empty"/> if there is no parent.</param>
    /// <param name="telemetryClient">The Application Insights telemetry client instance to use.</param>
    internal ApplicationInsightsFeatureUsageTrackingSession(
        string featureName,
        Guid parentReference,
        TelemetryClient telemetryClient)
    {
        _telemetryClient = telemetryClient;
        FeatureName = featureName;
        FeatureReference = Guid.NewGuid();
        ParentReference = parentReference;

        TrackEvent("Feature Usage Start");
    }

    /// <inheritdoc />
    public Guid FeatureReference { get; }

    /// <inheritdoc />
    public Guid ParentReference { get; }

    /// <inheritdoc />
    public string FeatureName { get; }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => TrackEvent("Feature Usage End");

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IFeatureUsageTrackingSession SubFeature(string description) =>
        new ApplicationInsightsFeatureUsageTrackingSession(
            description,
            FeatureReference,
            _telemetryClient);

    /// <inheritdoc />
    public void OnException(Exception exception)
    {
        var telemetry = new ExceptionTelemetry(exception);
        PrepareEventData(telemetry);

        _telemetryClient.TrackException(telemetry);
    }

    /// <summary>Sends a feature usage event with the specified name to Application Insights.</summary>
    /// <param name="eventName">The name of the event to track.</param>
    private void TrackEvent(string eventName)
    {
        var eventTelemetry = new EventTelemetry(eventName);
        PrepareEventData(eventTelemetry);

        _telemetryClient.TrackEvent(eventTelemetry);
    }

    /// <summary>Populates the telemetry properties with the feature name, feature reference, and parent reference for the current session.</summary>
    /// <typeparam name="TTelemetry">The type of telemetry being prepared, which must support properties.</typeparam>
    /// <param name="eventTelemetry">The telemetry instance to populate with feature usage properties.</param>
    private void PrepareEventData<TTelemetry>(TTelemetry eventTelemetry)
        where TTelemetry : ISupportProperties
    {
        eventTelemetry.Properties.Add("Name", FeatureName);
        eventTelemetry.Properties.Add("Reference", FeatureReference.ToString());

        if (ParentReference == Guid.Empty)
        {
            return;
        }

        eventTelemetry.Properties.Add("ParentReference", ParentReference.ToString());
    }
}
