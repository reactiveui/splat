// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Common.Test;
using Splat.Tests.Mocks;

namespace Splat.Tests;

/// <summary>Tests for the <see cref="Locator"/> serial registration behaviour.</summary>
[NotInParallel]
public class LocatorSerialRegisterTests
{
    /// <summary>The number of registered dummy services in the multi-registration tests.</summary>
    private const int RegisteredDummyCount = 3;

    /// <summary>The number of dummy services remaining after one is unregistered.</summary>
    private const int RemainingDummyCount = 2;

    /// <summary>The internal locator scope used to isolate each test.</summary>
    private InternalLocatorScope? _locatorScope;

    /// <summary>Setup method to initialize InternalLocatorScope before each test.</summary>
    [Before(HookType.Test)]
    public void SetUpLocatorScope() => _locatorScope = new();

    /// <summary>Teardown method to dispose InternalLocatorScope after each test.</summary>
    [After(HookType.Test)]
    public void TearDownLocatorScope()
    {
        _locatorScope?.Dispose();
        _locatorScope = null;
    }

    /// <summary>Tests if the registrations are not empty on no external registrations.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InitializeSplatRegistrationsNotEmptyNoRegistrations()
    {
        // this is using the internal constructor and the Type-based GetService overload
        using var testLocator = new InternalLocator();
        testLocator.CurrentMutable.InitializeSplat();
        var logManager = testLocator.Current.GetService(TestType.Erase(typeof(ILogManager)));
        var logger = testLocator.Current.GetService(TestType.Erase(typeof(ILogger)));

        using (Assert.Multiple())
        {
            await Assert.That(logManager).IsNotNull();
            await Assert.That(logger).IsNotNull();
        }

        using (Assert.Multiple())
        {
            await Assert.That(logger).IsTypeOf<DebugLogger>();
            await Assert.That(logManager).IsTypeOf<DefaultLogManager>();
        }
    }

    /// <summary>Tests that if we use a contract it returns null entries for that type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InitializeSplatContractRegistrationsNullNoRegistration()
    {
        using var testLocator = new InternalLocator();
        var logManager = testLocator.Current.GetService<ILogManager>("test");
        var logger = testLocator.Current.GetService<ILogger>("test");

        using (Assert.Multiple())
        {
            await Assert.That(logManager).IsNull();
            await Assert.That(logger).IsNull();
        }
    }

    /// <summary>Tests using the extension methods that the retrieving of the default InitializeSplat() still work.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InitializeSplatExtensionMethodsNotNull()
    {
        using var testLocator = new InternalLocator();
        testLocator.CurrentMutable.InitializeSplat();
        var logManager = testLocator.Current.GetService<ILogManager>();
        var logger = testLocator.Current.GetService<ILogger>();

        using (Assert.Multiple())
        {
            await Assert.That(logManager).IsNotNull();
            await Assert.That(logger).IsNotNull();
        }

        using (Assert.Multiple())
        {
            await Assert.That(logger).IsTypeOf<DebugLogger>();
            await Assert.That(logManager).IsTypeOf<DefaultLogManager>();
        }
    }

    /// <summary>Tests to make sure that the locator's fire the resolver changed notifications.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WithoutSuppressNotificationsHappen()
    {
        var testLocator = new InternalLocator();
        var originalLocator = testLocator.Internal;

        var numberNotifications = 0;
        void NotificationAction() => Interlocked.Increment(ref numberNotifications);

        _ = testLocator.RegisterResolverCallbackChanged(NotificationAction);

        testLocator.SetLocator(new ModernDependencyResolver());
        testLocator.SetLocator(new ModernDependencyResolver());

        // 1 for the callback being immediately called when registered, plus 2 for the two SetLocator changes.
        const int immediateCallbackCount = 1;
        const int setLocatorChangeCount = 2;
        await Assert.That(numberNotifications).IsEqualTo(immediateCallbackCount + setLocatorChangeCount);

        testLocator.SetLocator(originalLocator);
    }

    /// <summary>Tests to make sure that the locator's don't fire the resolver changed notifications if they are suppressed.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WithSuppressionNotificationsDontHappen()
    {
        var testLocator = new InternalLocator();
        var originalLocator = testLocator.Internal;

        using (testLocator.SuppressResolverCallbackChangedNotifications())
        {
            var numberNotifications = 0;
            void NotificationAction() => Interlocked.Increment(ref numberNotifications);

            _ = testLocator.RegisterResolverCallbackChanged(NotificationAction);

            testLocator.SetLocator(new ModernDependencyResolver());
            testLocator.SetLocator(new ModernDependencyResolver());

            await Assert.That(numberNotifications).IsEqualTo(0);

            testLocator.SetLocator(originalLocator);
        }
    }

