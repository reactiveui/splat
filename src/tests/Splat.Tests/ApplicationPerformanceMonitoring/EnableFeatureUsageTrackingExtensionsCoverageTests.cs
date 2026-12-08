// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.ApplicationPerformanceMonitoring;
using Splat.Common.Test;

namespace Splat.Tests.ApplicationPerformanceMonitoring;

/// <summary>Coverage tests for <see cref="EnableFeatureUsageTrackingExtensions"/>.</summary>
[NotInParallel]
public sealed class EnableFeatureUsageTrackingExtensionsCoverageTests
{
    /// <summary>The feature name passed to the tracking-session methods under test.</summary>
    private const string FeatureName = "feature";

    /// <summary>Verifies the default manager path returns a session with the requested feature name.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FeatureUsageTrackingSessionReturnsSessionWithFeatureName()
    {
        using var scope = new AppLocatorScope();
        var fixture = new TrackingEnabledFixture();
        var featureName = Guid.NewGuid().ToString();

        using var session = fixture.FeatureUsageTrackingSession(featureName);

        await Assert.That(session).IsNotNull();
        await Assert.That(session.FeatureName).IsEqualTo(featureName);
    }

    /// <summary>Verifies that the default manager produces a <see cref="DefaultFeatureUsageTrackingSession"/>.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FeatureUsageTrackingSessionReturnsDefaultSessionType()
    {
        using var scope = new AppLocatorScope();
        var fixture = new TrackingEnabledFixture();

        using var session = fixture.FeatureUsageTrackingSession(Guid.NewGuid().ToString());

        await Assert.That(session).IsTypeOf<DefaultFeatureUsageTrackingSession>();
    }

    /// <summary>Verifies that the session throws when no manager is registered with the locator.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FeatureUsageTrackingSessionThrowsWhenManagerMissing()
    {
        using var scope = new AppLocatorScope();
        AppLocator.CurrentMutable.UnregisterCurrent<IFeatureUsageTrackingManager>();
        var fixture = new TrackingEnabledFixture();

        await Assert.That(() => fixture.FeatureUsageTrackingSession(FeatureName)).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies that WithFeatureUsageTrackingSession invokes the supplied action.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WithFeatureUsageTrackingSessionInvokesAction()
    {
        using var scope = new AppLocatorScope();
        var fixture = new TrackingEnabledFixture();
        var featureName = Guid.NewGuid().ToString();
        IFeatureUsageTrackingSession? captured = null;

        fixture.WithFeatureUsageTrackingSession(featureName, session => captured = session);

        await Assert.That(captured).IsNotNull();
        await Assert.That(captured?.FeatureName).IsEqualTo(featureName);
    }

    /// <summary>Verifies that WithFeatureUsageTrackingSession throws when the action is null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WithFeatureUsageTrackingSessionThrowsForNullAction()
    {
        using var scope = new AppLocatorScope();
        var fixture = new TrackingEnabledFixture();

        await Assert.That(() => fixture.WithFeatureUsageTrackingSession(FeatureName, NullArgument.Of<Action<IFeatureUsageTrackingSession>>(null))).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that WithFeatureUsageTrackingSession reports exceptions and rethrows them.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WithFeatureUsageTrackingSessionReportsAndRethrows()
    {
        using var scope = new AppLocatorScope();
        var fixture = new TrackingEnabledFixture();

        await Assert.That(() => fixture.WithFeatureUsageTrackingSession(
            FeatureName,
            static _ => throw new InvalidOperationException("boom"))).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies that WithSubFeatureUsageTrackingSession invokes the supplied action with a sub-feature session.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WithSubFeatureUsageTrackingSessionInvokesActionWithSubFeature()
    {
        using var scope = new AppLocatorScope();
        using var session = new DefaultFeatureUsageTrackingSession(Guid.NewGuid().ToString());
        var subFeatureName = Guid.NewGuid().ToString();
        IFeatureUsageTrackingSession? captured = null;

        session.WithSubFeatureUsageTrackingSession(subFeatureName, sub => captured = sub);

        await Assert.That(captured).IsNotNull();
        await Assert.That(captured?.FeatureName).IsEqualTo(subFeatureName);
    }

    /// <summary>Verifies that WithSubFeatureUsageTrackingSession throws when the action is null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WithSubFeatureUsageTrackingSessionThrowsForNullAction()
    {
        using var scope = new AppLocatorScope();
        using var session = new DefaultFeatureUsageTrackingSession(Guid.NewGuid().ToString());

        await Assert.That(() => session.WithSubFeatureUsageTrackingSession("sub", NullArgument.Of<Action<IFeatureUsageTrackingSession>>(null))).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that WithSubFeatureUsageTrackingSession reports exceptions and rethrows them.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WithSubFeatureUsageTrackingSessionReportsAndRethrows()
    {
        using var scope = new AppLocatorScope();
        using var session = new DefaultFeatureUsageTrackingSession(Guid.NewGuid().ToString());

        await Assert.That(() => session.WithSubFeatureUsageTrackingSession(
            "sub",
            static _ => throw new InvalidOperationException("boom"))).Throws<InvalidOperationException>();
    }

    /// <summary>A test type that opts in to feature usage tracking via the marker interface.</summary>
    private sealed class TrackingEnabledFixture : IEnableFeatureUsageTracking;
}
