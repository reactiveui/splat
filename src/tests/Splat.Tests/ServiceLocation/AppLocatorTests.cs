// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Common.Test;

namespace Splat.Tests.ServiceLocation;

/// <summary>Tests for the <see cref="AppLocator"/> class.</summary>
[NotInParallel]
public sealed class AppLocatorTests
{
    /// <summary>The locator scope created for the duration of each test.</summary>
    private AppLocatorScope? _scope;

    /// <summary>Marker service interface used by the tests.</summary>
    private interface ITestService
    {
        /// <summary>Gets the name.</summary>
        string Name { get; }
    }

    /// <summary>Creates a fresh locator scope before each test.</summary>
    [Before(Test)]
    public void SetUp() => _scope = new();

    /// <summary>Disposes the locator scope after each test.</summary>
    [After(Test)]
    public void TearDown()
    {
        _scope?.Dispose();
        _scope = null;
    }

    /// <summary>Verifies that Current returns a non-null read-only resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CurrentShouldReturnReadonlyResolver()
    {
        var resolver = AppLocator.Current;

        await Assert.That(resolver).IsNotNull();
        await Assert.That(resolver).IsTypeOf<InstanceGenericFirstDependencyResolver>();
    }

    /// <summary>Verifies that CurrentMutable returns a non-null mutable resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CurrentMutableShouldReturnMutableResolver()
    {
        var resolver = AppLocator.CurrentMutable;

        await Assert.That(resolver).IsNotNull();
        await Assert.That(resolver).IsTypeOf<InstanceGenericFirstDependencyResolver>();
    }

    /// <summary>Verifies that GetLocator returns the current resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetLocatorShouldReturnResolver()
    {
        var resolver = AppLocator.GetLocator();

        await Assert.That(resolver).IsNotNull();
        await Assert.That(resolver).IsTypeOf<InstanceGenericFirstDependencyResolver>();
    }

    /// <summary>Verifies that SetLocator throws when given a null resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SetLocatorWithNullResolverShouldThrow() =>
        await Assert.That(static () => AppLocator.SetLocator(NullArgument.Of<IDependencyResolver>(null))).ThrowsExactly<ArgumentNullException>();

    /// <summary>Verifies that SetLocator updates the active resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SetLocatorShouldUpdateResolver()
    {
        var newResolver = new FuncDependencyResolver(
            static (_, _) => NullArgument.Of<IEnumerable<object>>(null),
            static (_, _, _) => { },
            static (_, _) => { },
            static (_, _) => { });

        AppLocator.SetLocator(newResolver);

        await Assert.That(AppLocator.GetLocator()).IsEqualTo(newResolver);
    }

    /// <summary>Verifies that Register registers a service factory.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterShouldRegisterService()
    {
        var service = new TestService();
        AppLocator.Register(() => (ITestService)service);

        var resolved = AppLocator.GetService<ITestService>();

        await Assert.That(resolved).IsEqualTo(service);
    }

    /// <summary>Verifies that Register with a contract registers a service factory.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterWithContractShouldRegisterService()
    {
        var service = new TestService();
        AppLocator.Register(() => (ITestService)service, "test");

        var resolved = AppLocator.GetService<ITestService>("test");

        await Assert.That(resolved).IsEqualTo(service);
    }

    /// <summary>Verifies that RegisterConstant registers a constant instance.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterConstantShouldRegisterInstance()
    {
        var service = new TestService();
        AppLocator.RegisterConstant<ITestService>(service);

        var resolved = AppLocator.GetService<ITestService>();

        await Assert.That(resolved).IsEqualTo(service);
    }

    /// <summary>Verifies that RegisterConstant with a contract registers a constant instance.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterConstantWithContractShouldRegisterInstance()
    {
        var service = new TestService();
        AppLocator.RegisterConstant<ITestService>(service, "test");

        var resolved = AppLocator.GetService<ITestService>("test");

        await Assert.That(resolved).IsEqualTo(service);
    }

