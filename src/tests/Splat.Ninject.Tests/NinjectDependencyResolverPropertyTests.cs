// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Ninject;
using Splat.Tests.ServiceLocation;

namespace Splat.Ninject.Tests;

/// <summary>Tests Ninject's use of named binding metadata.</summary>
[InheritsTests]
public sealed class NinjectDependencyResolverPropertyTests : BaseDependencyResolverPropertyTests<NinjectDependencyResolver>
{
    /// <inheritdoc/>
    protected override bool TreatsEmptyContractAsDefault => false;

    /// <inheritdoc/>
    protected override bool SupportsRegistrationCallbacks => false;

    /// <inheritdoc/>
    protected override bool ReportsDisposalDuringLazyConstruction => false;

    /// <inheritdoc/>
    protected override bool DisposesConstants => false;

    /// <summary>Checks that unkeyed registrations are not returned for explicitly named whitespace contracts.</summary>
    /// <returns>A task that completes after sampling whitespace contracts.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task WhitespaceContractsRemainExplicitNames() =>
        Gen.Int[0, 32].SampleAsync(static async count =>
        {
            var contract = new string(' ', count);
            using var resolver = new NinjectDependencyResolver(new StandardKernel());
            var plain = new object();
            var named = new object();
            resolver.RegisterConstant(plain);
            resolver.RegisterConstant(named, contract);

            await Assert.That(resolver.GetServices<object>().SequenceEqual([plain])).IsTrue();
            await Assert.That(resolver.GetServices<object>(contract).SequenceEqual([named])).IsTrue();
            resolver.UnregisterAll<object>(contract);
            await Assert.That(resolver.HasRegistration<object>(contract)).IsFalse();
            await Assert.That(resolver.GetService<object>()).IsSameReferenceAs(plain);
        });

    /// <inheritdoc/>
    protected override NinjectDependencyResolver GetDependencyResolver() => new(new StandardKernel());
}
