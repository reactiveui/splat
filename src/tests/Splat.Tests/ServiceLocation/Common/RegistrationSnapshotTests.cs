// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Splat.Tests.ServiceLocation;

/// <summary>Tests for <see cref="RegistrationSnapshot"/>.</summary>
public class RegistrationSnapshotTests
{
    /// <summary>The value registered first.</summary>
    private const string Earlier = "earlier";

    /// <summary>The value registered last, which a resolve returns.</summary>
    private const string Latest = "latest";

    /// <summary>Verifies an empty snapshot resolves nothing.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TryResolveLastWithEmptySnapshotReturnsFalse()
    {
        var resolved = RegistrationSnapshot.TryResolveLast<string>([], out var instance);

        using (Assert.Multiple())
        {
            await Assert.That(resolved).IsFalse();
            await Assert.That(instance).IsNull();
        }
    }

    /// <summary>Verifies the last instance registration wins.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TryResolveLastReturnsTheLatestInstance()
    {
        var resolved = RegistrationSnapshot.TryResolveLast(
            [Registration<string>.FromInstance(Earlier), Registration<string>.FromInstance(Latest)],
            out var instance);

        using (Assert.Multiple())
        {
            await Assert.That(resolved).IsTrue();
            await Assert.That(instance).IsEqualTo(Latest);
        }
    }

    /// <summary>Verifies a factory registration is invoked to produce the instance.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TryResolveLastInvokesTheLatestFactory()
    {
        var resolved = RegistrationSnapshot.TryResolveLast(
            [Registration<string>.FromInstance(Earlier), Registration<string>.FromFactory(static () => Latest)],
            out var instance);

        using (Assert.Multiple())
        {
            await Assert.That(resolved).IsTrue();
            await Assert.That(instance).IsEqualTo(Latest);
        }
    }

    /// <summary>Verifies a factory that produces null resolves nothing.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TryResolveLastWithNullFactoryResultReturnsFalse() =>
        await Assert.That(RegistrationSnapshot.TryResolveLast([Registration<string>.FromFactory(static () => null)], out _)).IsFalse();

    /// <summary>Verifies a null instance registration resolves nothing.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TryResolveLastWithNullInstanceReturnsFalse() =>
        await Assert.That(RegistrationSnapshot.TryResolveLast([Registration<string>.FromInstance(null)], out _)).IsFalse();
}
