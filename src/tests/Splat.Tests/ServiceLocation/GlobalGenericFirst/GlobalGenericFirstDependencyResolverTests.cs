// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Splat.Common.Test;

namespace Splat.Tests.ServiceLocation;

/// <summary>
/// Tests for the GlobalGenericFirstDependencyResolver.
/// Verifies that the AOT-friendly generic-first resolver properly implements all IDependencyResolver functionality.
/// </summary>
[NotInParallel]
[InheritsTests]
public sealed class GlobalGenericFirstDependencyResolverTests : BaseDependencyResolverTests<GlobalGenericFirstDependencyResolver>
{
    /// <summary>The contract used when probing for a service that was never registered under that contract.</summary>
    private const string MissingContract = "missing";

    /// <summary>The value produced by a <see cref="NullServiceType"/>-wrapped registration once unwrapped.</summary>
    private const string WrappedValue = "wrapped";

    /// <summary>A plain, non-wrapped service value.</summary>
    private const string PlainValue = "plain";

    /// <summary>The number of services expected from a mixed wrapped/plain non-generic registration.</summary>
    private const int MixedServiceCount = 2;

    /// <summary>The number of times the change callback is expected to fire for a single registration.</summary>
    private const int ExpectedCallbackInvocations = 1;

    /// <summary>The contract used by the registered-then-resolved tests.</summary>
    private const string Contract = "contract";

    /// <summary>A non-generic value that is not assignable to the generic service type under test.</summary>
    private const string NonCastableValue = "not a view model";

    /// <summary>The number of services expected from a single registration.</summary>
    private const int SingleService = 1;

    /// <summary>The number of non-generic registrations made before subscribing a callback.</summary>
    private const int NonGenericExistingCount = 2;

    /// <summary>Teardown method to clear static generic containers after each test. Ensures no state leaks between test runs.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [After(Test)]
    public void ClearStaticContainers() => GlobalGenericFirstDependencyResolver.Clear();

    /// <summary>Verifies a contract-scoped generic resolve returns default when the process has no registrations at all.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceGenericWithContractWhenNeverRegisteredReturnsDefault()
    {
        GlobalGenericFirstDependencyResolver.Clear();
        using var resolver = new GlobalGenericFirstDependencyResolver();

        await Assert.That(resolver.GetService<IViewModelOne>(Contract)).IsNull();
    }

    /// <summary>Verifies a non-generic resolve returns null when the process has no registrations at all.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceNonGenericWhenNeverRegisteredReturnsNull()
    {
        GlobalGenericFirstDependencyResolver.Clear();
        using var resolver = new GlobalGenericFirstDependencyResolver();

        await Assert.That(resolver.GetService(TestType.Erase(typeof(IViewModelOne)))).IsNull();
    }

    /// <summary>Verifies a non-generic multi-resolve returns empty when the process has no registrations at all.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesNonGenericWhenNeverRegisteredReturnsEmpty()
    {
        GlobalGenericFirstDependencyResolver.Clear();
        using var resolver = new GlobalGenericFirstDependencyResolver();

        await Assert.That(resolver.GetServices(TestType.Erase(typeof(IViewModelOne)))).IsEmpty();
    }

    /// <summary>Verifies non-generic multi-resolve with a contract returns the registered services.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesNonGenericWithContractReturnsRegisteredServices()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne), Contract);

        var services = resolver.GetServices(TestType.Erase(typeof(ViewModelOne)), Contract).ToList();

        await Assert.That(services.Count).IsEqualTo(SingleService);
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies that a named factory without an explicit service type only appears under that name.</summary>
    /// <returns>A task that completes after checking the non-generic lookup paths.</returns>
    [Test]
    public async Task NamedNullTypeRegistrationIsIsolatedFromTheDefaultContract()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register(static () => WrappedValue, null, Contract);

