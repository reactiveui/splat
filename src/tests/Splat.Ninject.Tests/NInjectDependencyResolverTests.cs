// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Ninject;

using Splat.Common.Test;
using Splat.Tests.ServiceLocation;

namespace Splat.Ninject.Tests;

/// <summary>Tests that verify the Ninject dependency resolver conforms to the base resolver contract.</summary>
[NotInParallel]
[InheritsTests]
public sealed class NInjectDependencyResolverTests : BaseDependencyResolverTests<NinjectDependencyResolver>
{
    /// <summary>
    /// Test to ensure container allows registration with null service type.
    /// Should really be brought down to the <see cref="BaseDependencyResolverTests{T}"/>,
    /// it fails for some of the DIs.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CanRegisterAndResolveNullTypes()
    {
        var resolver = GetDependencyResolver();

        const int foo = 5;

        // Explicitly cast to call the non-generic Register method with null service type
        resolver.Register(static () => foo, serviceType: null);

        const int bar = 4;
        const string contract = "foo";
        resolver.Register(static () => bar, serviceType: null, contract: contract);

        await Assert.That(resolver.HasRegistration(null)).IsTrue();

        var value = resolver.GetService(null);
        using (Assert.Multiple())
        {
            await Assert.That(value).IsEqualTo(foo);

            await Assert.That(resolver.HasRegistration(null, contract)).IsTrue();
        }

        value = resolver.GetService(null, contract);
        await Assert.That(value).IsEqualTo(bar);

        var values = resolver.GetServices(null);
        await Assert.That(values.Count()).IsEqualTo(1);

        resolver.UnregisterCurrent(null);

        var valuesNC = resolver.GetServices(null);
        await Assert.That(valuesNC.Count()).IsEqualTo(0);

        var valuesC = resolver.GetServices(null, contract);
        await Assert.That(valuesC.Count()).IsEqualTo(1);

        resolver.UnregisterAll(null);

        valuesNC = resolver.GetServices(null);
        await Assert.That(valuesNC.Count()).IsEqualTo(0);

        resolver.UnregisterAll(null, contract);

        valuesC = resolver.GetServices(null, contract);
        await Assert.That(valuesC.Count()).IsEqualTo(0);
    }

    /// <summary>Verifies that ServiceRegistrationCallback throws NotSupportedException for Ninject.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public override Task ServiceRegistrationCallbackGenericInvokedWhenServiceRegistered()
    {
        var resolver = GetDependencyResolver();
        _ = Assert.Throws<NotSupportedException>(() => resolver.ServiceRegistrationCallback<ViewModelOne>(static _ => { }));
        return Task.CompletedTask;
    }

