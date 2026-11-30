// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Mindscape.Raygun4Net;

using Splat.ApplicationPerformanceMonitoring;

namespace Splat;

/// <summary>Represents a feature usage tracking session that reports feature usage events to Raygun.</summary>
/// <remarks>This class is used to track the usage of a specific feature within an application and send usage
/// events to Raygun for monitoring and analytics. Each session is associated with a unique feature reference and can be
/// used to create sub-feature tracking sessions. Instances of this class are intended to be short-lived and disposed of
/// when tracking is complete.</remarks>
[System.Diagnostics.DebuggerDisplay("RaygunFeatureUsageTrackingSession: {ParentReference}")]
public sealed class RaygunFeatureUsageTrackingSession : IFeatureUsageTrackingSession<Guid>
{
    /// <summary>The Raygun client used to send feature usage events.</summary>
    private readonly RaygunClient _raygunClient;

    /// <summary>The Raygun settings used to configure message building.</summary>
    private readonly RaygunSettings _raygunSettings;

    /// <summary>Initializes a new instance of the <see cref="RaygunFeatureUsageTrackingSession"/> class for tracking usage of a specific feature as a root-level session.</summary>
    /// <param name="featureName">The name of the feature to be tracked. Cannot be null or empty.</param>
    /// <param name="raygunClient">The RaygunClient instance used to send feature usage data. Cannot be null.</param>
    /// <param name="raygunSettings">The RaygunSettings instance that configures feature usage tracking. Cannot be null.</param>
    public RaygunFeatureUsageTrackingSession(
        string featureName,
        RaygunClient raygunClient,
        RaygunSettings raygunSettings)
        : this(
            featureName,
            Guid.Empty,
            raygunClient,
            raygunSettings)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="RaygunFeatureUsageTrackingSession"/> class with a specified parent reference for sub-feature tracking.</summary>
    /// <param name="featureName">The name of the feature to be tracked. Cannot be null or empty.</param>
    /// <param name="parentReference">The unique identifier of the parent feature session, or <see cref="Guid.Empty"/> for root sessions.</param>
    /// <param name="raygunClient">The RaygunClient instance used to send feature usage data. Cannot be null.</param>
    /// <param name="raygunSettings">The RaygunSettings instance that configures feature usage tracking. Cannot be null.</param>
    internal RaygunFeatureUsageTrackingSession(
        string featureName,
        Guid parentReference,
        RaygunClient raygunClient,
        RaygunSettings raygunSettings)
    {
        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(featureName);

        _raygunClient = raygunClient;
        _raygunSettings = raygunSettings;

        ParentReference = parentReference;
        FeatureName = featureName;
        FeatureReference = Guid.NewGuid();

        var userCustomData = new Dictionary<string, string> { { "EventType", "FeatureUsage" }, { "EventReference", FeatureReference.ToString() }, { "ParentReference", parentReference.ToString() } };

        // Raygun does not yet have a dedicated feature-usage event API, so we send a
        // custom message with user data as a workaround. Track progress on first-class
        // support: https://raygun.com/forums/thread/92182
        var messageBuilder = RaygunMessageBuilder.New(raygunSettings)
            .SetClientDetails()
            .SetEnvironmentDetails()
            .SetUserCustomData(userCustomData);
        var raygunMessage = messageBuilder.Build();
        ObserveBackgroundSend(_raygunClient.SendInBackground(raygunMessage));
    }

    /// <inheritdoc />
    public Guid ParentReference { get; }

    /// <inheritdoc />
    public Guid FeatureReference { get; }

    /// <inheritdoc />
    public string FeatureName { get; }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IFeatureUsageTrackingSession SubFeature(string description) =>
        new RaygunFeatureUsageTrackingSession(
            description,
            FeatureReference,
            _raygunClient,
            _raygunSettings);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void OnException(Exception exception) => ObserveBackgroundSend(_raygunClient.SendInBackground(exception));

    /// <inheritdoc />
    public void Dispose()
    {
    }

    /// <summary>
    /// Observes exceptions from a fire-and-forget background send task to prevent
    /// unobserved task exceptions from crashing the host process during cleanup.
    /// </summary>
    /// <param name="sendTask">The background send task to observe.</param>
    /// <remarks>Uses a synchronous fault-only continuation so the exception is marked
    /// as observed immediately on the completing thread, without relying on thread pool
    /// work items that may not execute during process shutdown.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ObserveBackgroundSend(Task sendTask) =>
        sendTask.ContinueWith(
            static t => _ = t.Exception,
            CancellationToken.None,
            TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default);
}
