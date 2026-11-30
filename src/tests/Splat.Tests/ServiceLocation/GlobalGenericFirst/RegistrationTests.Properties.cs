// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests.ServiceLocation.GenericFirst;

/// <summary>Property-based tests for <see cref="Registration{T}"/>.</summary>
public partial class RegistrationTests
{
    /// <summary>Verifies an instance registration only yields its instance and equals another with the same instance.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task InstanceRegistrationsOnlyYieldTheirInstance(CancellationToken cancellationToken) =>
        Gen.String.Null().SampleAsync(async value =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var registration = Registration<string>.FromInstance(value);

            await Assert.That(registration.IsFactory).IsFalse();
            await Assert.That(registration.TryGetFactory(out var factory)).IsFalse();
            await Assert.That((object?)factory).IsNull();
            await Assert.That((object?)registration.GetFactory()).IsNull();
            await Assert.That(registration.TryGetInstance(out var instance)).IsTrue();
            await Assert.That(instance).IsEqualTo(value);
            await Assert.That(registration.GetInstance()).IsEqualTo(value);
            await Assert.That(registration).IsEqualTo(Registration<string>.FromInstance(value));
        });

    /// <summary>Verifies a factory registration only yields its delegate and equals another built from the same delegate.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task FactoryRegistrationsOnlyYieldTheirFactory(CancellationToken cancellationToken) =>
        Gen.String.Null().SampleAsync(async value =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            Func<string?> function = () => value;
            var registration = Registration<string>.FromFactory(function);

            await Assert.That(registration.IsFactory).IsTrue();
            await Assert.That(registration.TryGetInstance(out var instance)).IsFalse();
            await Assert.That(instance).IsNull();
            await Assert.That(registration.GetInstance()).IsNull();
            await Assert.That(registration.TryGetFactory(out var factory)).IsTrue();
            await Assert.That((object?)factory).IsSameReferenceAs(function);
            await Assert.That((object?)registration.GetFactory()).IsSameReferenceAs(function);
            await Assert.That(registration).IsEqualTo(Registration<string>.FromFactory(function));
            await Assert.That(registration).IsNotEqualTo(Registration<string>.FromInstance(value));
        });
}
