// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace Splat.ApplicationPerformanceMonitoring;

/// <summary>
/// Provides a default implementation of a feature usage tracking session, enabling tracking and logging of feature
/// usage events within an application.
/// </summary>
/// <remarks>This class creates a new tracking session for a specified feature and supports hierarchical tracking
/// by allowing sub-feature sessions. It logs session start, exceptions, and session completion events for diagnostic
/// purposes. Instances are intended to be disposed when tracking is complete to ensure proper logging of session
/// end.</remarks>
[System.Diagnostics.DebuggerDisplay("DefaultFeatureUsageTrackingSession: {ParentReference}")]
public sealed class DefaultFeatureUsageTrackingSession : IFeatureUsageTrackingSession<Guid>, IEnableLogger
{
    /// <summary>Initializes a new instance of the <see cref="DefaultFeatureUsageTrackingSession"/> class.</summary>
    /// <param name="featureName">The name of the feature.</param>
    public DefaultFeatureUsageTrackingSession(string featureName)
        : this(featureName, Guid.Empty)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="DefaultFeatureUsageTrackingSession"/> class.</summary>
    /// <param name="featureName">The name of the feature being tracked.</param>
    /// <param name="parentReference">The reference of the parent feature, or <see cref="Guid.Empty"/> when there is no parent.</param>
    internal DefaultFeatureUsageTrackingSession(string featureName, Guid parentReference)
    {
        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(featureName);

        ParentReference = parentReference;
        FeatureName = featureName;
        FeatureReference = Guid.NewGuid();

        this.Log().Info(GetSessionStartLogMessage);
    }

    /// <inheritdoc />
    public Guid ParentReference { get; }

    /// <inheritdoc />
    public Guid FeatureReference { get; }

    /// <inheritdoc />
    public string FeatureName { get; }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IFeatureUsageTrackingSession SubFeature(string description) => new DefaultFeatureUsageTrackingSession(description, FeatureReference);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void OnException(Exception exception) =>
        this.Log().Info(
            exception,
            static () => "Feature Usage Tracking Exception");

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => this.Log().Info(() => $"Feature Finish: {FeatureReference}");

    /// <summary>Builds the log message written when a feature usage tracking session starts.</summary>
    /// <returns>The session-start log message, including the parent reference when present.</returns>
    private string GetSessionStartLogMessage()
    {
        var message = $"Feature Start. Reference={FeatureReference}";
        if (ParentReference != Guid.Empty)
        {
            message += $", Parent Reference={ParentReference}";
        }

        return message;
    }
}