    /// <summary>Verifies that RegisterLazySingleton defers creation until first resolution.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterLazySingletonShouldRegisterLazily()
    {
        var callCount = 0;
        AppLocator.RegisterLazySingleton(() =>
        {
            callCount++;
            return (ITestService)new TestService();
        });

        await Assert.That(callCount).IsEqualTo(0);

        var service1 = AppLocator.GetService<ITestService>();
        await Assert.That(callCount).IsEqualTo(1);

        var service2 = AppLocator.GetService<ITestService>();
        await Assert.That(callCount).IsEqualTo(1); // Still 1, singleton
        await Assert.That(service2).IsEqualTo(service1);
    }

    /// <summary>Verifies that RegisterLazySingleton with a contract defers creation until first resolution.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterLazySingletonWithContractShouldRegisterLazily()
    {
        var callCount = 0;
        AppLocator.RegisterLazySingleton(
            () =>
            {
                callCount++;
                return (ITestService)new TestService();
            },
            "test");

        await Assert.That(callCount).IsEqualTo(0);

        _ = AppLocator.GetService<ITestService>("test");
        await Assert.That(callCount).IsEqualTo(1);
    }

    /// <summary>Verifies that GetService returns the registered service.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceShouldReturnRegisteredService()
    {
        var service = new TestService();

        // Register via a factory (rather than RegisterConstant) to exercise GetService against a factory registration.
        AppLocator.CurrentMutable.Register(() => service, typeof(ITestService));

        var resolved = AppLocator.GetService<ITestService>();

        await Assert.That(resolved).IsEqualTo(service);
    }

    /// <summary>Verifies that GetService with a contract returns the registered service.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceWithContractShouldReturnRegisteredService()
    {
        var service = new TestService();

        // Register via a factory (rather than RegisterConstant) to exercise GetService against a factory registration.
        AppLocator.CurrentMutable.Register(() => service, typeof(ITestService), "test");

        var resolved = AppLocator.GetService<ITestService>("test");

        await Assert.That(resolved).IsEqualTo(service);
    }

    /// <summary>Verifies that GetService returns null when nothing is registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceWithNoRegistrationShouldReturnNull()
    {
        var resolved = AppLocator.GetService<ITestService>();

        await Assert.That(resolved).IsNull();
    }

    /// <summary>Verifies that GetServices returns all registered services.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesShouldReturnAllRegisteredServices()
    {
        var service1 = new TestService();
        var service2 = new TestService();
        AppLocator.RegisterConstant<ITestService>(service1);
        AppLocator.RegisterConstant<ITestService>(service2);

        var services = AppLocator.GetServices<ITestService>();
        var serviceList = services.ToList();

        const int expectedServiceCount = 2;
        await Assert.That(serviceList.Count).IsEqualTo(expectedServiceCount);
        await Assert.That(serviceList).Contains(service1);
        await Assert.That(serviceList).Contains(service2);
    }

    /// <summary>Verifies that GetServices with a contract returns the registered services.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesWithContractShouldReturnRegisteredServices()
    {
        var service = new TestService();
        AppLocator.RegisterConstant<ITestService>(service, "test");

        var services = AppLocator.GetServices<ITestService>("test");
        var serviceList = services.ToList();

        await Assert.That(serviceList.Count).IsEqualTo(1);
        await Assert.That(serviceList[0]).IsEqualTo(service);
    }

    /// <summary>Verifies that HasRegistration returns true when a service is registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task HasRegistrationWithRegisteredServiceShouldReturnTrue()
    {
        AppLocator.RegisterConstant<ITestService>(new TestService());

        var hasRegistration = AppLocator.HasRegistration<ITestService>();

        await Assert.That(hasRegistration).IsTrue();
    }

    /// <summary>Verifies that HasRegistration returns false when nothing is registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task HasRegistrationWithNoRegistrationShouldReturnFalse()
    {
        var hasRegistration = AppLocator.HasRegistration<ITestService>();

        await Assert.That(hasRegistration).IsFalse();
    }

