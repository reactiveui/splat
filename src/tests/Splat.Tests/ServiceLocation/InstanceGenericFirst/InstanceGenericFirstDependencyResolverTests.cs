// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Common.Test;

namespace Splat.Tests.ServiceLocation;

/// <summary>
/// Tests for the InstanceGenericFirstDependencyResolver.
/// Verifies that the instance-scoped generic-first resolver with ConditionalWeakTable
/// properly implements all IDependencyResolver functionality with per-resolver isolation.
/// </summary>
[InheritsTests]
public sealed class InstanceGenericFirstDependencyResolverTests : BaseDependencyResolverTests<InstanceGenericFirstDependencyResolver>
{
    /// <summary>The value produced by a <see cref="NullServiceType"/>-wrapped registration once unwrapped.</summary>
    private const string WrappedValue = "wrapped";

    /// <summary>A plain, non-wrapped service value.</summary>
    private const string PlainValue = "plain";

    /// <summary>The number of services expected from a mixed wrapped/plain non-generic registration.</summary>
    private const int MixedServiceCount = 2;

    /// <summary>The number of times the change callback is expected to fire for a single registration.</summary>
    private const int ExpectedCallbackInvocations = 1;

    /// <summary>The contract used by the contract-scoped tests.</summary>
    private const string Contract = "contract";

    /// <summary>A non-generic value that is not assignable to the generic service type under test.</summary>
    private const string NonCastableValue = "not a view model";

    /// <summary>The number of non-generic registrations made before subscribing a callback.</summary>
    private const int NonGenericExistingCount = 2;

    /// <summary>The number of services expected after a null result is dropped.</summary>
    private const int SingleService = 1;

    /// <summary>Verifies a contract-scoped generic resolve returns default for a fresh resolver with no registrations.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceGenericWithContractWhenNoRegistrationsReturnsDefault()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();

