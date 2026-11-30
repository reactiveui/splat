// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace Splat.ApplicationPerformanceMonitoring;

/// <summary>Provides a feature usage tracking manager that creates tracking sessions using a supplied factory function.</summary>
/// <remarks>This implementation allows customization of feature usage tracking session creation by accepting a
/// factory delegate. It is useful when session instantiation logic needs to be injected or varied at runtime.</remarks>
[System.Diagnostics.DebuggerDisplay("FuncFeatureUsageTrackingManager: {_featureUsageTrackingSessionFunc}")]
public class FuncFeatureUsageTrackingManager : IFeatureUsageTrackingManager
{
    /// <summary>Factory invoked to create a tracking session for a given feature name.</summary>
    private readonly Func<string, IFeatureUsageTrackingSession> _featureUsageTrackingSessionFunc;

    /// <summary>Initializes a new instance of the <see cref="FuncFeatureUsageTrackingManager"/> class.</summary>
    /// <param name="featureUsageTrackingSessionFunc">
    /// Factory function for a Feature Usage Tracking Session.
    /// </param>
    public FuncFeatureUsageTrackingManager(Func<string, IFeatureUsageTrackingSession> featureUsageTrackingSessionFunc)
    {
        ArgumentExceptionHelper.ThrowIfNull(featureUsageTrackingSessionFunc);
        _featureUsageTrackingSessionFunc = featureUsageTrackingSessionFunc;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IFeatureUsageTrackingSession GetFeatureUsageTrackingSession(string featureName) => _featureUsageTrackingSessionFunc(featureName);
}
