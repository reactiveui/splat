// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Splat.Tests.ServiceLocation;

/// <summary>Tests for <see cref="RegistrationCallbacks"/>.</summary>
public partial class RegistrationCallbacksTests
{
    /// <summary>The number of registrations that already exist in the replay test.</summary>
    private const int ExistingRegistrations = 3;

    /// <summary>Verifies the callback runs once per existing registration with the subscription, which is returned.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ReplayExistingCallsOncePerRegistrationAndReturnsTheSubscription()
    {
        var subscription = new NoOpDisposable();
        var received = new List<IDisposable>();

        var result = RegistrationCallbacks.ReplayExisting(ExistingRegistrations, received.Add, subscription);

        await Assert.That(result).IsSameReferenceAs(subscription);
        await Assert.That(received).Count().IsEqualTo(ExistingRegistrations);
        await Assert.That(received.TrueForAll(d => ReferenceEquals(d, subscription))).IsTrue();
    }

    /// <summary>Verifies no existing registrations means the callback never runs.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ReplayExistingWithNoRegistrationsDoesNotCall()
    {
        var calls = 0;

        _ = RegistrationCallbacks.ReplayExisting(0, _ => calls++, new NoOpDisposable());

        await Assert.That(calls).IsEqualTo(0);
    }

    /// <summary>A subscription with nothing to release.</summary>
    private sealed class NoOpDisposable : IDisposable
    {
        /// <inheritdoc/>
        public void Dispose()
        {
        }
    }
}
