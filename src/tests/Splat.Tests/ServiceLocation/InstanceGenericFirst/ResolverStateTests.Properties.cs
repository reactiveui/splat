// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests.ServiceLocation;

/// <summary>Property-based tests for <see cref="ResolverState"/>.</summary>
public partial class ResolverStateTests
{
    /// <summary>The largest number of states created in one sample.</summary>
    private const int LargestStateCount = 30;

    /// <summary>Verifies identifiers are unique and increase, and the registration flag flips only once per state.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task IdentifiersIncreaseAndTheRegistrationFlagFlipsOnce(CancellationToken cancellationToken) =>
        Gen.Int[1, LargestStateCount].SampleAsync(async count =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var states = new ResolverState[count];
            for (var i = 0; i < count; i++)
            {
                states[i] = new();
            }

            for (var i = 1; i < count; i++)
            {
                await Assert.That(states[i].Id).IsGreaterThan(states[i - 1].Id);
            }

            foreach (var state in states)
            {
                await Assert.That(state.HasAnyRegistrations).IsFalse();
                await Assert.That(state.MarkHasRegistrations()).IsTrue();
                await Assert.That(state.MarkHasRegistrations()).IsFalse();
                await Assert.That(state.HasAnyRegistrations).IsTrue();
            }
        });
}