    /// <summary>Verifies that ServiceRegistrationCallback throws NotSupportedException for Ninject.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public override Task ServiceRegistrationCallbackGenericWithExistingRegistrationInvokesImmediately()
    {
        var resolver = GetDependencyResolver();

        // Register a service first so the callback would normally fire immediately; Ninject still throws.
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));
        _ = Assert.Throws<NotSupportedException>(() => resolver.ServiceRegistrationCallback<ViewModelOne>(static _ => { }));
        return Task.CompletedTask;
    }

    /// <summary>Verifies that ServiceRegistrationCallback with contract throws NotSupportedException for Ninject.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public override Task ServiceRegistrationCallbackGenericWithContractInvokedWhenServiceRegistered()
    {
        var resolver = GetDependencyResolver();
        _ = Assert.Throws<NotSupportedException>(() => resolver.ServiceRegistrationCallback<ViewModelOne>("test", static _ => { }));
        return Task.CompletedTask;
    }

    /// <summary>Verifies that non-generic ServiceRegistrationCallback throws NotSupportedException for Ninject.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public override Task ServiceRegistrationCallbackNonGenericInvokedWhenServiceRegistered()
    {
        var resolver = GetDependencyResolver();
        _ = Assert.Throws<NotSupportedException>(() => resolver.ServiceRegistrationCallback(TestType.Erase(typeof(ViewModelOne)), static _ => { }));
        return Task.CompletedTask;
    }

    /// <summary>Verifies that non-generic ServiceRegistrationCallback with contract throws NotSupportedException for Ninject.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public override Task ServiceRegistrationCallbackNonGenericWithContractInvokedWhenServiceRegistered()
    {
        var resolver = GetDependencyResolver();
        _ = Assert.Throws<NotSupportedException>(() => resolver.ServiceRegistrationCallback(TestType.Erase(typeof(ViewModelOne)), "test", static _ => { }));
        return Task.CompletedTask;
    }

    /// <summary>Verifies that ServiceRegistrationCallback disposal throws NotSupportedException for Ninject.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public override Task ServiceRegistrationCallbackDisposalStopsReceivingNotifications()
    {
        var resolver = GetDependencyResolver();

        // The subscription disposable is never produced because Ninject throws before returning it.
        _ = Assert.Throws<NotSupportedException>(() => resolver.ServiceRegistrationCallback<ViewModelOne>(static _ => { }).Dispose());
        return Task.CompletedTask;
    }

    /// <summary>Verifies that ServiceRegistrationCallback with null callback throws NotSupportedException for Ninject.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public override async Task ServiceRegistrationCallbackNullCallbackThrows()
    {
        var resolver = GetDependencyResolver();

        // Ninject throws NotSupportedException before checking for null
        await Assert.That(() => resolver.ServiceRegistrationCallback<ViewModelOne>(NullArgument.Of<Action<IDisposable>>(null)))
            .Throws<NotSupportedException>();

        await Assert.That(() => resolver.ServiceRegistrationCallback(NonGenericServiceTypes.ViewModelOne, NullArgument.Of<Action<IDisposable>>(null)))
            .Throws<NotSupportedException>();
    }

    /// <summary>Verifies that ServiceRegistrationCallback invokes for each throws NotSupportedException for Ninject.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public override Task ServiceRegistrationCallbackGenericInvokesForEachExistingRegistration()
    {
        var resolver = GetDependencyResolver();

        // Register multiple services so the callback would normally fire for each; Ninject still throws.
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));
        _ = Assert.Throws<NotSupportedException>(() => resolver.ServiceRegistrationCallback<ViewModelOne>(static _ => { }));
        return Task.CompletedTask;
    }

    /// <summary>Verifies that Register after dispose throws NotSupportedException for Ninject (due to callbacks not implemented).</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public override Task RegisterAfterDisposeDoesNotInvokeCallbacks()
    {
        var resolver = GetDependencyResolver();
        resolver.Dispose();

        // After disposal, ServiceRegistrationCallback still throws NotSupportedException for Ninject.
        _ = Assert.Throws<NotSupportedException>(() => resolver.ServiceRegistrationCallback<ViewModelOne>(static _ => { }));
        return Task.CompletedTask;
    }

    /// <summary>Verifies that Dispose suppresses exceptions from callbacks (NotApplicable for Ninject as callbacks throw).</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public override Task DisposeSuppressesExceptionsFromCallbacks()
    {
        var resolver = GetDependencyResolver();

        // Callbacks can never be registered (Ninject throws), so disposal has nothing to suppress.
        _ = Assert.Throws<NotSupportedException>(() => resolver.ServiceRegistrationCallback<ViewModelOne>(static _ => { }));
        resolver.Dispose();
        return Task.CompletedTask;
    }

    /// <summary>Ninject doesn't invoke callbacks on disposal.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public override async Task DisposeInvokesCallbacks()
    {
        var resolver = GetDependencyResolver();

        // Ninject does not support registration callbacks, so there is nothing for disposal to invoke.
        await Assert.That(() => resolver.ServiceRegistrationCallback<ViewModelOne>(static _ => { }))
            .Throws<NotSupportedException>();
        await Assert.That(() =>
        {
            resolver.Dispose();
            return Task.CompletedTask;
        }).ThrowsNothing();
    }

    /// <summary>Ninject disposes the singleton-scoped services it activated on disposal.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public override async Task DisposeDisposesRegisteredServices()
    {
        var resolver = GetDependencyResolver();
        var disposableService = new DisposableTestService();
        resolver.RegisterLazySingleton(() => disposableService);

        _ = resolver.GetService<DisposableTestService>();
        await Assert.That(disposableService.IsDisposed).IsFalse();

        resolver.Dispose();

        // Ninject disposes the singleton-scoped services it activated when the kernel is disposed.
        await Assert.That(disposableService.IsDisposed).IsTrue();
    }

    /// <summary>Ninject does not create an unresolved lazy singleton just to dispose it.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public override async Task DisposeWithLazySingletonDoesNotCreateIfNotAccessed()
    {
        var resolver = GetDependencyResolver();
        var factoryCalled = false;
        resolver.RegisterLazySingleton<DisposableTestService>(() =>
        {
            factoryCalled = true;
            return new();
        });

        await Assert.That(factoryCalled).IsFalse();

        resolver.Dispose();

        // Ninject does not activate an unresolved singleton just to dispose it.
        await Assert.That(factoryCalled).IsFalse();
    }

    /// <summary>Ninject disposes a constructed singleton and rejects further resolution after disposal.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public override async Task DisposeWhileLazySingletonUnderConstructionDisposesServiceAndThrowsException()
    {
        var resolver = GetDependencyResolver();
        var disposableService = new DisposableTestService();
        resolver.RegisterLazySingleton(() => disposableService);

        _ = resolver.GetService<DisposableTestService>();

        resolver.Dispose();

        // Ninject disposes the constructed singleton and rejects further resolution once the kernel is disposed.
        await Assert.That(disposableService.IsDisposed).IsTrue();
        await Assert.That(() => resolver.GetService(TestType.Erase(typeof(DisposableTestService)))).Throws<ObjectDisposedException>();
    }

    /// <summary>Checks that removing an inferred binding by name leaves the typed binding alone.</summary>
    /// <returns>A task that completes after checking both bindings.</returns>
    [Test]
    public async Task UnregisterCurrentWithoutAServiceTypeLeavesTypedServicesInTheSameContract()
    {
        const string contract = "inferred";
        using var resolver = GetDependencyResolver();
        var typed = new ViewModelOne();
        resolver.Register(static () => new ViewModelOne(), null, contract);
        resolver.RegisterConstant(typed, contract);

        await Assert.That(resolver.HasRegistration(null, contract)).IsTrue();
        resolver.UnregisterCurrent(null, contract);

        await Assert.That(resolver.HasRegistration(null, contract)).IsFalse();
        await Assert.That(resolver.GetService<ViewModelOne>(contract)).IsSameReferenceAs(typed);
    }

    /// <inheritdoc />
    protected override NinjectDependencyResolver GetDependencyResolver() => new(new StandardKernel());
}