        await Assert.That(resolver.HasRegistration(null, Contract)).IsTrue();
        await Assert.That(resolver.GetService(null, Contract)).IsEqualTo(WrappedValue);
        await Assert.That(resolver.GetServices(null, Contract).Single()).IsEqualTo(WrappedValue);
        await Assert.That(resolver.HasRegistration((Type?)null)).IsFalse();
    }

    /// <summary>Verifies the service/implementation registration is resolvable through both the generic and non-generic APIs.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterServiceAndImplementationResolvableViaGenericAndNonGeneric()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register<IViewModelOne, ViewModelOne>();

        using (Assert.Multiple())
        {
            await Assert.That(resolver.GetService<IViewModelOne>()).IsNotNull();
            await Assert.That(resolver.GetService(TestType.Erase(typeof(IViewModelOne)))).IsNotNull();
        }

        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies the contract-scoped service/implementation registration is resolvable through the non-generic API.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterServiceAndImplementationWithContractResolvableViaNonGeneric()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register<IViewModelOne, ViewModelOne>(Contract);

        await Assert.That(resolver.GetService(TestType.Erase(typeof(IViewModelOne)), Contract)).IsNotNull();
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies a constant registration is resolvable through the non-generic API.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterConstantResolvableViaNonGeneric()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.RegisterConstant(new ViewModelOne());

        await Assert.That(resolver.GetService(TestType.Erase(typeof(ViewModelOne)))).IsNotNull();
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies a contract-scoped constant registration is resolvable through the non-generic API.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterConstantWithContractResolvableViaNonGeneric()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.RegisterConstant(new ViewModelOne(), Contract);

        await Assert.That(resolver.GetService(TestType.Erase(typeof(ViewModelOne)), Contract)).IsNotNull();
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies a non-generic resolve of a lazy singleton whose factory disposes the resolver disposes the value and throws.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceNonGenericWhenLazyFactoryDisposesResolverDisposesValueAndThrows()
    {
        GlobalGenericFirstDependencyResolver.Clear();
        var resolver = new GlobalGenericFirstDependencyResolver();
        var service = new DisposableTestService();

        resolver.RegisterLazySingleton(() =>
        {
            resolver.Dispose();
            return service;
        });

        await Assert.That(() => resolver.GetService(TestType.Erase(typeof(DisposableTestService))))
            .Throws<ObjectDisposedException>();
        await Assert.That(service.IsDisposed).IsTrue();

        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies a contract-scoped generic resolve of a lazy singleton whose factory disposes the resolver disposes the value and throws.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceGenericWithContractWhenLazyFactoryDisposesResolverDisposesValueAndThrows()
    {
        GlobalGenericFirstDependencyResolver.Clear();
        var resolver = new GlobalGenericFirstDependencyResolver();
        var service = new DisposableTestService();

        resolver.RegisterLazySingleton(
            () =>
            {
                resolver.Dispose();
                return service;
            },
            Contract);

        await Assert.That(() => resolver.GetService<DisposableTestService>(Contract))
            .Throws<ObjectDisposedException>();
        await Assert.That(service.IsDisposed).IsTrue();

        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies a contract-scoped non-generic resolve of a lazy singleton whose factory disposes the resolver disposes the value and throws.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceNonGenericWithContractWhenLazyFactoryDisposesResolverDisposesValueAndThrows()
    {
        GlobalGenericFirstDependencyResolver.Clear();
        var resolver = new GlobalGenericFirstDependencyResolver();
        var service = new DisposableTestService();

        resolver.RegisterLazySingleton(
            () =>
            {
                resolver.Dispose();
                return service;
            },
            Contract);

        await Assert.That(() => resolver.GetService(TestType.Erase(typeof(DisposableTestService)), Contract))
            .Throws<ObjectDisposedException>();
        await Assert.That(service.IsDisposed).IsTrue();

        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies non-generic multi-resolve returns empty when every registered factory yields null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesNonGenericWhenAllFactoriesReturnNullReturnsEmpty()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register(static () => (object?)null, typeof(ViewModelOne));

        await Assert.That(resolver.GetServices(TestType.Erase(typeof(ViewModelOne)))).IsEmpty();
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies a generic resolve falls back to a non-generic registration for the same type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceGenericFallsBackToNonGenericRegistration()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));

        // No generic registration exists, so resolution falls back through the non-generic registry.
        await Assert.That(resolver.GetService<ViewModelOne>()).IsNotNull();
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies a generic multi-resolve returns empty when the only fallback registration yields null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesGenericWhenFallbackYieldsNullReturnsEmpty()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register(static () => (object?)null, typeof(ViewModelOne));

        await Assert.That(resolver.GetServices<ViewModelOne>()).IsEmpty();
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies a generic multi-resolve ignores fallback registrations that are not assignable to the service type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesGenericIgnoresNonCastableFallbackRegistrations()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register(static () => (object?)NonCastableValue, typeof(ViewModelOne));

        await Assert.That(resolver.GetService<ViewModelOne>()).IsNull();
        await Assert.That(resolver.GetServices<ViewModelOne>()).IsEmpty();
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies a generic multi-resolve keeps the castable fallback registrations and skips the others.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesGenericKeepsCastableFallbackRegistrationsOnly()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register(static () => (object?)NonCastableValue, typeof(ViewModelOne));
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));

        await Assert.That(resolver.GetServices<ViewModelOne>().Count()).IsEqualTo(SingleService);
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies a non-generic multi-resolve drops null results and keeps the others.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesNonGenericDropsNullResultsAmongServices()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register(static () => (object?)new NullServiceType(static () => null), TestType.Erase(typeof(object)));
        resolver.Register(static () => (object?)PlainValue, TestType.Erase(typeof(object)));

        await Assert.That(resolver.GetServices(TestType.Erase(typeof(object))).Count()).IsEqualTo(SingleService);
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies a contract callback with no registrations under that contract is not invoked on subscribe.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbackWithUnusedContractDoesNotInvokeImmediately()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register(static () => new ViewModelOne());
        var invocations = 0;

        using (resolver.ServiceRegistrationCallback<ViewModelOne>(nameof(ServiceRegistrationCallbackWithUnusedContractDoesNotInvokeImmediately), _ => invocations++))
        {
            await Assert.That(invocations).IsZero();
        }

        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies a contract callback is invoked once for an existing registration under that contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbackWithRegisteredContractInvokesImmediately()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register(static () => new ViewModelOne(), Contract);
        var invocations = 0;

        using (resolver.ServiceRegistrationCallback<ViewModelOne>(Contract, _ => invocations++))
        {
            await Assert.That(invocations).IsEqualTo(ExpectedCallbackInvocations);
        }

        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies non-generic ServiceRegistrationCallback fires once for each existing registration.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbackNonGenericWithExistingRegistrationsInvokesImmediately()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));

        var callbackCount = 0;
        using var subscription = resolver.ServiceRegistrationCallback(TestType.Erase(typeof(ViewModelOne)), _ => callbackCount++);

        await Assert.That(callbackCount).IsEqualTo(NonGenericExistingCount);
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>
    /// Verifies that a generic resolve for a type with no generic or non-generic registration returns the default
    /// value, even when unrelated registrations exist (so the never-registered fast path is not taken).
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceGenericWhenOnlyUnrelatedTypeRegisteredReturnsDefault()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();

        // A non-generic registration for a different type marks the process as registered, so the generic
        // GetService evaluates its no-non-generic-registration branch for the unregistered type.
        resolver.Register(static () => new ViewModelTwo(), typeof(ViewModelTwo));

        var result = resolver.GetService<IViewModelOne>();

        await Assert.That(result).IsNull();
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>
    /// Verifies that a contract-scoped generic resolve for a type with no matching registration returns the
    /// default value, even when unrelated registrations exist.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceGenericWithContractWhenNoContractRegistrationReturnsDefault()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register(static () => new ViewModelTwo(), typeof(ViewModelTwo));

        var result = resolver.GetService<IViewModelOne>(MissingContract);

        await Assert.That(result).IsNull();
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies that resolving all non-generic services unwraps <see cref="NullServiceType"/> markers in the registry results.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesNonGenericUnwrapsNullServiceTypeMarkers()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register(static () => (object?)new NullServiceType(static () => WrappedValue), TestType.Erase(typeof(object)));
        resolver.Register(static () => (object?)PlainValue, TestType.Erase(typeof(object)));

        var services = resolver.GetServices(TestType.Erase(typeof(object))).ToList();

        using (Assert.Multiple())
        {
            await Assert.That(services.Count).IsEqualTo(MixedServiceCount);
            await Assert.That(services).Contains(WrappedValue);
            await Assert.That(services).Contains(PlainValue);
        }

        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies that an exception thrown by a registration-change callback during registration is suppressed.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterWhenRegistrationCallbackThrowsDoesNotPropagate()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();

        var invocations = 0;

        // Subscribe before any registration exists so the callback is not invoked during subscription.
        using var subscription = resolver.ServiceRegistrationCallback<IViewModelOne>(_ =>
        {
            invocations++;
            throw new InvalidOperationException("callback failure");
        });

        // The throwing callback fires during the registration notification; the exception must be suppressed.
        await Assert.That(() =>
        {
            resolver.Register<IViewModelOne>(static () => new ViewModelOne());
            return Task.CompletedTask;
        }).ThrowsNothing();

        using (Assert.Multiple())
        {
            await Assert.That(invocations).IsEqualTo(ExpectedCallbackInvocations);
            await Assert.That(resolver.HasRegistration<IViewModelOne>()).IsTrue();
        }

        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies that an exception thrown while disposing a created lazy singleton is suppressed on disposal.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeWhenLazySingletonDisposalThrowsDoesNotPropagate()
    {
        var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.RegisterLazySingleton(static () => new ThrowingDisposableService());

        // Force creation so the lazy value exists and is disposed during teardown.
        var service = resolver.GetService<ThrowingDisposableService>();
        await Assert.That(service).IsNotNull();

        await Assert.That(() =>
        {
            resolver.Dispose();
            return Task.CompletedTask;
        }).ThrowsNothing();

        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Test constructor with configure parameter registers services.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorWithConfigureRegistersServices()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver(static r =>
        {
            r.Register<IViewModelOne>(static () => new ViewModelOne());
            r.RegisterConstant(new ViewModelOne());
        });

        var result1 = resolver.GetService<IViewModelOne>();
        var result2 = resolver.GetService<ViewModelOne>();

        await Assert.That(result1).IsNotNull();
        await Assert.That(result2).IsNotNull();

        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Test constructor with null configure parameter does not throw.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorWithNullConfigureDoesNotThrow() =>
        await Assert.That(static () =>
        {
            _ = new GlobalGenericFirstDependencyResolver(null);
            return Task.CompletedTask;
        }).ThrowsNothing();

    /// <summary>Test Clear method removes all registrations.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ClearRemovesAllRegistrations()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register<IViewModelOne>(static () => new ViewModelOne());
        resolver.Register(static () => new ViewModelOne());

        await Assert.That(resolver.HasRegistration<IViewModelOne>()).IsTrue();
        await Assert.That(resolver.HasRegistration<ViewModelOne>()).IsTrue();

        GlobalGenericFirstDependencyResolver.Clear();

        await Assert.That(resolver.HasRegistration<IViewModelOne>()).IsFalse();
        await Assert.That(resolver.HasRegistration<ViewModelOne>()).IsFalse();
    }

    /// <summary>Test Dispose method disposes resolver properly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeDisposesResolver()
    {
        var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register(static () => new ViewModelOne());

        resolver.Dispose();

        await Assert.That(() =>
        {
            resolver.Register(static () => new ViewModelOne());
            return Task.CompletedTask;
        }).Throws<ObjectDisposedException>();
    }

    /// <summary>Test operations after disposal throw ObjectDisposedException.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AfterDisposeOperationsThrowObjectDisposedException()
    {
        var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Dispose();

        await Assert.That(() =>
        {
            resolver.Register(static () => new ViewModelOne());
            return Task.CompletedTask;
        }).Throws<ObjectDisposedException>();

        await Assert.That(() =>
        {
            resolver.Register(static () => new ViewModelOne(), "contract");
            return Task.CompletedTask;
        }).Throws<ObjectDisposedException>();

        await Assert.That(() =>
        {
            resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));
            return Task.CompletedTask;
        }).Throws<ObjectDisposedException>();

        await Assert.That(() =>
        {
            resolver.Register<IViewModelOne, ViewModelOne>();
            return Task.CompletedTask;
        }).Throws<ObjectDisposedException>();
    }

    /// <summary>Test UnregisterCurrent after disposal throws ObjectDisposedException.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AfterDisposeUnregisterCurrentThrowsObjectDisposedException()
    {
        var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Dispose();

        await Assert.That(() =>
        {
            resolver.UnregisterCurrent<ViewModelOne>();
            return Task.CompletedTask;
        }).Throws<ObjectDisposedException>();

        await Assert.That(() =>
        {
            resolver.UnregisterCurrent(TestType.Erase(typeof(ViewModelOne)));
            return Task.CompletedTask;
        }).Throws<ObjectDisposedException>();
    }

    /// <summary>Test UnregisterAll after disposal throws ObjectDisposedException.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AfterDisposeUnregisterAllThrowsObjectDisposedException()
    {
        var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Dispose();

        await Assert.That(() =>
        {
            resolver.UnregisterAll<ViewModelOne>();
            return Task.CompletedTask;
        }).Throws<ObjectDisposedException>();

        await Assert.That(() =>
        {
            resolver.UnregisterAll(TestType.Erase(typeof(ViewModelOne)));
            return Task.CompletedTask;
        }).Throws<ObjectDisposedException>();
    }

    /// <summary>Verifies every read on a disposed resolver throws instead of returning a disposed constant.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AfterDisposeReadsThrowObjectDisposedException()
    {
        var resolver = new GlobalGenericFirstDependencyResolver();
        var constant = new DisposableTestService();
        resolver.RegisterConstant(constant);
        resolver.RegisterConstant(constant, Contract);
        resolver.Dispose();

        await Assert.That(constant.IsDisposed).IsTrue();
        await Assert.That(() => resolver.GetService<DisposableTestService>()).Throws<ObjectDisposedException>();
        await Assert.That(() => resolver.GetService<DisposableTestService>(Contract)).Throws<ObjectDisposedException>();
        await Assert.That(() => resolver.GetService(TestType.Erase(typeof(DisposableTestService)))).Throws<ObjectDisposedException>();
        await Assert.That(() => resolver.GetService(TestType.Erase(typeof(DisposableTestService)), Contract)).Throws<ObjectDisposedException>();
        await Assert.That(() => resolver.GetServices<DisposableTestService>()).Throws<ObjectDisposedException>();
        await Assert.That(() => resolver.GetServices<DisposableTestService>(Contract)).Throws<ObjectDisposedException>();
        await Assert.That(() => resolver.GetServices(TestType.Erase(typeof(DisposableTestService)))).Throws<ObjectDisposedException>();
        await Assert.That(() => resolver.GetServices(TestType.Erase(typeof(DisposableTestService)), Contract)).Throws<ObjectDisposedException>();
        await Assert.That(resolver.HasRegistration<DisposableTestService>()).IsFalse();
        await Assert.That(resolver.HasRegistration<DisposableTestService>(Contract)).IsFalse();
        await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(DisposableTestService)))).IsFalse();
        await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(DisposableTestService)), Contract)).IsFalse();
    }

    /// <summary>Verifies a disposed resolver never invokes a transient factory.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AfterDisposeTransientFactoryIsNotInvoked()
    {
        var invocations = 0;
        var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register<IViewModelOne>(() =>
        {
            invocations++;
            return new ViewModelOne();
        });
        resolver.Dispose();

        await Assert.That(() => resolver.GetService<IViewModelOne>()).Throws<ObjectDisposedException>();
        await Assert.That(invocations).IsEqualTo(0);
    }

    /// <summary>Verifies disposing one resolver stops another instance from returning the constants it disposed.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AfterDisposeOtherInstanceDoesNotReturnDisposedConstant()
    {
        var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.RegisterConstant(new DisposableTestService());
        resolver.RegisterConstant(new DisposableTestService(), Contract);
        resolver.Dispose();

        using var other = new GlobalGenericFirstDependencyResolver();

        await Assert.That(other.GetService<DisposableTestService>()).IsNull();
        await Assert.That(other.GetService<DisposableTestService>(Contract)).IsNull();
        await Assert.That(other.GetServices<DisposableTestService>()).IsEmpty();
        await Assert.That(other.HasRegistration<DisposableTestService>()).IsFalse();
    }

    /// <summary>Verifies a generic multi-resolve returns a generic and a non-generic registration once each, in registration order.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesGenericWithGenericAndNonGenericRegistrationsReturnsEachOnce()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        var generic = new ViewModelOne();
        var nonGeneric = new ViewModelOne();
        resolver.RegisterConstant(generic);
        resolver.Register(() => (object?)nonGeneric, typeof(ViewModelOne));

        await Assert.That(resolver.GetServices<ViewModelOne>()).IsEquivalentTo([generic, nonGeneric], TUnit.Assertions.Enums.CollectionOrdering.Matching);
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies a contract multi-resolve returns a generic and a non-generic registration once each.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesGenericWithContractAndBothRegistrationKindsReturnsEachOnce()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register(static () => new ViewModelOne(), Contract);
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne), Contract);

        await Assert.That(resolver.GetServices<ViewModelOne>(Contract).Count()).IsEqualTo(MixedServiceCount);
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Verifies a generic callback fires once for one existing generic registration.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbackGenericWithOneExistingRegistrationInvokesOnce()
    {
        using var resolver = new GlobalGenericFirstDependencyResolver();
        resolver.Register(static () => new ViewModelOne());
        var invocations = 0;

        using (resolver.ServiceRegistrationCallback<ViewModelOne>(_ => invocations++))
        {
            await Assert.That(invocations).IsEqualTo(ExpectedCallbackInvocations);
        }

        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <inheritdoc />
    protected override GlobalGenericFirstDependencyResolver GetDependencyResolver() => new();
}
