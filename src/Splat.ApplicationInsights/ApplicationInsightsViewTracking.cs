// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;

using Splat.ApplicationPerformanceMonitoring;

namespace Splat;

/// <summary>Provides view tracking functionality that records page view navigation events using Application Insights telemetry.</summary>
/// <param name="telemetryClient">The Application Insights telemetry client used to send page view tracking data. Cannot be null.</param>
/// <remarks>This class is typically used to integrate view navigation tracking into applications that utilize
/// Application Insights for telemetry. It implements the IViewTracking interface to standardize view tracking across
/// different telemetry providers.</remarks>
public sealed class ApplicationInsightsViewTracking(TelemetryClient telemetryClient) : IViewTracking
{
    /// <summary>Track a view navigation using just a name.</summary>
    /// <param name="name">Name of the view.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void OnViewNavigation(string name) => telemetryClient.TrackPageView(name);

    /// <summary>Track a View Navigation with Extended Data.</summary>
    /// <param name="telemetry">Telemetry data.</param>
    public void OnViewNavigation(PageViewTelemetry telemetry)
    {
        _ = GetPageViewTelemetry();
        telemetryClient.TrackPageView(telemetry);
    }

    /// <summary>Creates a new, empty <see cref="PageViewTelemetry"/> instance.</summary>
    /// <returns>A new <see cref="PageViewTelemetry"/> instance.</returns>
    internal static PageViewTelemetry GetPageViewTelemetry() => new();
}
