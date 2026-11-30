// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Autofac;
using CsCheck;
using Splat.Tests.ServiceLocation;

namespace Splat.Autofac.Tests;

/// <summary>Runs the registration model against the mutable setup phase of Autofac.</summary>
[InheritsTests]
public sealed class AutofacDependencyResolverPropertyTests : BaseDependencyResolverPropertyTests<AutofacDependencyResolver>
{
    /// <summary>The key replayed into the application-wide container.</summary>
    private const string Name = "named";

    /// <inheritdoc/>
    protected override bool SupportsRegistrationCallbacks => false;

    /// <inheritdoc/>
    protected override bool SupportsUnregistration => false;

    /// <inheritdoc/>
    protected override bool TreatsWhitespaceContractAsDefault => true;

    /// <inheritdoc/>
    protected override bool DisposesConstants => false;

    /// <inheritdoc/>
    protected override bool DisposesResolvedLazySingletons => false;

    /// <summary>Checks that the built container preserves registrations and owns the singletons it builds.</summary>
    /// <returns>A task that completes after sampling registrations in the built lifetime scope.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task BuiltScopePreservesRegistrationOrderAndOwnsSingletons() =>
        Gen.Int.Array[1, 12].SampleAsync(static async values =>
        {
            var builder = new ContainerBuilder();
            using var resolver = new AutofacDependencyResolver(builder);
            RegisterSingletons(resolver, values);
            var container = builder.Build();
            var resolved = Array.Empty<TrackedValue>();
            try
            {
                resolver.SetLifetimeScope(container);
                resolved = [.. resolver.GetServices<TrackedValue>(Name)];
                await Assert.That(resolved.Select(static value => value.Value).SequenceEqual(values)).IsTrue();
                await Assert.That(resolver.GetServices<TrackedValue>(Name).SequenceEqual(resolved)).IsTrue();
                await Assert.That(resolver.GetServices<TrackedValue>()).IsEmpty();
            }
            finally
            {
                container.Dispose();
            }

            await Assert.That(Array.TrueForAll(resolved, static value => value.DisposeCount == 1)).IsTrue();
        });

    /// <summary>Checks that the built scope does not get a singleton whose factory disposed the adapter.</summary>
    /// <returns>A task that completes after checking the resolution failure and disposal.</returns>
    [Test]
    public async Task BuiltScopeRejectsSingletonReturnedAfterResolverDisposal()
    {
        var builder = new ContainerBuilder();
        var resolver = new AutofacDependencyResolver(builder);
        var service = new TrackedValue(0);
        RegisterSingleton(
            resolver,
            () =>
            {
                resolver.Dispose();
                return service;
            });

        await using var container = builder.Build();
        resolver.SetLifetimeScope(container);

        await Assert.That(() => resolver.GetService<TrackedValue>(Name)).Throws<ObjectDisposedException>();
        await Assert.That(service.DisposeCount).IsEqualTo(1);
    }

    /// <inheritdoc/>
    protected override AutofacDependencyResolver GetDependencyResolver() => new(new ContainerBuilder());

    /// <summary>Registers each value with its own singleton factory.</summary>
    /// <param name="resolver">The setup-phase resolver.</param>
    /// <param name="values">The values to register in order.</param>
    private static void RegisterSingletons(AutofacDependencyResolver resolver, int[] values)
    {
        foreach (var value in values)
        {
            RegisterSingleton(resolver, () => new TrackedValue(value));
        }
    }

    /// <summary>Registers a named singleton through the resolver interface during setup.</summary>
    /// <typeparam name="TResolver">The resolver type.</typeparam>
    /// <param name="resolver">The setup-phase resolver.</param>
    /// <param name="factory">The singleton factory.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void RegisterSingleton<TResolver>(TResolver resolver, Func<TrackedValue> factory)
        where TResolver : IDependencyResolver =>
        resolver.RegisterLazySingleton(factory, Name);

    /// <summary>A tracked service owned by the built container.</summary>
    /// <param name="value">The value stored by the factory.</param>
    private sealed class TrackedValue(int value) : IDisposable
    {
        /// <summary>Gets the value stored by the factory.</summary>
        public int Value { get; } = value;

        /// <summary>Gets the number of times the container disposed the service.</summary>
        public int DisposeCount { get; private set; }

        /// <inheritdoc/>
        public void Dispose() => DisposeCount++;
    }
}
