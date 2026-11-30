// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests.ServiceLocation;

/// <summary>Property-based tests for <see cref="RegistrationSnapshot"/>.</summary>
public partial class RegistrationSnapshotTests
{
    /// <summary>The registration kind for a constant instance.</summary>
    private const int InstanceKind = 0;

    /// <summary>The longest registration list generated.</summary>
    private const int LongestRegistrationList = 10;

    /// <summary>Verifies only the last registration is used, factories run once at most and a null result reports failure.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task TryResolveLastUsesOnlyTheLastRegistration(CancellationToken cancellationToken) =>
        Gen.Select(Gen.Int[0, 1], Gen.String.Null()).Array[0, LongestRegistrationList].SampleAsync(async entries =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var invocations = new int[entries.Length];
            var registrations = new Registration<string>[entries.Length];
            for (var i = 0; i < entries.Length; i++)
            {
                var index = i;
                var (kind, value) = entries[i];
                registrations[i] = kind == InstanceKind
                    ? Registration<string>.FromInstance(value)
                    : Registration<string>.FromFactory(() =>
                    {
                        invocations[index]++;
                        return value;
                    });
            }

            var resolved = RegistrationSnapshot.TryResolveLast(registrations, out var instance);

            if (entries.Length == 0)
            {
                await Assert.That(resolved).IsFalse();
                await Assert.That(instance).IsNull();
                return;
            }

            var expected = entries[^1].Item2;
            await Assert.That(resolved).IsEqualTo(expected is not null);
            await Assert.That(instance).IsEqualTo(expected);
            for (var i = 0; i < entries.Length; i++)
            {
                var expectedRuns = i == entries.Length - 1 && entries[i].Item1 != InstanceKind ? 1 : 0;
                await Assert.That(invocations[i]).IsEqualTo(expectedRuns);
            }
        });
}
