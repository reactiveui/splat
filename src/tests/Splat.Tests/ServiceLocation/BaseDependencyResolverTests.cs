// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using Splat.Common.Test;

namespace Splat.Tests.ServiceLocation;

/// <summary>Common tests for Dependency Resolver interaction with Splat.</summary>
/// <typeparam name="T">The dependency resolver to test.</typeparam>
[NotInParallel]
public abstract class BaseDependencyResolverTests<T>
    where T : IDependencyResolver
{
    /// <summary>The contract name used by tests that register a named service.</summary>
    private const string NamedContract = "named";

    /// <summary>Contract name reused across the registration-chain tests.</summary>
    private const string SevenContract = "seven";

    /// <summary>The minimum number of registrations expected when a service is registered more than once.</summary>
    private const int ExpectedMultipleRegistrationCount = 2;

    /// <summary>The minimum number of registration callback invocations expected.</summary>
    private const int ExpectedCallbackInvocationCount = 3;

    /// <summary>The locator scope created for the duration of each test.</summary>
    private AppLocatorScope? _appLocatorScope;

    /// <summary>Setup method to initialize AppLocatorScope before each test.</summary>
    [Before(Test)]
    public void SetUpAppLocatorScope() => _appLocatorScope = new();

    /// <summary>Teardown method to dispose AppLocatorScope after each test.</summary>
    [After(Test)]
    public void TearDownAppLocatorScope()
    {
        _appLocatorScope?.Dispose();
        _appLocatorScope = null;
    }

    /// <summary>Test to ensure Unregister doesn't cause an IndexOutOfRangeException.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task UnregisterCurrentDoesntThrowWhenListEmpty()
    {
        var resolver = GetDependencyResolver();
        var type = typeof(ILogManager);

        resolver.Register(static () => new DefaultLogManager(AppLocator.Current), type);
        resolver.Register(static () => new DefaultLogManager(AppLocator.Current), type, NamedContract);

        await Assert.That(() =>
        {
            resolver.UnregisterCurrent(type);
            resolver.UnregisterCurrent(type);
        }).ThrowsNothing();
    }

    /// <summary>Test to ensure UnregisterCurrent removes last entry.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task UnregisterCurrentRemoveLast()
    {
        var resolver = GetDependencyResolver();
        var type = typeof(ILogManager);

        resolver.Register(static () => new DefaultLogManager(AppLocator.Current), type);
        resolver.Register(static () => new FuncLogManager(static _ => new WrappingFullLogger(new DebugLogger())), type);
        resolver.Register(static () => new DefaultLogManager(AppLocator.Current), type, NamedContract);

        var service = resolver.GetService(type);
        await Assert.That(service).IsTypeOf<FuncLogManager>();

        resolver.UnregisterCurrent(type);

        service = resolver.GetService(type);
        await Assert.That(service).IsTypeOf<DefaultLogManager>();
    }

    /// <summary>Test to ensure Unregister doesn't cause an IndexOutOfRangeException.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task UnregisterCurrentByNameDoesntThrowWhenListEmpty()
    {
        var resolver = GetDependencyResolver();
        var type = typeof(ILogManager);
        const string contract = NamedContract;

        resolver.Register(static () => new DefaultLogManager(AppLocator.Current), type);
        resolver.Register(static () => new DefaultLogManager(AppLocator.Current), type, contract);

        await Assert.That(() =>
        {
            resolver.UnregisterCurrent(type, contract);
            resolver.UnregisterCurrent(type, contract);
        }).ThrowsNothing();
    }

    /// <summary>Test to ensure Unregister doesn't cause an IndexOutOfRangeException.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task UnregisterAllUnregisterCurrentDoesntThrowWhenListEmpty()
    {
        var resolver = GetDependencyResolver();
        var type = typeof(ILogManager);

        resolver.Register(static () => new DefaultLogManager(AppLocator.Current), type);
        resolver.Register(static () => new DefaultLogManager(AppLocator.Current), type, NamedContract);

        await Assert.That(() =>
        {
            resolver.UnregisterAll(type);
            resolver.UnregisterCurrent(type);
        }).ThrowsNothing();
    }

    /// <summary>Test to ensure Unregister doesn't cause an IndexOutOfRangeException.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task UnregisterAllByContractUnregisterCurrentDoesntThrowWhenListEmpty()
    {
        var resolver = GetDependencyResolver();
        var type = typeof(ILogManager);
        const string contract = NamedContract;

        resolver.Register(static () => new DefaultLogManager(AppLocator.Current), type);
        resolver.Register(static () => new DefaultLogManager(AppLocator.Current), type, contract);

        await Assert.That(() =>
        {
            resolver.UnregisterAll(type, contract);
            resolver.UnregisterCurrent(type, contract);
        }).ThrowsNothing();
    }

    /// <summary>Ensures <see cref="IReadonlyDependencyResolver.GetServices(Type, string)"/> never returns null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesShouldNeverReturnNull()
    {
        var resolver = GetDependencyResolver();

        using (Assert.Multiple())
        {
            await Assert.That(resolver.GetServices<string>()).IsNotNull();
            await Assert.That(resolver.GetServices<string>("Landscape")).IsNotNull();
        }
    }

    /// <summary>Tests for ensuring Has Registration method behaves when using contracts.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task HasRegistration()
    {
        var type = typeof(string);
        const string contractOne = "ContractOne";
        const string contractTwo = "ContractTwo";
        var resolver = GetDependencyResolver();

        using (Assert.Multiple())
        {
            await Assert.That(resolver.HasRegistration(type)).IsFalse();
            await Assert.That(resolver.HasRegistration(type, contractOne)).IsFalse();
            await Assert.That(resolver.HasRegistration(type, contractTwo)).IsFalse();
        }

        resolver.Register(static () => "unnamed", type);
        using (Assert.Multiple())
        {
            await Assert.That(resolver.HasRegistration(type)).IsTrue();
            await Assert.That(resolver.HasRegistration(type, contractOne)).IsFalse();
            await Assert.That(resolver.HasRegistration(type, contractTwo)).IsFalse();
        }

        resolver.UnregisterAll(type);

        resolver.Register(static () => contractOne, type, contractOne);
        using (Assert.Multiple())
        {
            await Assert.That(resolver.HasRegistration(type)).IsFalse();
            await Assert.That(resolver.HasRegistration(type, contractOne)).IsTrue();
            await Assert.That(resolver.HasRegistration(type, contractTwo)).IsFalse();
        }

        resolver.UnregisterAll(type, contractOne);

        resolver.Register(static () => contractTwo, type, contractTwo);
        using (Assert.Multiple())
        {
            await Assert.That(resolver.HasRegistration(type)).IsFalse();
            await Assert.That(resolver.HasRegistration(type, contractOne)).IsFalse();
            await Assert.That(resolver.HasRegistration(type, contractTwo)).IsTrue();
        }
    }

    /// <summary>Nulls the resolver tests.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task NullResolverTests()
    {
        var resolver1 = NullArgument.Of<IMutableDependencyResolver>(null);
        var resolver2 = NullArgument.Of<IDependencyResolver>(null);

        await Assert.That(() => resolver2.WithResolver().Dispose()).Throws<ArgumentNullException>();
        await Assert.That(() => resolver1.RegisterLazySingleton(static () => new DefaultLogManager(AppLocator.Current), typeof(ILogManager))).Throws<ArgumentNullException>();
        await Assert.That(() => resolver1.RegisterLazySingletonAnd(static () => new DefaultLogManager(AppLocator.Current), typeof(ILogManager))).Throws<ArgumentNullException>();
        await Assert.That(() => resolver1.RegisterLazySingletonAnd<ViewModelOne>("eight")).Throws<ArgumentNullException>();
        await Assert.That(() => resolver1.RegisterLazySingletonAnd<DefaultLogManager>(static () => new(AppLocator.Current), SevenContract)).Throws<ArgumentNullException>();
        await Assert.That(() => resolver1.RegisterAnd<ViewModelOne>()).Throws<ArgumentNullException>();
        await Assert.That(() => resolver1.RegisterAnd(static () => new DefaultLogManager(AppLocator.Current))).Throws<ArgumentNullException>();
        await Assert.That(() => resolver1.RegisterAnd<IViewModelOne>(static () => new ViewModelOne())).Throws<ArgumentNullException>();
        await Assert.That(() => resolver1.RegisterConstantAnd(new ViewModelOne())).Throws<ArgumentNullException>();
        await Assert.That(() => resolver1.RegisterConstantAnd(new ViewModelOne())).Throws<ArgumentNullException>();
        await Assert.That(() => resolver1.RegisterConstantAnd<ViewModelOne>()).Throws<ArgumentNullException>();
    }

    /// <summary>Registers the resolver and tests.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterAndTests()
    {
        var resolver = GetDependencyResolver();

        await Assert.That(() => resolver.RegisterAnd(NullArgument.Of<Func<IViewModelOne>>(null))).Throws<ArgumentNullException>();

        resolver.RegisterAnd<ViewModelOne>("one")
                .RegisterAnd<IViewModelOne, ViewModelOne>("two")
                .RegisterAnd(static () => new DefaultLogManager(AppLocator.Current), "three")
                .RegisterAnd<IViewModelOne>(static () => new ViewModelOne(), "four")
                .RegisterConstantAnd<ViewModelOne>("five")
                .RegisterConstantAnd(new ViewModelOne(), "six")
                .RegisterLazySingletonAnd(static () => new DefaultLogManager(AppLocator.Current), typeof(ILogManager), SevenContract)
                .RegisterLazySingletonAnd<ViewModelOne>("eight")
                .RegisterLazySingletonAnd(static () => new DefaultLogManager(AppLocator.Current), SevenContract)
                .Register<IViewModelOne, ViewModelOne>();
    }

    /// <summary>Test generic GetService without contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task GetServiceGenericWithoutContractReturnsService()
    {
        var resolver = GetDependencyResolver();
        resolver.RegisterConstant(new ViewModelOne());

        var result = resolver.GetService<ViewModelOne>();

        await Assert.That(result).IsNotNull();
    }

    /// <summary>Test generic GetService with contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task GetServiceGenericWithContractReturnsService()
    {
        var resolver = GetDependencyResolver();
        const string contract = "test";
        resolver.RegisterConstant(new ViewModelOne(), contract);

        var result = resolver.GetService<ViewModelOne>(contract);

        await Assert.That(result).IsNotNull();
    }

    /// <summary>Test generic GetService returns null for unregistered service.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task GetServiceGenericUnregisteredReturnsNull()
    {
        var resolver = GetDependencyResolver();

        var result = resolver.GetService<ViewModelOne>();

        await Assert.That(result).IsNull();
    }

    /// <summary>Test generic GetServices returns all registered services.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task GetServicesGenericReturnsAllServices()
    {
        var resolver = GetDependencyResolver();
        resolver.Register(static () => new ViewModelOne());
        resolver.Register(static () => new ViewModelOne());

        var results = resolver.GetServices<ViewModelOne>().ToList();

        await Assert.That(results).Count().IsGreaterThanOrEqualTo(ExpectedMultipleRegistrationCount);
    }

    /// <summary>Test generic GetServices with contract returns only contract services.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task GetServicesGenericWithContractReturnsContractServices()
    {
        var resolver = GetDependencyResolver();
        const string contract = "test";
        resolver.Register(static () => new ViewModelOne());
        resolver.Register(static () => new ViewModelOne(), contract);

        var results = resolver.GetServices<ViewModelOne>(contract).ToList();

        await Assert.That(results).Count().IsGreaterThanOrEqualTo(1);
    }

    /// <summary>Test generic HasRegistration returns true when registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task HasRegistrationGenericWithoutContractReturnsTrueWhenRegistered()
    {
        var resolver = GetDependencyResolver();
        resolver.RegisterConstant(new ViewModelOne());

        var result = resolver.HasRegistration<ViewModelOne>();

        await Assert.That(result).IsTrue();
    }

    /// <summary>Test generic HasRegistration with contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task HasRegistrationGenericWithContractReturnsTrueWhenRegistered()
    {
        var resolver = GetDependencyResolver();
        const string contract = "test";
        resolver.RegisterConstant(new ViewModelOne(), contract);

        var result = resolver.HasRegistration<ViewModelOne>(contract);

        await Assert.That(result).IsTrue();
    }

    /// <summary>Test generic HasRegistration returns false when not registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task HasRegistrationGenericNotRegisteredReturnsFalse()
    {
        var resolver = GetDependencyResolver();

        var result = resolver.HasRegistration<ViewModelOne>();

        await Assert.That(result).IsFalse();
    }

    /// <summary>Test generic Register with factory function.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task RegisterGenericWithFactoryRegistersService()
    {
        var resolver = GetDependencyResolver();
        resolver.Register(static () => new ViewModelOne());

        var result = resolver.GetService<ViewModelOne>();

        await Assert.That(result).IsNotNull();
    }

    /// <summary>Test generic Register with factory and contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task RegisterGenericWithFactoryAndContractRegistersService()
    {
        var resolver = GetDependencyResolver();
        const string contract = "test";
        resolver.Register(static () => new ViewModelOne(), contract);

        var result = resolver.GetService<ViewModelOne>(contract);

        await Assert.That(result).IsNotNull();
    }

    /// <summary>Test generic Register with TService and TImplementation.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task RegisterGenericWithServiceAndImplementationRegistersService()
    {
        var resolver = GetDependencyResolver();
        resolver.Register<IViewModelOne, ViewModelOne>();

        var result = resolver.GetService<IViewModelOne>();

        await Assert.That(result).IsNotNull();
        await Assert.That(result).IsTypeOf<ViewModelOne>();
    }

    /// <summary>Test generic Register with TService, TImplementation, and contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task RegisterGenericWithServiceImplementationAndContractRegistersService()
    {
        var resolver = GetDependencyResolver();
        const string contract = "test";
        resolver.Register<IViewModelOne, ViewModelOne>(contract);

        var result = resolver.GetService<IViewModelOne>(contract);

        await Assert.That(result).IsNotNull();
        await Assert.That(result).IsTypeOf<ViewModelOne>();
    }

    /// <summary>Test generic RegisterConstant creates singleton.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task RegisterConstantGenericCreatesSingleton()
    {
        var resolver = GetDependencyResolver();
        var instance = new ViewModelOne();
        resolver.RegisterConstant(instance);

        var result1 = resolver.GetService<ViewModelOne>();
        var result2 = resolver.GetService<ViewModelOne>();

        await Assert.That(result1).IsSameReferenceAs(instance);
        await Assert.That(result2).IsSameReferenceAs(instance);
    }

    /// <summary>Test generic RegisterConstant with contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task RegisterConstantGenericWithContractCreatesSingleton()
    {
        var resolver = GetDependencyResolver();
        const string contract = "test";
        var instance = new ViewModelOne();
        resolver.RegisterConstant(instance, contract);

        var result = resolver.GetService<ViewModelOne>(contract);

        await Assert.That(result).IsSameReferenceAs(instance);
    }

    /// <summary>Test generic RegisterLazySingleton creates singleton on first access.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task RegisterLazySingletonGenericCreatesSingletonOnFirstAccess()
    {
        var resolver = GetDependencyResolver();
        var callCount = 0;

        resolver.RegisterLazySingleton<ViewModelOne>(() =>
        {
            callCount++;
            return new();
        });

        await Assert.That(callCount).IsEqualTo(0); // Not called yet

        var result1 = resolver.GetService<ViewModelOne>();
        await Assert.That(callCount).IsEqualTo(1); // Called once
        await Assert.That(result1).IsNotNull();

        var result2 = resolver.GetService<ViewModelOne>();
        await Assert.That(callCount).IsEqualTo(1); // Not called again

        await Assert.That(result1).IsSameReferenceAs(result2);
    }

    /// <summary>Test generic RegisterLazySingleton with contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task RegisterLazySingletonGenericWithContractCreatesSingleton()
    {
        var resolver = GetDependencyResolver();
        const string contract = "test";

        resolver.RegisterLazySingleton<ViewModelOne>(static () => new(), contract);

        var result1 = resolver.GetService<ViewModelOne>(contract);
        var result2 = resolver.GetService<ViewModelOne>(contract);

        await Assert.That(result1).IsNotNull();
        await Assert.That(result1).IsSameReferenceAs(result2);
    }

    /// <summary>Test generic UnregisterCurrent removes last registration.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task UnregisterCurrentGenericRemovesLastRegistration()
    {
        var resolver = GetDependencyResolver();
        var instance1 = new ViewModelOne();
        var instance2 = new ViewModelOne();

        resolver.RegisterConstant(instance1);
        resolver.RegisterConstant(instance2);

        var beforeUnregister = resolver.GetService<ViewModelOne>();
        await Assert.That(beforeUnregister).IsSameReferenceAs(instance2);

        resolver.UnregisterCurrent<ViewModelOne>();

        var afterUnregister = resolver.GetService<ViewModelOne>();
        await Assert.That(afterUnregister).IsSameReferenceAs(instance1);
    }

    /// <summary>Test generic UnregisterCurrent with contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task UnregisterCurrentGenericWithContractRemovesRegistration()
    {
        var resolver = GetDependencyResolver();
        const string contract = "test";
        resolver.RegisterConstant(new ViewModelOne(), contract);

        await Assert.That(resolver.HasRegistration<ViewModelOne>(contract)).IsTrue();

        resolver.UnregisterCurrent<ViewModelOne>(contract);

        await Assert.That(resolver.HasRegistration<ViewModelOne>(contract)).IsFalse();
    }

    /// <summary>Test generic UnregisterAll removes all registrations.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task UnregisterAllGenericRemovesAllRegistrations()
    {
        var resolver = GetDependencyResolver();
        resolver.RegisterConstant(new ViewModelOne());
        resolver.Register(static () => new ViewModelOne());

        await Assert.That(resolver.HasRegistration<ViewModelOne>()).IsTrue();

        resolver.UnregisterAll<ViewModelOne>();

        await Assert.That(resolver.HasRegistration<ViewModelOne>()).IsFalse();
    }

    /// <summary>Test generic UnregisterAll with contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task UnregisterAllGenericWithContractRemovesAllContractRegistrations()
    {
        var resolver = GetDependencyResolver();
        const string contract = "test";
        resolver.RegisterConstant(new ViewModelOne(), contract);
        resolver.Register(static () => new ViewModelOne(), contract);

        await Assert.That(resolver.HasRegistration<ViewModelOne>(contract)).IsTrue();

        resolver.UnregisterAll<ViewModelOne>(contract);

        await Assert.That(resolver.HasRegistration<ViewModelOne>(contract)).IsFalse();
    }

    /// <summary>Test ServiceRegistrationCallback generic version is invoked when service is registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task ServiceRegistrationCallbackGenericInvokedWhenServiceRegistered()
    {
        var resolver = GetDependencyResolver();
        var callbackInvoked = false;

        using var subscription = resolver.ServiceRegistrationCallback<ViewModelOne>(_ => callbackInvoked = true);

        await Assert.That(callbackInvoked).IsFalse();

        resolver.Register(static () => new ViewModelOne());

        await Assert.That(callbackInvoked).IsTrue();
    }

    /// <summary>Test ServiceRegistrationCallback generic version with existing registration invokes immediately.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task ServiceRegistrationCallbackGenericWithExistingRegistrationInvokesImmediately()
    {
        var resolver = GetDependencyResolver();
        resolver.Register(static () => new ViewModelOne());

        var callbackInvoked = false;

        using var subscription = resolver.ServiceRegistrationCallback<ViewModelOne>(_ => callbackInvoked = true);

        await Assert.That(callbackInvoked).IsTrue();
    }

    /// <summary>Test ServiceRegistrationCallback generic with contract version is invoked.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task ServiceRegistrationCallbackGenericWithContractInvokedWhenServiceRegistered()
    {
        var resolver = GetDependencyResolver();
        const string contract = "test";
        var callbackInvoked = false;

        using var subscription = resolver.ServiceRegistrationCallback<ViewModelOne>(contract, _ => callbackInvoked = true);

        await Assert.That(callbackInvoked).IsFalse();

        resolver.Register(static () => new ViewModelOne(), contract);

        await Assert.That(callbackInvoked).IsTrue();
    }

    /// <summary>Test ServiceRegistrationCallback non-generic version is invoked.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task ServiceRegistrationCallbackNonGenericInvokedWhenServiceRegistered()
    {
        var resolver = GetDependencyResolver();
        var callbackInvoked = false;

        using var subscription = resolver.ServiceRegistrationCallback(TestType.Erase(typeof(ViewModelOne)), _ => callbackInvoked = true);

        await Assert.That(callbackInvoked).IsFalse();

        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));

        await Assert.That(callbackInvoked).IsTrue();
    }

    /// <summary>Test ServiceRegistrationCallback non-generic with contract version is invoked.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task ServiceRegistrationCallbackNonGenericWithContractInvokedWhenServiceRegistered()
    {
        var resolver = GetDependencyResolver();
        const string contract = "test";
        var callbackInvoked = false;

        using var subscription = resolver.ServiceRegistrationCallback(
            TestType.Erase(typeof(ViewModelOne)),
            contract,
            _ => callbackInvoked = true);

        await Assert.That(callbackInvoked).IsFalse();

        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne), contract);

        await Assert.That(callbackInvoked).IsTrue();
    }

    /// <summary>Test ServiceRegistrationCallback disposal stops receiving notifications.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task ServiceRegistrationCallbackDisposalStopsReceivingNotifications()
    {
        var resolver = GetDependencyResolver();
        var callbackCount = 0;

        var subscription = resolver.ServiceRegistrationCallback<ViewModelOne>(_ => callbackCount++);

        resolver.Register(static () => new ViewModelOne());
        await Assert.That(callbackCount).IsEqualTo(1);

        subscription.Dispose();

        resolver.Register(static () => new ViewModelOne());
        await Assert.That(callbackCount).IsEqualTo(1); // Should not increment
    }

    /// <summary>Test ServiceRegistrationCallback with null callback throws.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task ServiceRegistrationCallbackNullCallbackThrows()
    {
        var resolver = GetDependencyResolver();

        await Assert.That(() => resolver.ServiceRegistrationCallback<ViewModelOne>(NullArgument.Of<Action<IDisposable>>(null)))
            .Throws<ArgumentNullException>();

        await Assert.That(() => resolver.ServiceRegistrationCallback(NonGenericServiceTypes.ViewModelOne, NullArgument.Of<Action<IDisposable>>(null)))
            .Throws<ArgumentNullException>();
    }

    /// <summary>Test Dispose can be called multiple times without throwing.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task DisposeDoubleDisposeDoesNotThrow()
    {
        var resolver = GetDependencyResolver();

        await Assert.That(() =>
        {
            resolver.Dispose();
            resolver.Dispose();
            return Task.CompletedTask;
        }).ThrowsNothing();
    }

    /// <summary>Test Dispose disposes registered IDisposable services.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task DisposeDisposesRegisteredServices()
    {
        var resolver = GetDependencyResolver();
        var disposableService = new DisposableTestService();

        resolver.RegisterConstant(disposableService);

        await Assert.That(disposableService.IsDisposed).IsFalse();

        resolver.Dispose();

        await Assert.That(disposableService.IsDisposed).IsTrue();
    }

    /// <summary>Test Dispose does not create lazy services just to dispose them.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task DisposeWithLazySingletonDoesNotCreateIfNotAccessed()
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

        // Factory should not be called during disposal if lazy value was never accessed
        await Assert.That(factoryCalled).IsFalse();
    }

    /// <summary>Test Dispose invokes registered callbacks.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task DisposeInvokesCallbacks()
    {
        var resolver = GetDependencyResolver();
        var callbackInvoked = false;

        _ = resolver.ServiceRegistrationCallback<ViewModelOne>(_ => callbackInvoked = true);

        resolver.Dispose();

        await Assert.That(callbackInvoked).IsTrue();
    }

    /// <summary>Test GetService with null contract delegates to non-contract version.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task GetServiceGenericWithNullContractDelegatesToNonContract()
    {
        var resolver = GetDependencyResolver();
        var instance = new ViewModelOne();
        resolver.RegisterConstant(instance);

        var result = resolver.GetService<ViewModelOne>(null);

        await Assert.That(result).IsSameReferenceAs(instance);
    }

    /// <summary>Test GetService non-generic with null contract returns null when no registrations.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task GetServiceNonGenericWithContractReturnsNullWhenEmpty()
    {
        var resolver = GetDependencyResolver();

        var result = resolver.GetService(TestType.Erase(typeof(ViewModelOne)), "test");

        await Assert.That(result).IsNull();
    }

    /// <summary>Test GetServices with null contract delegates to non-contract version.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task GetServicesGenericWithNullContractDelegatesToNonContract()
    {
        var resolver = GetDependencyResolver();
        resolver.Register(static () => new ViewModelOne());

        var results = resolver.GetServices<ViewModelOne>(null).ToList();

        await Assert.That(results).Count().IsGreaterThanOrEqualTo(1);
    }

    /// <summary>Test GetServices non-generic with null contract delegates to non-contract version.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task GetServicesNonGenericWithNullContractDelegatesToNonContract()
    {
        var resolver = GetDependencyResolver();
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));

        var results = resolver.GetServices(typeof(ViewModelOne), null).ToList();

        await Assert.That(results).Count().IsGreaterThanOrEqualTo(1);
    }

    /// <summary>Test GetServices non-generic with contract returns empty when no registrations.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task GetServicesNonGenericWithContractReturnsEmptyWhenNoRegistrations()
    {
        var resolver = GetDependencyResolver();

        var results = resolver.GetServices(TestType.Erase(typeof(ViewModelOne)), "test").ToList();

        await Assert.That(results).IsEmpty();
    }

    /// <summary>Test HasRegistration with null contract delegates to non-contract version.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task HasRegistrationGenericWithNullContractDelegatesToNonContract()
    {
        var resolver = GetDependencyResolver();
        resolver.RegisterConstant(new ViewModelOne());

        var result = resolver.HasRegistration<ViewModelOne>(null);

        await Assert.That(result).IsTrue();
    }

    /// <summary>Test HasRegistration generic with contract returns false when no registrations.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task HasRegistrationGenericWithContractReturnsFalseWhenEmpty()
    {
        var resolver = GetDependencyResolver();

        var result = resolver.HasRegistration<ViewModelOne>("test");

        await Assert.That(result).IsFalse();
    }

    /// <summary>Test HasRegistration non-generic with null contract delegates to non-contract version.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task HasRegistrationNonGenericWithNullContractDelegatesToNonContract()
    {
        var resolver = GetDependencyResolver();
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));

        var result = resolver.HasRegistration(typeof(ViewModelOne), null);

        await Assert.That(result).IsTrue();
    }

    /// <summary>Test Register with null contract delegates to non-contract version.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task RegisterGenericWithNullContractDelegatesToNonContract()
    {
        var resolver = GetDependencyResolver();
        resolver.Register(static () => new ViewModelOne(), null);

        var result = resolver.GetService<ViewModelOne>();

        await Assert.That(result).IsNotNull();
    }

    /// <summary>Test Register non-generic with null contract delegates to non-contract version.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task RegisterNonGenericWithNullContractDelegatesToNonContract()
    {
        var resolver = GetDependencyResolver();
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne), null);

        var result = resolver.GetService(TestType.Erase(typeof(ViewModelOne)));

        await Assert.That(result).IsNotNull();
    }

    /// <summary>Test Register with TService and TImplementation and null contract delegates to non-contract version.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task RegisterGenericWithServiceImplementationAndNullContractDelegatesToNonContract()
    {
        var resolver = GetDependencyResolver();
        resolver.Register<IViewModelOne, ViewModelOne>(null);

        var result = resolver.GetService<IViewModelOne>();

        await Assert.That(result).IsNotNull();
        await Assert.That(result).IsTypeOf<ViewModelOne>();
    }

    /// <summary>Test RegisterConstant with null contract delegates to non-contract version.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task RegisterConstantGenericWithNullContractDelegatesToNonContract()
    {
        var resolver = GetDependencyResolver();
        var instance = new ViewModelOne();
        resolver.RegisterConstant(instance, null);

        var result = resolver.GetService<ViewModelOne>();

        await Assert.That(result).IsSameReferenceAs(instance);
    }

    /// <summary>Test RegisterLazySingleton with null contract delegates to non-contract version.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task RegisterLazySingletonGenericWithNullContractDelegatesToNonContract()
    {
        var resolver = GetDependencyResolver();
        resolver.RegisterLazySingleton<ViewModelOne>(static () => new(), null);

        var result1 = resolver.GetService<ViewModelOne>();
        var result2 = resolver.GetService<ViewModelOne>();

        await Assert.That(result1).IsNotNull();
        await Assert.That(result1).IsSameReferenceAs(result2);
    }

    /// <summary>Test UnregisterCurrent with null contract delegates to non-contract version.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task UnregisterCurrentGenericWithNullContractDelegatesToNonContract()
    {
        var resolver = GetDependencyResolver();
        var instance1 = new ViewModelOne();
        var instance2 = new ViewModelOne();

        resolver.RegisterConstant(instance1);
        resolver.RegisterConstant(instance2);

        resolver.UnregisterCurrent<ViewModelOne>(null);

        var result = resolver.GetService<ViewModelOne>();
        await Assert.That(result).IsSameReferenceAs(instance1);
    }

    /// <summary>Test UnregisterCurrent non-generic with null contract delegates to non-contract version.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task UnregisterCurrentNonGenericWithNullContractDelegatesToNonContract()
    {
        var resolver = GetDependencyResolver();
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));

        resolver.UnregisterCurrent(typeof(ViewModelOne), null);

        await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ViewModelOne)))).IsTrue();
    }

    /// <summary>Test UnregisterAll with null contract delegates to non-contract version.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task UnregisterAllGenericWithNullContractDelegatesToNonContract()
    {
        var resolver = GetDependencyResolver();
        resolver.RegisterConstant(new ViewModelOne());
        resolver.Register(static () => new ViewModelOne());

        resolver.UnregisterAll<ViewModelOne>(null);

        await Assert.That(resolver.HasRegistration<ViewModelOne>()).IsFalse();
    }

    /// <summary>Test UnregisterAll non-generic with null contract delegates to non-contract version.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task UnregisterAllNonGenericWithNullContractDelegatesToNonContract()
    {
        var resolver = GetDependencyResolver();
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));

        resolver.UnregisterAll(typeof(ViewModelOne), null);

        await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(ViewModelOne)))).IsFalse();
    }

    /// <summary>Test GetServices combines generic and non-generic registrations.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task GetServicesGenericCombinesGenericAndNonGenericResults()
    {
        var resolver = GetDependencyResolver();
        resolver.Register(static () => new ViewModelOne());
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));

        var results = resolver.GetServices<ViewModelOne>().ToList();

        await Assert.That(results).Count().IsGreaterThanOrEqualTo(ExpectedMultipleRegistrationCount);
    }

    /// <summary>Test GetServices with contract combines generic and non-generic registrations.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task GetServicesGenericWithContractCombinesGenericAndNonGenericResults()
    {
        var resolver = GetDependencyResolver();
        const string contract = "test";
        resolver.Register(static () => new ViewModelOne(), contract);
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne), contract);

        var results = resolver.GetServices<ViewModelOne>(contract).ToList();

        await Assert.That(results).Count().IsGreaterThanOrEqualTo(ExpectedMultipleRegistrationCount);
    }

    /// <summary>Test ServiceRegistrationCallback invokes callback for each existing registration.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task ServiceRegistrationCallbackGenericInvokesForEachExistingRegistration()
    {
        var resolver = GetDependencyResolver();
        resolver.Register(static () => new ViewModelOne());
        resolver.Register(static () => new ViewModelOne());
        resolver.Register(static () => new ViewModelOne());

        var callbackCount = 0;

        using var subscription = resolver.ServiceRegistrationCallback<ViewModelOne>(_ => callbackCount++);

        await Assert.That(callbackCount).IsGreaterThanOrEqualTo(ExpectedCallbackInvocationCount);
    }

    /// <summary>Test Dispose handles exceptions from callbacks gracefully.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task DisposeSuppressesExceptionsFromCallbacks()
    {
        var resolver = GetDependencyResolver();

        _ = resolver.ServiceRegistrationCallback<ViewModelOne>(static _ => throw new InvalidOperationException("Test exception"));

        await Assert.That(() =>
        {
            resolver.Dispose();
            return Task.CompletedTask;
        }).ThrowsNothing();
    }

    /// <summary>Test Dispose handles exceptions from service disposal gracefully.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task DisposeSuppressesExceptionsFromServiceDisposal()
    {
        var resolver = GetDependencyResolver();
        var throwingService = new ThrowingDisposableService();

        resolver.RegisterConstant(throwingService);

        await Assert.That(() =>
        {
            resolver.Dispose();
            return Task.CompletedTask;
        }).ThrowsNothing();
    }

    /// <summary>Test registration callbacks are not invoked after disposal.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task RegisterAfterDisposeDoesNotInvokeCallbacks()
    {
        var resolver = GetDependencyResolver();
        var callbackCount = 0;

        _ = resolver.ServiceRegistrationCallback<ViewModelOne>(_ => callbackCount++);

        resolver.Dispose();

        var countAfterDispose = callbackCount;

        await Assert.That(() => resolver.Register(static () => new ViewModelOne())).Throws<ObjectDisposedException>();

        await Assert.That(callbackCount).IsEqualTo(countAfterDispose);
    }

    /// <summary>Test RegisterLazySingleton unwrapping in non-generic GetService.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task GetServiceNonGenericUnwrapsLazySingleton()
    {
        var resolver = GetDependencyResolver();
        var factoryCalled = false;

        resolver.RegisterLazySingleton<ViewModelOne>(() =>
        {
            factoryCalled = true;
            return new();
        });

        await Assert.That(factoryCalled).IsFalse();

        var result1 = resolver.GetService(TestType.Erase(typeof(ViewModelOne)));
        await Assert.That(factoryCalled).IsTrue();
        await Assert.That(result1).IsNotNull();

        var result2 = resolver.GetService(TestType.Erase(typeof(ViewModelOne)));
        await Assert.That(result1).IsSameReferenceAs(result2);
    }

    /// <summary>Test RegisterLazySingleton unwrapping in non-generic GetService with contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task GetServiceNonGenericWithContractUnwrapsLazySingleton()
    {
        var resolver = GetDependencyResolver();
        const string contract = "test";
        var factoryCalled = false;

        resolver.RegisterLazySingleton<ViewModelOne>(
            () =>
            {
                factoryCalled = true;
                return new();
            },
            contract);

        await Assert.That(factoryCalled).IsFalse();

        var result1 = resolver.GetService(TestType.Erase(typeof(ViewModelOne)), contract);
        await Assert.That(factoryCalled).IsTrue();
        await Assert.That(result1).IsNotNull();

        var result2 = resolver.GetService(TestType.Erase(typeof(ViewModelOne)), contract);
        await Assert.That(result1).IsSameReferenceAs(result2);
    }

    /// <summary>Test Dispose checks Lazy.IsValueCreated before disposing.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task DisposeWithAccessedLazySingletonDisposesValue()
    {
        var resolver = GetDependencyResolver();
        var disposableService = new DisposableTestService();

        resolver.RegisterLazySingleton(() => disposableService);

        var retrieved = resolver.GetService<DisposableTestService>();
        await Assert.That(retrieved).IsSameReferenceAs(disposableService);
        await Assert.That(disposableService.IsDisposed).IsFalse();

        resolver.Dispose();

        await Assert.That(disposableService.IsDisposed).IsTrue();
    }

    /// <summary>Test that Dispose does NOT create transient services. Transient services should never be instantiated during disposal.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task DisposeWithTransientServicesDoesNotCreateInstances()
    {
        var resolver = GetDependencyResolver();
        var transientCreatedCount = 0;
        var disposableCreatedCount = 0;

        // Register transient non-disposable services
        resolver.Register(() =>
        {
            transientCreatedCount++;
            return new ViewModelOne();
        });

        // Register transient disposable services
        resolver.Register(() =>
        {
            disposableCreatedCount++;
            return new DisposableTestService();
        });

        // Get some instances to verify registration works
        _ = resolver.GetService<ViewModelOne>();
        _ = resolver.GetService<DisposableTestService>();

        await Assert.That(transientCreatedCount).IsEqualTo(1);
        await Assert.That(disposableCreatedCount).IsEqualTo(1);

        // Dispose the resolver - should NOT create any new transient instances
        resolver.Dispose();

        // Counts should remain the same - no new instances created during disposal
        await Assert.That(transientCreatedCount).IsEqualTo(1);
        await Assert.That(disposableCreatedCount).IsEqualTo(1);
    }

    /// <summary>Test GetService with null serviceType uses NullServiceType.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task GetServiceNonGenericWithNullTypeHandlesNullServiceType()
    {
        var resolver = GetDependencyResolver();
        var instance = new ViewModelOne();

        resolver.Register((Func<object?>)(() => instance), (Type?)null);

        var result = resolver.GetService(null);

        await Assert.That(result).IsSameReferenceAs(instance);
    }

    /// <summary>Test GetServices with null serviceType uses NullServiceType.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task GetServicesNonGenericWithNullTypeHandlesNullServiceType()
    {
        var resolver = GetDependencyResolver();
        resolver.Register((Func<object?>)(static () => new ViewModelOne()), (Type?)null);

        var results = resolver.GetServices(null).ToList();

        await Assert.That(results).Count().IsGreaterThanOrEqualTo(1);
    }

    /// <summary>Test HasRegistration with null serviceType uses NullServiceType.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task HasRegistrationNonGenericWithNullTypeHandlesNullServiceType()
    {
        var resolver = GetDependencyResolver();
        resolver.Register((Func<object?>)(static () => new ViewModelOne()), (Type?)null);

        var result = resolver.HasRegistration(null);

        await Assert.That(result).IsTrue();
    }

    /// <summary>Test UnregisterCurrent with null serviceType uses NullServiceType.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task UnregisterCurrentNonGenericWithNullTypeHandlesNullServiceType()
    {
        var resolver = GetDependencyResolver();
        resolver.Register((Func<object?>)(static () => new ViewModelOne()), (Type?)null);
        resolver.Register((Func<object?>)(static () => new ViewModelOne()), (Type?)null);

        resolver.UnregisterCurrent(null);

        await Assert.That(resolver.HasRegistration(null)).IsTrue();
    }

    /// <summary>Test UnregisterAll with null serviceType uses NullServiceType.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task UnregisterAllNonGenericWithNullTypeHandlesNullServiceType()
    {
        var resolver = GetDependencyResolver();
        resolver.Register((Func<object?>)(static () => new ViewModelOne()), (Type?)null);

        resolver.UnregisterAll(null);

        await Assert.That(resolver.HasRegistration(null)).IsFalse();
    }

    /// <summary>
    /// Test that when a resolver is disposed while a lazy singleton is under construction,
    /// the service should be disposed after construction and ObjectDisposedException should be thrown to caller.
    /// This matches Microsoft.Extensions.DependencyInjection behavior.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public virtual async Task DisposeWhileLazySingletonUnderConstructionDisposesServiceAndThrowsException()
    {
        var resolver = GetDependencyResolver();

        // Register a slow service that takes 3 seconds to construct
        resolver.RegisterLazySingleton<SlowDisposableService>(static () => new());

        // Register a fast service for comparison
        resolver.RegisterLazySingleton<FastDisposableService>(static () => new());

        // Start constructing the slow service in a background task
        var slowTask = Task.Run(() => resolver.GetService<SlowDisposableService>());

        // Wait for construction to start
        await Task.Delay(TimeSpan.FromSeconds(1));

        // Start constructing the fast service in a background task
        var fastTask = Task.Run(() => resolver.GetService<FastDisposableService>());

        // Wait a bit to ensure fast service is constructed
        await Task.Delay(TimeSpan.FromSeconds(1));

        // Dispose the resolver while slow service is still being constructed
        resolver.Dispose();

        // The fast service should have been disposed during resolver disposal
        try
        {
            var fastService = await fastTask;

            // If we get the service, it should be disposed
            if (fastService is not null)
            {
                await Assert.That(fastService.IsDisposed).IsTrue();
            }
        }
        catch (ObjectDisposedException)
        {
            // This is also acceptable - throwing ObjectDisposedException
        }

        // The slow service construction should complete, then be disposed,
        // and an ObjectDisposedException should be thrown to the caller
        SlowDisposableService? slowService = null;
        var exceptionThrown = false;

        try
        {
            slowService = await slowTask;

            // If we got a service instance back, it MUST be disposed
            // (Microsoft DI behavior: construct, dispose, then throw)
            if (slowService is not null)
            {
                await Assert.That(slowService.IsDisposed).IsTrue();

                // Getting a disposed service is not ideal, but if we do,
                // subsequent calls should throw ObjectDisposedException
                await Assert.That(() => resolver.GetService<SlowDisposableService>())
                    .Throws<ObjectDisposedException>();
            }
        }
        catch (ObjectDisposedException)
        {
            exceptionThrown = true;
        }

        // Ideally, we should either:
        // 1. Get the service back but it must be disposed, OR
        // 2. Get an ObjectDisposedException
        // The current bug is that we get the service back and it's NOT disposed
        if (slowService is not null)
        {
            await Assert.That(slowService.IsDisposed).IsTrue();
        }
        else
        {
            await Assert.That(exceptionThrown).IsTrue();
        }
    }

    /// <summary>Gets an instance of a dependency resolver to test.</summary>
    /// <returns>Dependency Resolver.</returns>
    protected abstract T GetDependencyResolver();

    /// <summary>Disposable test service for testing disposal.</summary>
    protected sealed class DisposableTestService : IDisposable
    {
        /// <summary>Gets a value indicating whether this instance has been disposed.</summary>
        public bool IsDisposed { get; private set; }

        /// <inheritdoc />
        public void Dispose() => IsDisposed = true;
    }

    /// <summary>Disposable test service that throws exceptions during disposal.</summary>
    protected sealed class ThrowingDisposableService : IDisposable
    {
        /// <inheritdoc />
        [SuppressMessage(
            "Design",
            "SST1485:'Dispose' should not throw",
            Justification = "Test fixture deliberately throws during disposal to verify the resolver handles disposal exceptions.")]
        public void Dispose() => throw new InvalidOperationException("Disposal exception");
    }

    /// <summary>Disposable test service that takes time to construct.</summary>
    protected sealed class SlowDisposableService : IDisposable
    {
        /// <summary>The number of seconds the constructor sleeps to simulate slow construction.</summary>
        private const int ConstructionDelaySeconds = 3;

        /// <summary>Initializes a new instance of the <see cref="SlowDisposableService"/> class.</summary>
        public SlowDisposableService()
        {
            ConstructionStarted = true;
            Thread.Sleep(TimeSpan.FromSeconds(ConstructionDelaySeconds));
            ConstructionCompleted = true;
        }

        /// <summary>Gets a value indicating whether this instance has been disposed.</summary>
        public bool IsDisposed { get; private set; }

        /// <summary>Gets a value indicating whether construction has started.</summary>
        internal bool ConstructionStarted { get; }

        /// <summary>Gets a value indicating whether construction has completed.</summary>
        internal bool ConstructionCompleted { get; }

        /// <inheritdoc />
        public void Dispose() => IsDisposed = true;
    }

    /// <summary>Disposable test service that constructs quickly.</summary>
    protected sealed class FastDisposableService : IDisposable
    {
        /// <summary>Gets a value indicating whether this instance has been disposed.</summary>
        public bool IsDisposed { get; private set; }

        /// <inheritdoc />
        public void Dispose() => IsDisposed = true;
    }
}
