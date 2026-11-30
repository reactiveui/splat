// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Splat.Tests.ServiceLocation.GenericFirst;

/// <summary>Property-based tests for <see cref="GlobalGenericFirstDependencyResolver"/>.</summary>
[InheritsTests]
public sealed class GlobalGenericFirstDependencyResolverPropertyTests : BaseDependencyResolverPropertyTests<GlobalGenericFirstDependencyResolver>
{
    /// <summary>The contract the callback listens to.</summary>
    private const string WantedContract = "wanted";

    /// <inheritdoc/>
    protected override bool TreatsEmptyContractAsDefault => false;

    /// <inheritdoc/>
    protected override bool MixesGenericAndTypeRegistrations => false;

    /// <summary>Verifies a registration callback ignores registrations of other service types and contracts.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegistrationCallbacksIgnoreOtherServicesAndContracts()
    {
        using var resolver = GetDependencyResolver();
        var calls = 0;
        using var subscription = resolver.ServiceRegistrationCallback<string>(WantedContract, _ => calls++);

        resolver.Register(static () => "other contract", "unwanted");
        resolver.Register(static () => 1);
        resolver.Register(static () => "no contract");
        await Assert.That(calls).IsEqualTo(0);

        resolver.Register(static () => "wanted value", WantedContract);
        await Assert.That(calls).IsEqualTo(1);
    }

    /// <inheritdoc/>
    protected override GlobalGenericFirstDependencyResolver GetDependencyResolver()
    {
        // The generic containers are static and outlive a resolver, so each sample starts from empty ones.
        GlobalGenericFirstDependencyResolver.Clear();
        return new();
    }
}
