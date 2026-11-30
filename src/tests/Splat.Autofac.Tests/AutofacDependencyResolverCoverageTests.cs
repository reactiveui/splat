// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Autofac;

using Splat.Common.Test;

#pragma warning disable CS0618 // Type or member is obsolete

namespace Splat.Autofac.Tests;

/// <summary>Additional coverage tests for <see cref="AutofacDependencyResolver"/> edge cases.</summary>
public sealed class AutofacDependencyResolverCoverageTests
{
    /// <summary>A contract name used when exercising the contract-based registration APIs.</summary>
    private const string ContractName = "contract";

    /// <summary>Verifies that resolving the null service type without a registration yields <see langword="null"/>.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceWithNullTypeAndNoRegistrationReturnsNull()
    {
        var resolver = BuiltResolver();

        await Assert.That(resolver.GetService(null)).IsNull();
    }

    /// <summary>Verifies that resolving the null service type by contract without a registration yields <see langword="null"/>.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceWithNullTypeAndContractAndNoRegistrationReturnsNull()
    {
        var resolver = BuiltResolver();

        await Assert.That(resolver.GetService(null, ContractName)).IsNull();
    }

    /// <summary>Verifies that setting the lifetime scope twice throws.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SetLifetimeScopeWhenAlreadySetThrows()
    {
        var builder = new ContainerBuilder();
        var resolver = new AutofacDependencyResolver(builder);
        var scope = builder.Build();
        resolver.SetLifetimeScope(scope);

        await Assert.That(() => resolver.SetLifetimeScope(scope)).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies that the factory register throws once the lifetime scope has been set.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterFactoryAfterLifetimeScopeSetThrows()
    {
        var resolver = BuiltResolver();

        await Assert.That(() => resolver.Register(static () => new object(), TestType.Erase(typeof(object)))).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies that the contract factory register throws once the lifetime scope has been set.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterFactoryWithContractAfterLifetimeScopeSetThrows()
    {
        var resolver = BuiltResolver();

        await Assert.That(() => resolver.Register(static () => new object(), TestType.Erase(typeof(object)), ContractName)).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies that the generic type register throws once the lifetime scope has been set.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterGenericTypeAfterLifetimeScopeSetThrows()
    {
        var resolver = BuiltResolver();

        await Assert.That(() => resolver.Register<ViewModelOne, ViewModelOne>()).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies that the generic type register with contract throws once the lifetime scope has been set.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterGenericTypeWithContractAfterLifetimeScopeSetThrows()
    {
        var resolver = BuiltResolver();

        await Assert.That(() => resolver.Register<ViewModelOne, ViewModelOne>(ContractName)).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies that the constant register throws once the lifetime scope has been set.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterConstantAfterLifetimeScopeSetThrows()
    {
        var resolver = BuiltResolver();

        await Assert.That(() => resolver.RegisterConstant(new ViewModelOne())).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies that the constant register with contract throws once the lifetime scope has been set.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterConstantWithContractAfterLifetimeScopeSetThrows()
    {
        var resolver = BuiltResolver();

        await Assert.That(() => resolver.RegisterConstant(new ViewModelOne(), ContractName)).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies that the lazy singleton register throws once the lifetime scope has been set.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterLazySingletonAfterLifetimeScopeSetThrows()
    {
        var resolver = BuiltResolver();

        await Assert.That(() => resolver.RegisterLazySingleton(static () => new ViewModelOne())).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies that the lazy singleton register with contract throws once the lifetime scope has been set.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterLazySingletonWithContractAfterLifetimeScopeSetThrows()
    {
        var resolver = BuiltResolver();

        await Assert.That(() => resolver.RegisterLazySingleton(static () => new ViewModelOne(), ContractName)).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies that a generic type registered before the lifetime scope is set resolves from the built container.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterGenericTypeBeforeLifetimeScopeSetResolvesFromBuiltContainer()
    {
        var builder = new ContainerBuilder();
        using var resolver = new AutofacDependencyResolver(builder);
        resolver.Register<ViewModelOne, ViewModelOne>();
        resolver.SetLifetimeScope(builder.Build());

        await Assert.That(resolver.GetService<ViewModelOne>()).IsNotNull();
    }

    /// <summary>Verifies that disposing with a user-supplied lifetime scope set completes without throwing.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeWithLifetimeScopeSetDoesNotThrow()
    {
        var resolver = BuiltResolver();

        await Assert.That(() =>
        {
            resolver.Dispose();
            return Task.CompletedTask;
        }).ThrowsNothing();
    }

    /// <summary>Verifies that the finalizer-path dispose (disposing is <see langword="false"/>) leaves the container usable.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeWhenNotDisposingLeavesContainerUsable()
    {
        var builder = new ContainerBuilder();
        using var resolver = new DisposeProbeResolver(builder);
        resolver.RegisterConstant(new ViewModelOne());

        resolver.InvokeDispose(false);

        await Assert.That(resolver.GetService<ViewModelOne>()).IsNotNull();
    }

    /// <summary>Creates a resolver whose lifetime scope has already been set from a freshly built container.</summary>
    /// <returns>A built <see cref="AutofacDependencyResolver"/>.</returns>
    private static AutofacDependencyResolver BuiltResolver()
    {
        var builder = new ContainerBuilder();
        var resolver = new AutofacDependencyResolver(builder);
        resolver.SetLifetimeScope(builder.Build());
        return resolver;
    }

    /// <summary>A resolver subclass exposing the protected dispose overload so the finalizer path can be exercised.</summary>
    /// <param name="builder">The Autofac container builder.</param>
    private sealed class DisposeProbeResolver(ContainerBuilder builder) : AutofacDependencyResolver(builder)
    {
        /// <summary>Invokes the protected dispose overload.</summary>
        /// <param name="disposing">Whether the instance is disposing.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void InvokeDispose(bool disposing) => Dispose(disposing);
    }
}