        await Assert.That(resolver.GetService<IViewModelOne>(Contract)).IsNull();
    }

    /// <summary>Verifies a non-generic multi-resolve returns empty for a fresh resolver with no registrations.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesNonGenericWhenNoRegistrationsReturnsEmpty()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();

        await Assert.That(resolver.GetServices(TestType.Erase(typeof(IViewModelOne)))).IsEmpty();
    }

    /// <summary>Verifies the service/implementation registration is resolvable through the non-generic API.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterServiceAndImplementationResolvableViaNonGeneric()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.Register<IViewModelOne, ViewModelOne>();

        await Assert.That(resolver.GetService(TestType.Erase(typeof(IViewModelOne)))).IsNotNull();
    }

    /// <summary>Verifies the contract-scoped service/implementation registration is resolvable through the non-generic API.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterServiceAndImplementationWithContractResolvableViaNonGeneric()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.Register<IViewModelOne, ViewModelOne>(Contract);

        await Assert.That(resolver.GetService(TestType.Erase(typeof(IViewModelOne)), Contract)).IsNotNull();
    }

    /// <summary>Verifies a contract-scoped constant registration is resolvable through the non-generic API.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterConstantWithContractResolvableViaNonGeneric()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.RegisterConstant(new ViewModelOne(), Contract);

        await Assert.That(resolver.GetService(TestType.Erase(typeof(ViewModelOne)), Contract)).IsNotNull();
    }

    /// <summary>Verifies a non-generic resolve of a lazy singleton whose factory disposes the resolver disposes the value and throws.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceNonGenericWhenLazyFactoryDisposesResolverDisposesValueAndThrows()
    {
        var resolver = new InstanceGenericFirstDependencyResolver();
        var service = new DisposableTestService();

        resolver.RegisterLazySingleton(() =>
        {
            resolver.Dispose();
            return service;
        });

        await Assert.That(() => resolver.GetService(TestType.Erase(typeof(DisposableTestService))))
            .Throws<ObjectDisposedException>();
        await Assert.That(service.IsDisposed).IsTrue();
    }

    /// <summary>Verifies a contract-scoped generic resolve of a lazy singleton whose factory disposes the resolver disposes the value and throws.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceGenericWithContractWhenLazyFactoryDisposesResolverDisposesValueAndThrows()
    {
        var resolver = new InstanceGenericFirstDependencyResolver();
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
    }

    /// <summary>Verifies a contract-scoped non-generic resolve of a lazy singleton whose factory disposes the resolver disposes the value and throws.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceNonGenericWithContractWhenLazyFactoryDisposesResolverDisposesValueAndThrows()
    {
        var resolver = new InstanceGenericFirstDependencyResolver();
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
    }

    /// <summary>Verifies non-generic ServiceRegistrationCallback fires once for each existing registration.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbackNonGenericWithExistingRegistrationsInvokesImmediately()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));

        var callbackCount = 0;
        using var subscription = resolver.ServiceRegistrationCallback(TestType.Erase(typeof(ViewModelOne)), _ => callbackCount++);

        await Assert.That(callbackCount).IsEqualTo(NonGenericExistingCount);
    }

    /// <summary>Verifies a non-generic multi-resolve unwraps a null-yielding marker to an empty result.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesNonGenericWhenMarkerUnwrapsToNullReturnsEmpty()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.Register(static () => (object?)new NullServiceType(static () => null), TestType.Erase(typeof(object)));

        await Assert.That(resolver.GetServices(TestType.Erase(typeof(object)))).IsEmpty();
    }

    /// <summary>Verifies a generic multi-resolve returns empty when the only fallback registration yields null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesGenericWhenFallbackYieldsNullReturnsEmpty()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.Register(static () => (object?)null, typeof(ViewModelOne));

        await Assert.That(resolver.GetServices<ViewModelOne>()).IsEmpty();
    }

    /// <summary>Verifies a generic multi-resolve ignores fallback registrations that are not assignable to the service type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesGenericIgnoresNonCastableFallbackRegistrations()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.Register(static () => (object?)NonCastableValue, typeof(ViewModelOne));

        await Assert.That(resolver.GetService<ViewModelOne>()).IsNull();
        await Assert.That(resolver.GetServices<ViewModelOne>()).IsEmpty();
    }

    /// <summary>Verifies a generic multi-resolve keeps the castable fallback registrations and skips the others.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesGenericKeepsCastableFallbackRegistrationsOnly()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.Register(static () => (object?)NonCastableValue, typeof(ViewModelOne));
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne));

        await Assert.That(resolver.GetServices<ViewModelOne>().Count()).IsEqualTo(SingleService);
    }

    /// <summary>Verifies a non-generic multi-resolve drops null results and keeps the others.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesNonGenericDropsNullResultsAmongServices()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.Register(static () => (object?)new NullServiceType(static () => null), TestType.Erase(typeof(object)));
        resolver.Register(static () => (object?)PlainValue, TestType.Erase(typeof(object)));

        await Assert.That(resolver.GetServices(TestType.Erase(typeof(object))).Count()).IsEqualTo(SingleService);
    }

    /// <summary>Verifies that disposing a callback subscription after the resolver has been disposed does not throw.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CallbackSubscriptionDisposedAfterResolverDisposedDoesNotThrow()
    {
        var resolver = new InstanceGenericFirstDependencyResolver();
        var subscription = resolver.ServiceRegistrationCallback<ViewModelOne>(static _ => { });

        resolver.Dispose();

        await Assert.That(() =>
        {
            subscription.Dispose();
            return Task.CompletedTask;
        }).ThrowsNothing();
    }

    /// <summary>Verifies that resolving all non-generic services unwraps <see cref="NullServiceType"/> markers in the registry results.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesNonGenericUnwrapsNullServiceTypeMarkers()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.Register(static () => (object?)new NullServiceType(static () => WrappedValue), TestType.Erase(typeof(object)));
        resolver.Register(static () => (object?)PlainValue, TestType.Erase(typeof(object)));

        var services = resolver.GetServices(TestType.Erase(typeof(object))).ToList();

        using (Assert.Multiple())
        {
            await Assert.That(services.Count).IsEqualTo(MixedServiceCount);
            await Assert.That(services).Contains(WrappedValue);
            await Assert.That(services).Contains(PlainValue);
        }
    }

    /// <summary>Verifies that an exception thrown by a registration-change callback during registration is suppressed.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterWhenRegistrationCallbackThrowsDoesNotPropagate()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();

        var invocations = 0;

        // Subscribe before any matching registration so the callback is not invoked during subscription.
        using var subscription = resolver.ServiceRegistrationCallback<ViewModelOne>(_ =>
        {
            invocations++;
            throw new InvalidOperationException("callback failure");
        });

        // The throwing callback fires during the registration notification; the exception must be suppressed.
        await Assert.That(() =>
        {
            resolver.RegisterConstant(new ViewModelOne());
            return Task.CompletedTask;
        }).ThrowsNothing();

        using (Assert.Multiple())
        {
            await Assert.That(invocations).IsEqualTo(ExpectedCallbackInvocations);
            await Assert.That(resolver.HasRegistration<ViewModelOne>()).IsTrue();
        }
    }

    /// <summary>Verifies that an exception thrown while disposing a created lazy singleton is suppressed on disposal.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeWhenLazySingletonDisposalThrowsDoesNotPropagate()
    {
        var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.RegisterLazySingleton(static () => new ThrowingDisposableService());

        // Force creation so the lazy value exists and is disposed during teardown.
        var service = resolver.GetService<ThrowingDisposableService>();
        await Assert.That(service).IsNotNull();

        await Assert.That(() =>
        {
            resolver.Dispose();
            return Task.CompletedTask;
        }).ThrowsNothing();
    }

    /// <summary>
    /// Tests that a generic registration callback fires only for registrations of its own service type,
    /// not for unrelated ones (issue #1589 callback-scoping regression).
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbackGenericOnlyFiresForMatchingServiceType()
    {
        var resolver = new InstanceGenericFirstDependencyResolver();
        var totalInvocations = 0;
        var matchingInvocations = 0;

        using var subscription = resolver.ServiceRegistrationCallback<ViewModelOne>(_ =>
        {
            totalInvocations++;
            matchingInvocations += resolver.HasRegistration<ViewModelOne>() ? 1 : 0;
        });

        // An unrelated registration must not trigger the ViewModelOne callback.
        resolver.RegisterConstant(new ViewModelTwo());
        await Assert.That(totalInvocations).IsEqualTo(0);

        // The matching registration must trigger it exactly once, while the service is resolvable.
        resolver.RegisterConstant(new ViewModelOne());
        using (Assert.Multiple())
        {
            await Assert.That(totalInvocations).IsEqualTo(1);
            await Assert.That(matchingInvocations).IsEqualTo(1);
        }
    }

    /// <summary>Tests that registration callbacks do not fire on unregistration, matching ModernDependencyResolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbackGenericDoesNotFireOnUnregister()
    {
        var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.RegisterConstant(new ViewModelOne());

        var invocations = 0;
        using var subscription = resolver.ServiceRegistrationCallback<ViewModelOne>(_ => invocations++);

        // The single existing registration is replayed once on subscribe; nothing else should fire.
        var baseline = invocations;

        resolver.UnregisterCurrent<ViewModelOne>();
        resolver.UnregisterAll<ViewModelOne>();

        await Assert.That(invocations).IsEqualTo(baseline);
    }

    /// <summary>
    /// Tests that a nested generic lookup for a not-yet-registered type during another resolution does not
    /// permanently flag that type as unresolvable (issue #1589 nested-resolution regression).
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceGenericWhenMissingDuringNestedResolutionResolvesAfterLaterRegistration()
    {
        var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.RegisterLazySingleton(() => new NestedResolutionProbe<ViewModelOne>(resolver));

        var probe = resolver.GetService<NestedResolutionProbe<ViewModelOne>>();

        await Assert.That(probe).IsNotNull();
        await Assert.That(RequiredValue.Of(probe).Service).IsNull();

        var service = new ViewModelOne();
        resolver.RegisterConstant(service);

        using (Assert.Multiple())
        {
            await Assert.That(resolver.HasRegistration<ViewModelOne>()).IsTrue();
            await Assert.That(resolver.GetService<ViewModelOne>()).IsSameReferenceAs(service);
        }
    }

    /// <summary>Test constructor with configure parameter registers services.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorWithConfigureRegistersServices()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver(static r =>
        {
            r.Register<IViewModelOne>(static () => new ViewModelOne());
            r.RegisterConstant(new ViewModelOne());
        });

        var result1 = resolver.GetService<IViewModelOne>();
        var result2 = resolver.GetService<ViewModelOne>();

        await Assert.That(result1).IsNotNull();
        await Assert.That(result2).IsNotNull();
    }

    /// <summary>Test constructor with null configure parameter does not throw.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorWithNullConfigureDoesNotThrow() =>
        await Assert.That(static () =>
        {
            _ = new InstanceGenericFirstDependencyResolver(null);
            return Task.CompletedTask;
        }).ThrowsNothing();

    /// <summary>Test Dispose method disposes resolver properly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeDisposesResolver()
    {
        var resolver = new InstanceGenericFirstDependencyResolver();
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
        var resolver = new InstanceGenericFirstDependencyResolver();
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

    /// <summary>Verifies a generic multi-resolve returns a generic and a non-generic registration once each, in registration order.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesGenericWithGenericAndNonGenericRegistrationsReturnsEachOnce()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        var generic = new ViewModelOne();
        var nonGeneric = new ViewModelOne();
        resolver.RegisterConstant(generic);
        resolver.Register(() => (object?)nonGeneric, typeof(ViewModelOne));

        await Assert.That(resolver.GetServices<ViewModelOne>()).IsEquivalentTo([generic, nonGeneric], TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }

    /// <summary>Verifies a contract multi-resolve returns a generic and a non-generic registration once each.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesGenericWithContractAndBothRegistrationKindsReturnsEachOnce()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.Register(static () => new ViewModelOne(), Contract);
        resolver.Register(static () => new ViewModelOne(), typeof(ViewModelOne), Contract);

        await Assert.That(resolver.GetServices<ViewModelOne>(Contract).Count()).IsEqualTo(MixedServiceCount);
    }

    /// <summary>Verifies a generic callback fires once for one existing generic registration.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbackGenericWithOneExistingRegistrationInvokesOnce()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.Register(static () => new ViewModelOne());
        var invocations = 0;

        using (resolver.ServiceRegistrationCallback<ViewModelOne>(_ => invocations++))
        {
            await Assert.That(invocations).IsEqualTo(ExpectedCallbackInvocations);
        }
    }

    /// <summary>Verifies a contract callback fires once for one existing generic registration under that contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbackGenericWithContractAndOneExistingRegistrationInvokesOnce()
    {
        using var resolver = new InstanceGenericFirstDependencyResolver();
        resolver.Register(static () => new ViewModelOne(), Contract);
        var invocations = 0;

        using (resolver.ServiceRegistrationCallback<ViewModelOne>(Contract, _ => invocations++))
        {
            await Assert.That(invocations).IsEqualTo(ExpectedCallbackInvocations);
        }
    }

    /// <inheritdoc />
    protected override InstanceGenericFirstDependencyResolver GetDependencyResolver() => new();
}
