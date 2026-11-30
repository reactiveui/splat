// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests.ServiceLocation;

/// <summary>Property-based tests for <see cref="RegistrationCallbacks"/>.</summary>
public partial class RegistrationCallbacksTests
{
    /// <summary>The smallest existing-registration count generated, which includes negative counts.</summary>
    private const int SmallestExistingCount = -5;

    /// <summary>The largest existing-registration count generated.</summary>
    private const int LargestExistingCount = 30;

    /// <summary>Verifies the callback runs exactly max(count, 0) times, each with the subscription, and the subscription is returned.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReplayExistingInvokesTheCallbackOncePerExistingRegistration(CancellationToken cancellationToken) =>
        Gen.Int[SmallestExistingCount, LargestExistingCount].SampleAsync(async existing =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var subscription = new PropertyTrackingDisposable();
            var received = new List<IDisposable>();

            var result = RegistrationCallbacks.ReplayExisting(existing, received.Add, subscription);

            await Assert.That(result).IsSameReferenceAs(subscription);
            await Assert.That(received.Count).IsEqualTo(Math.Max(existing, 0));
            await Assert.That(received.TrueForAll(item => ReferenceEquals(item, subscription))).IsTrue();
        });

    /// <summary>A disposable used only as a distinct subscription instance.</summary>
    private sealed class PropertyTrackingDisposable : IDisposable
    {
        /// <inheritdoc/>
        public void Dispose()
        {
        }
    }
}