    /// <summary>Tests to make sure that the locator's don't fire the resolver changed notifications if we use WithResolver().</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WithResolverNotificationsDontHappen()
    {
        var numberNotifications = 0;
        void NotificationAction() => Interlocked.Increment(ref numberNotifications);

        var testLocator = new InternalLocator();
        _ = testLocator.RegisterResolverCallbackChanged(NotificationAction);

        var outerResolver = testLocator.Internal.WithResolver();
        var innerResolver = testLocator.Internal.WithResolver();
        innerResolver.Dispose();
        outerResolver.Dispose();

        // 1 due to the fact the callback is called when we register.
        await Assert.That(numberNotifications).IsEqualTo(1);
    }

    /// <summary>Tests to make sure that the locator's don't fire the resolver changed notifications if we use WithResolver().</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WithResolverNotificationsNotSuppressedHappen()
    {
        var numberNotifications = 0;
        void NotificationAction() => Interlocked.Increment(ref numberNotifications);

        _ = Locator.RegisterResolverCallbackChanged(NotificationAction);

        var outerResolver = Locator.GetLocator().WithResolver(false);
        var innerResolver = Locator.GetLocator().WithResolver(false);
        innerResolver.Dispose();
        outerResolver.Dispose();

        // 1 for the callback being called immediately when we register, then each WithResolver(false)
        // scope fires twice (once for the change to the resolver and once for the change back).
        const int immediateCallbackCount = 1;
        const int notificationsPerScope = 2;
        const int scopeCount = 2;
        await Assert.That(numberNotifications).IsEqualTo(immediateCallbackCount + (notificationsPerScope * scopeCount));
    }

    /// <summary>Tests to make sure that the unregister all functions correctly. This is a test when there are values registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ModernDependencyResolverUnregisterAllWithValuesWorks()
    {
        using var currentMutable = new ModernDependencyResolver();

        var dummy1 = new DummyObjectClass1();
        var dummy2 = new DummyObjectClass2();
        var dummy3 = new DummyObjectClass3();

        var testContracts = new[] { string.Empty, "test" };

        foreach (var testContract in testContracts)
        {
            currentMutable.RegisterConstantAnd<IDummyInterface>(dummy1, testContract)
                .RegisterConstantAnd<IDummyInterface>(dummy2, testContract)
                .RegisterConstant<IDummyInterface>(dummy3, testContract);
        }

        foreach (var testContract in testContracts)
        {
            var items = currentMutable.GetServices<IDummyInterface>(testContract).ToList();

            using (Assert.Multiple())
            {
                await Assert.That(items).Count().IsEqualTo(RegisteredDummyCount);
                await Assert.That(items).Contains(dummy1);
                await Assert.That(items).Contains(dummy2);
                await Assert.That(items).Contains(dummy3);
            }

            currentMutable.UnregisterAll<IDummyInterface>(testContract);

            items = [.. currentMutable.GetServices<IDummyInterface>(testContract)];

            await Assert.That(items).IsEmpty();
        }
    }

    /// <summary>Tests to make sure that the unregister all functions correctly. This is a test when there are values not registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ModernDependencyResolverUnregisterAllNoValuesWorks()
    {
        using var currentMutable = new ModernDependencyResolver();

        var items = currentMutable.GetServices<IDummyInterface>();

        await Assert.That(items).IsEmpty();

        currentMutable.UnregisterAll<IDummyInterface>();

        items = currentMutable.GetServices<IDummyInterface>();

        await Assert.That(items).IsEmpty();
    }

    /// <summary>Tests tomake sure that the unregister current functions correctly. This is a test when there are values registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ModernDependencyResolverConstantUnregisterCurrentWithValuesWorks()
    {
        var dummy1 = new DummyObjectClass1();
        var dummy2 = new DummyObjectClass2();
        var dummy3 = new DummyObjectClass3();

        using var currentMutable = new ModernDependencyResolver();

        var testContracts = new[] { string.Empty, "test" };

        foreach (var testContract in testContracts)
        {
            currentMutable.RegisterConstantAnd<IDummyInterface>(dummy1, testContract)
                .RegisterConstantAnd<IDummyInterface>(dummy2, testContract)
                .RegisterConstant<IDummyInterface>(dummy3, testContract);
        }

        foreach (var testContract in testContracts)
        {
            var items = currentMutable.GetServices<IDummyInterface>(testContract).ToList();

            using (Assert.Multiple())
            {
                await Assert.That(items).Count().IsEqualTo(RegisteredDummyCount);
                await Assert.That(items).Contains(dummy1);
                await Assert.That(items).Contains(dummy2);
                await Assert.That(items).Contains(dummy3);
            }

            currentMutable.UnregisterCurrent<IDummyInterface>(testContract);

            items = [.. currentMutable.GetServices<IDummyInterface>(testContract)];

            using (Assert.Multiple())
            {
                await Assert.That(items).Count().IsEqualTo(RemainingDummyCount);
                await Assert.That(items).Contains(dummy1);
                await Assert.That(items).Contains(dummy2);
            }
        }
    }