    /// <summary>Verifies that HasRegistration with a contract returns true when registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task HasRegistrationWithContractShouldReturnTrue()
    {
        AppLocator.RegisterConstant<ITestService>(new TestService(), "test");

        var hasRegistration = AppLocator.HasRegistration<ITestService>("test");

        await Assert.That(hasRegistration).IsTrue();
    }

    /// <summary>Verifies that UnregisterCurrent removes the most recent registration.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UnregisterCurrentShouldRemoveLastRegistration()
    {
        var service1 = new TestService();
        var service2 = new TestService();
        AppLocator.RegisterConstant<ITestService>(service1);
        AppLocator.RegisterConstant<ITestService>(service2);

        AppLocator.UnregisterCurrent<ITestService>();

        var resolved = AppLocator.GetService<ITestService>();
        await Assert.That(resolved).IsEqualTo(service1);
    }

    /// <summary>Verifies that UnregisterCurrent with a contract removes the most recent registration.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UnregisterCurrentWithContractShouldRemoveLastRegistration()
    {
        AppLocator.RegisterConstant<ITestService>(new TestService(), "test");
        AppLocator.RegisterConstant<ITestService>(new TestService(), "test");

        AppLocator.UnregisterCurrent<ITestService>("test");

        var hasRegistration = AppLocator.HasRegistration<ITestService>("test");
        await Assert.That(hasRegistration).IsTrue();
    }

    /// <summary>Verifies that UnregisterAll removes every registration.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UnregisterAllShouldRemoveAllRegistrations()
    {
        AppLocator.RegisterConstant<ITestService>(new TestService());
        AppLocator.RegisterConstant<ITestService>(new TestService());

        AppLocator.UnregisterAll<ITestService>();

        var hasRegistration = AppLocator.HasRegistration<ITestService>();
        await Assert.That(hasRegistration).IsFalse();
    }

    /// <summary>Verifies that UnregisterAll with a contract removes every registration.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UnregisterAllWithContractShouldRemoveAllRegistrations()
    {
        AppLocator.RegisterConstant<ITestService>(new TestService(), "test");
        AppLocator.RegisterConstant<ITestService>(new TestService(), "test");

        AppLocator.UnregisterAll<ITestService>("test");

        var hasRegistration = AppLocator.HasRegistration<ITestService>("test");
        await Assert.That(hasRegistration).IsFalse();
    }

    /// <summary>Verifies that RegisterResolverCallbackChanged throws when the callback is null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterResolverCallbackChangedWithNullCallbackShouldThrow() =>
        await Assert.That(static () =>
            AppLocator.RegisterResolverCallbackChanged(NullArgument.Of<Action>(null))).ThrowsExactly<ArgumentNullException>();

    /// <summary>Verifies that RegisterResolverCallbackChanged invokes the callback immediately.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterResolverCallbackChangedShouldInvokeImmediately()
    {
        var callbackInvoked = false;

        _ = AppLocator.RegisterResolverCallbackChanged(() => callbackInvoked = true);

        await Assert.That(callbackInvoked).IsTrue();
    }

    /// <summary>Verifies that SuppressResolverCallbackChangedNotifications suppresses callbacks within the scope.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SuppressResolverCallbackChangedNotificationsShouldSuppressCallbacks()
    {
        await Assert.That(AppLocator.AreResolverCallbackChangedNotificationsEnabled()).IsTrue();

        using (AppLocator.SuppressResolverCallbackChangedNotifications())
        {
            await Assert.That(AppLocator.AreResolverCallbackChangedNotificationsEnabled()).IsFalse();
        }

        await Assert.That(AppLocator.AreResolverCallbackChangedNotificationsEnabled()).IsTrue();
    }

    /// <summary>Verifies that resolver callback notifications are enabled by default.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AreResolverCallbackChangedNotificationsEnabledByDefaultShouldBeTrue()
    {
        var enabled = AppLocator.AreResolverCallbackChangedNotificationsEnabled();

        await Assert.That(enabled).IsTrue();
    }

    /// <summary>Concrete test service implementation.</summary>
    private sealed class TestService : ITestService
    {
        /// <summary>Gets the name.</summary>
        public string Name => nameof(TestService);
    }
}