    /// <summary>Tests tomake sure that the unregister current functions correctly. This is a test when there are values registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ModernDependencyResolverUnregisterCurrentWithValuesWorks()
    {
        using var currentMutable = new ModernDependencyResolver();

        var testContracts = new[] { string.Empty, "test" };

        foreach (var testContract in testContracts)
        {
            currentMutable.RegisterAnd<IDummyInterface, DummyObjectClass1>(testContract)
                .RegisterAnd<IDummyInterface, DummyObjectClass2>(testContract)
                .Register<IDummyInterface, DummyObjectClass3>(testContract);
        }

        foreach (var testContract in testContracts)
        {
            var items = currentMutable.GetServices<IDummyInterface>(testContract).ToList();

            await Assert.That(items).Count().IsEqualTo(RegisteredDummyCount);

            currentMutable.UnregisterCurrent<IDummyInterface>(testContract);

            items = [.. currentMutable.GetServices<IDummyInterface>(testContract)];

            await Assert.That(items).Count().IsEqualTo(RemainingDummyCount);
        }
    }

    /// <summary>Tests to make sure that the unregister all functions correctly. This is a test when there are values not registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ModernDependencyResolverUnregisterCurrentNoValuesWorks()
    {
        using var currentMutable = new ModernDependencyResolver();
        var items = currentMutable.GetServices<IDummyInterface>();

        await Assert.That(items).IsEmpty();

        currentMutable.UnregisterCurrent<IDummyInterface>();

        items = currentMutable.GetServices<IDummyInterface>();

        await Assert.That(items).IsEmpty();
    }

    /// <summary>Tests to make sure that the unregister all functions correctly. This is a test when there are values not registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FuncDependencyResolverUnregisterAll()
    {
        var unregisterAllCalled = false;
        Type? type = null;
        string? contract = null;

        using var currentMutable = new FuncDependencyResolver(
            static (_, _) => [],
            unregisterAll: (passedType, passedContract) =>
            {
                unregisterAllCalled = true;
                contract = passedContract;
                type = passedType;
            });

        currentMutable.UnregisterAll<IDummyInterface>();
        using (Assert.Multiple())
        {
            // 'type' is a System.Type; compare to typeof(...)
            await Assert.That(type).IsEqualTo(typeof(IDummyInterface));
            await Assert.That(contract).IsNull();
            await Assert.That(unregisterAllCalled).IsTrue();
        }

        unregisterAllCalled = false;
        currentMutable.UnregisterAll<IEnableLogger>("test");
        using (Assert.Multiple())
        {
            await Assert.That(type).IsEqualTo(typeof(IEnableLogger));
            await Assert.That(contract).IsEqualTo("test");
            await Assert.That(unregisterAllCalled).IsTrue();
        }
    }

    /// <summary>Tests tomake sure that the unregister current functions correctly. This is a test when there are values registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FuncDependencyResolverUnregisterCurrent()
    {
        var unregisterAllCalled = false;
        Type? type = null;
        string? contract = null;

        using var currentMutable = new FuncDependencyResolver(
            static (_, _) => [],
            unregisterCurrent: (passedType, passedContract) =>
            {
                unregisterAllCalled = true;
                contract = passedContract;
                type = passedType;
            });

        currentMutable.UnregisterCurrent<IDummyInterface>();
        using (Assert.Multiple())
        {
            // 'type' is a System.Type; compare to typeof(...)
            await Assert.That(type).IsEqualTo(typeof(IDummyInterface));
            await Assert.That(contract).IsNull();
            await Assert.That(unregisterAllCalled).IsTrue();
        }

        unregisterAllCalled = false;
        currentMutable.UnregisterCurrent<IEnableLogger>("test");
        using (Assert.Multiple())
        {
            await Assert.That(type).IsEqualTo(typeof(IEnableLogger));
            await Assert.That(contract).IsEqualTo("test");
            await Assert.That(unregisterAllCalled).IsTrue();
        }
    }
}
