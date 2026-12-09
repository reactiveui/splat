// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using SimpleInjector;

using Splat.Common.Test;
using Splat.SimpleInjector;

namespace Splat.Simplnjector;

/// <summary>Tests for the SimpleInjector dependency resolver.</summary>
[NotInParallel]
public class DependencyResolverTests
{
    /// <summary>Simples the injector dependency resolver should resolve a view model.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverShouldResolveViewModel()
    {
        await using var container = new Container();
        container.Register<ViewModelOne>();
        container.UseSimpleInjectorDependencyResolver(new());

        var viewModel = AppLocator.Current.GetService<ViewModelOne>();

        await Assert.That(viewModel).IsNotNull();
        await Assert.That(viewModel).IsTypeOf<ViewModelOne>();
    }

    /// <summary>Simples the injector dependency resolver should resolve a view model.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverShouldResolveViewModelDirectly()
    {
        using var container = new SimpleInjectorInitializer();
        container.Register(static () => new ViewModelOne());

        var viewModel = container.GetService<ViewModelOne>();

        await Assert.That(viewModel).IsNotNull();
        await Assert.That(viewModel).IsTypeOf<ViewModelOne>();
    }

    /// <summary>Simples the injector dependency resolver should resolve a view.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverShouldResolveView()
    {
        await using var container = new Container();
        container.Register<IViewFor<ViewModelOne>, ViewOne>();
        container.UseSimpleInjectorDependencyResolver(new());

        var view = AppLocator.Current.GetService<IViewFor<ViewModelOne>>();

        await Assert.That(view).IsNotNull();
        await Assert.That(view).IsTypeOf<ViewOne>();
    }

    /// <summary>Simples the injector dependency resolver should resolve the screen.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverShouldResolveScreen()
    {
        await using var container = new Container();
        container.RegisterSingleton<IScreen, MockScreen>();
        container.UseSimpleInjectorDependencyResolver(new());

        var screen = AppLocator.Current.GetService<IScreen>();

        await Assert.That(screen).IsNotNull();
        await Assert.That(screen).IsTypeOf<MockScreen>();
    }

    /// <summary>Should not throw during initialization of ReactiveUI.</summary>
    [Test]
    public void SimpleInjectorDependencyResolverSplatInitializationShouldNotThrow()
    {
        using Container container = new();
        SimpleInjectorInitializer initializer = new();

        Locator.SetLocator(initializer);
        AppLocator.CurrentMutable.InitializeSplat();
        container.UseSimpleInjectorDependencyResolver(initializer);
    }

    /// <summary>Should resolve dependency registered during Splat initialization.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverShouldResolveSplatRegisteredDependency()
    {
        await using Container container = new();
        SimpleInjectorInitializer initializer = new();

        AppLocator.SetLocator(initializer);
        AppLocator.CurrentMutable.InitializeSplat();
        container.UseSimpleInjectorDependencyResolver(initializer);

        var dependency = AppLocator.Current.GetService<ILogger>();
        await Assert.That(dependency).IsNotNull();
    }

    /// <summary>Should resolve dependency registered during Splat initialization.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverCollectionShouldNeverReturnNull()
    {
        await using var container = new Container();
        container.UseSimpleInjectorDependencyResolver(new());

        var views = AppLocator.Current.GetServices<ViewOne>();
        await Assert.That(views).IsNotNull();
    }

    /// <summary>A registration made through the resolver once the locator is wired up must win over Splat's default.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverRegisterAfterWiringLocatorReplacesSplatDefaultLogManager()
    {
        await using var container = new Container();
        container.UseSimpleInjectorDependencyResolver(new());
        var logManager = new FuncLogManager(static _ => new WrappingFullLogger(new DebugLogger()));

        AppLocator.CurrentMutable.Register<ILogManager>(() => logManager);

        await Assert.That(AppLocator.Current.GetService<ILogManager>()).IsSameReferenceAs(logManager);
    }

    /// <summary>The initializer's non-generic Register overload should store every factory and expose them from GetServices.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerNonGenericRegisterReturnsAllServicesFromGetServices()
    {
        const int expectedServiceCount = 2;
        using var initializer = new SimpleInjectorInitializer();
        var first = new ViewModelOne();
        var second = new ViewModelOne();
        initializer.Register((Func<object?>)(() => first), typeof(IViewModelOne));
        initializer.Register((Func<object?>)(() => second), typeof(IViewModelOne));

        var services = initializer.GetServices(TestType.Erase(typeof(IViewModelOne))).ToList();

        using (Assert.Multiple())
        {
            await Assert.That(services).Count().IsEqualTo(expectedServiceCount);
            await Assert.That(services[0]).IsSameReferenceAs(first);
            await Assert.That(services[1]).IsSameReferenceAs(second);
        }
    }

    /// <summary>The initializer's generic GetServices should return the registered instances when a registration exists.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerGetServicesGenericWithRegistrationReturnsInstances()
    {
        using var initializer = new SimpleInjectorInitializer();
        var instance = new ViewModelOne();
        initializer.Register((Func<object?>)(() => instance), typeof(ViewModelOne));

        var services = initializer.GetServices<ViewModelOne>().ToList();

        using (Assert.Multiple())
        {
            await Assert.That(services).Count().IsEqualTo(1);
            await Assert.That(services[0]).IsSameReferenceAs(instance);
        }
    }

    /// <summary>The initializer's generic GetServices should return an empty sequence when nothing is registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerGetServicesGenericWithoutRegistrationReturnsEmpty()
    {
        using var initializer = new SimpleInjectorInitializer();

        var services = initializer.GetServices<ViewModelOne>().ToList();

        await Assert.That(services).Count().IsEqualTo(0);
    }

    /// <summary>The initializer's service/implementation Register overload should resolve to the implementation type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerRegisterServiceImplementationResolvesImplementation()
    {
        using var initializer = new SimpleInjectorInitializer();
        initializer.Register<IViewModelOne, ViewModelOne>();

        var service = initializer.GetService<IViewModelOne>();

        await Assert.That(service).IsNotNull();
        await Assert.That(service).IsTypeOf<ViewModelOne>();
    }

    /// <summary>The initializer's RegisterLazySingleton should resolve the same instance on every resolution.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerRegisterLazySingletonResolvesSameInstance()
    {
        using var initializer = new SimpleInjectorInitializer();
        initializer.RegisterLazySingleton(static () => new ViewModelOne());

        var first = initializer.GetService<ViewModelOne>();
        var second = initializer.GetService<ViewModelOne>();

        await Assert.That(first).IsNotNull();
        await Assert.That(second).IsSameReferenceAs(first);
    }

    /// <summary>The resolver's RegisterLazySingleton should resolve the same singleton instance on repeated resolutions.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverRegisterLazySingletonResolvesSameSingleton()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());
        resolver.RegisterLazySingleton(static () => new ViewModelOne());

        var first = resolver.GetService<ViewModelOne>();
        var second = resolver.GetService<ViewModelOne>();

        await Assert.That(first).IsNotNull();
        await Assert.That(second).IsSameReferenceAs(first);
    }

    /// <summary>The initializer's non-generic GetService should return the last registered factory's result.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerGetServiceByTypeReturnsLastRegisteredFactoryResult()
    {
        using var initializer = new SimpleInjectorInitializer();
        var first = new ViewModelOne();
        var second = new ViewModelOne();
        initializer.Register((Func<object?>)(() => first), typeof(IViewModelOne));
        initializer.Register((Func<object?>)(() => second), typeof(IViewModelOne));

        var service = initializer.GetService(TestType.Erase(typeof(IViewModelOne)));

        await Assert.That(service).IsSameReferenceAs(second);
    }

    /// <summary>The initializer's non-generic GetService should return null rather than throw when nothing is registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerGetServiceByTypeWithoutRegistrationReturnsNull()
    {
        using var initializer = new SimpleInjectorInitializer();

        var service = initializer.GetService(TestType.Erase(typeof(IViewModelOne)));

        await Assert.That(service).IsNull();
    }

    /// <summary>The initializer's non-generic GetServices should return an empty sequence rather than throw when nothing is registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerGetServicesByTypeWithoutRegistrationReturnsEmpty()
    {
        using var initializer = new SimpleInjectorInitializer();

        var services = initializer.GetServices(TestType.Erase(typeof(IViewModelOne))).ToList();

        await Assert.That(services).Count().IsEqualTo(0);
    }

    /// <summary>Registering under a null service type should round-trip through the NullServiceType wrapper via the non-generic GetService.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerGetServiceByNullTypeResolvesNullServiceTypeWrapper()
    {
        using var initializer = new SimpleInjectorInitializer();
        var instance = new ViewModelOne();
        initializer.Register((Func<object?>)(() => instance), (Type?)null);

        var service = initializer.GetService((Type?)null);

        await Assert.That(service).IsTypeOf<NullServiceType>();
    }

    /// <summary>The initializer's generic GetService should return the default value when nothing is registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerGetServiceGenericWithoutRegistrationReturnsDefault()
    {
        using var initializer = new SimpleInjectorInitializer();

        var service = initializer.GetService<IViewModelOne>();

        await Assert.That(service).IsNull();
    }

    /// <summary>Registering under a null service type should be resolvable through the non-generic GetServices.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerGetServicesByNullTypeResolvesNullServiceTypeWrapper()
    {
        using var initializer = new SimpleInjectorInitializer();
        var instance = new ViewModelOne();
        initializer.Register((Func<object?>)(() => instance), (Type?)null);

        var services = initializer.GetServices((Type?)null).ToList();

        using (Assert.Multiple())
        {
            await Assert.That(services).Count().IsEqualTo(1);
            await Assert.That(services[0]).IsTypeOf<NullServiceType>();
        }
    }

    /// <summary>The initializer's non-generic HasRegistration should reflect whether a factory has been registered for a type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerHasRegistrationByTypeReflectsRegistrationState()
    {
        using var initializer = new SimpleInjectorInitializer();

        var before = initializer.HasRegistration(TestType.Erase(typeof(IViewModelOne)));
        initializer.Register((Func<object?>)(static () => new ViewModelOne()), typeof(IViewModelOne));
        var after = initializer.HasRegistration(TestType.Erase(typeof(IViewModelOne)));

        using (Assert.Multiple())
        {
            await Assert.That(before).IsFalse();
            await Assert.That(after).IsTrue();
        }
    }

    /// <summary>The initializer's non-generic HasRegistration should return false for a null service type when nothing is registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerHasRegistrationByNullTypeReturnsFalseWhenUnregistered()
    {
        using var initializer = new SimpleInjectorInitializer();

        var result = initializer.HasRegistration((Type?)null);

        await Assert.That(result).IsFalse();
    }

    /// <summary>The initializer does not support unregistering the current registration by type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerUnregisterCurrentByTypeThrows()
    {
        using var initializer = new SimpleInjectorInitializer();

        await Assert.That(() => initializer.UnregisterCurrent(TestType.Erase(typeof(IViewModelOne)))).Throws<NotSupportedException>();
    }

    /// <summary>The initializer does not support unregistering the current registration by type with a contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerUnregisterCurrentByTypeWithContractThrows()
    {
        const string contract = "contract";
        using var initializer = new SimpleInjectorInitializer();

        await Assert.That(() => initializer.UnregisterCurrent(TestType.Erase(typeof(IViewModelOne)), contract)).Throws<NotSupportedException>();
    }

    /// <summary>The initializer does not support unregistering the current registration generically.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerUnregisterCurrentGenericThrows()
    {
        using var initializer = new SimpleInjectorInitializer();

        await Assert.That(() => initializer.UnregisterCurrent<IViewModelOne>()).Throws<NotSupportedException>();
    }

    /// <summary>The initializer does not support unregistering the current registration generically with a contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerUnregisterCurrentGenericWithContractThrows()
    {
        const string contract = "contract";
        using var initializer = new SimpleInjectorInitializer();

        await Assert.That(() => initializer.UnregisterCurrent<IViewModelOne>(contract)).Throws<NotSupportedException>();
    }

    /// <summary>The initializer's non-generic UnregisterAll should remove every factory for the type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerUnregisterAllByTypeRemovesRegistrations()
    {
        using var initializer = new SimpleInjectorInitializer();
        initializer.Register((Func<object?>)(static () => new ViewModelOne()), typeof(IViewModelOne));

        initializer.UnregisterAll(TestType.Erase(typeof(IViewModelOne)));

        await Assert.That(initializer.HasRegistration(TestType.Erase(typeof(IViewModelOne)))).IsFalse();
    }

    /// <summary>The initializer's non-generic UnregisterAll should remove factories registered under a null service type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerUnregisterAllByNullTypeRemovesRegistrations()
    {
        using var initializer = new SimpleInjectorInitializer();
        initializer.Register((Func<object?>)(static () => new ViewModelOne()), (Type?)null);

        initializer.UnregisterAll((Type?)null);

        await Assert.That(initializer.HasRegistration((Type?)null)).IsFalse();
    }

    /// <summary>The initializer's generic UnregisterAll should remove every factory for the type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerUnregisterAllGenericRemovesRegistrations()
    {
        using var initializer = new SimpleInjectorInitializer();
        initializer.Register<IViewModelOne, ViewModelOne>();

        initializer.UnregisterAll<IViewModelOne>();

        await Assert.That(initializer.HasRegistration<IViewModelOne>()).IsFalse();
    }

    /// <summary>The initializer does not support service registration callbacks by type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerServiceRegistrationCallbackByTypeThrows()
    {
        using var initializer = new SimpleInjectorInitializer();

        await Assert.That(() => initializer.ServiceRegistrationCallback(TestType.Erase(typeof(IViewModelOne)), static _ => { })).Throws<NotSupportedException>();
    }

    /// <summary>The initializer does not support service registration callbacks by type with a contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerServiceRegistrationCallbackByTypeWithContractThrows()
    {
        const string contract = "contract";
        using var initializer = new SimpleInjectorInitializer();

        await Assert.That(() => initializer.ServiceRegistrationCallback(TestType.Erase(typeof(IViewModelOne)), contract, static _ => { })).Throws<NotSupportedException>();
    }

    /// <summary>The initializer does not support service registration callbacks generically.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerServiceRegistrationCallbackGenericThrows()
    {
        using var initializer = new SimpleInjectorInitializer();

        await Assert.That(() => initializer.ServiceRegistrationCallback<IViewModelOne>(static _ => { })).Throws<NotSupportedException>();
    }

    /// <summary>The initializer does not support service registration callbacks generically with a contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerServiceRegistrationCallbackGenericWithContractThrows()
    {
        const string contract = "contract";
        using var initializer = new SimpleInjectorInitializer();

        await Assert.That(() => initializer.ServiceRegistrationCallback<IViewModelOne>(contract, static _ => { })).Throws<NotSupportedException>();
    }

    /// <summary>The resolver's non-generic Register should put the factory into the container so the service resolves.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverRegisterByTypeMakesServiceResolvable()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());
        var instance = new ViewModelOne();

        resolver.Register((Func<object?>)(() => instance), typeof(IViewModelOne));

        using (Assert.Multiple())
        {
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(IViewModelOne)))).IsTrue();
            await Assert.That(resolver.GetService(TestType.Erase(typeof(IViewModelOne)))).IsSameReferenceAs(instance);
        }
    }

    /// <summary>The resolver's generic Register should put the factory into the container so the service resolves.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverRegisterGenericMakesServiceResolvable()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());
        var instance = new ViewModelOne();

        resolver.Register<IViewModelOne>(() => instance);

        await Assert.That(resolver.GetService<IViewModelOne>()).IsSameReferenceAs(instance);
    }

    /// <summary>The resolver's non-generic Register should resolve the most recently registered factory.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverRegisterByTypeResolvesLastRegisteredFactory()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());
        var first = new ViewModelOne();
        var second = new ViewModelOne();

        resolver.Register((Func<object?>)(() => first), typeof(IViewModelOne));
        resolver.Register((Func<object?>)(() => second), typeof(IViewModelOne));

        await Assert.That(resolver.GetService(TestType.Erase(typeof(IViewModelOne)))).IsSameReferenceAs(second);
    }

    /// <summary>The resolver's non-generic Register should wrap a null service type in the NullServiceType marker.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverRegisterByNullTypeResolvesNullServiceTypeWrapper()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());
        var instance = new ViewModelOne();

        resolver.Register((Func<object?>)(() => instance), (Type?)null);

        await Assert.That(resolver.GetService((Type?)null)).IsTypeOf<NullServiceType>();
    }

    /// <summary>The resolver's non-generic Register should reject a null factory instead of accepting it silently.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverRegisterByTypeNullFactoryThrows()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        await Assert.That(() => resolver.Register(NullArgument.Of<Func<object?>>(null), typeof(IViewModelOne))).Throws<ArgumentNullException>();
    }

    /// <summary>SimpleInjector locks its container on the first resolution, so a later registration must fail loudly rather than be dropped.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverRegisterByTypeAfterFirstResolutionThrows()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());
        _ = resolver.GetService(TestType.Erase(typeof(IViewModelOne)));

        await Assert.That(() => resolver.Register((Func<object?>)(static () => new ViewModelOne()), typeof(IViewModelOne)))
            .Throws<InvalidOperationException>();
    }

    /// <summary>The resolver should report the registrations the initializer staged into the container.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverHasRegistrationByTypeSeesInitializerRegistrations()
    {
        using var initializer = new SimpleInjectorInitializer();
        initializer.Register((Func<object?>)(static () => new ViewModelOne()), typeof(IViewModelOne));
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), initializer);

        await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(IViewModelOne)))).IsTrue();
    }

    /// <summary>The resolver's non-generic GetService should fall back to the registered collection when no single registration exists.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverGetServiceByTypeFallsBackToCollection()
    {
        using var initializer = new SimpleInjectorInitializer();
        initializer.Register((Func<object?>)(static () => new ViewModelOne()), typeof(IViewModelOne));
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), initializer);

        var service = resolver.GetService(TestType.Erase(typeof(IViewModelOne)));

        await Assert.That(service).IsNotNull();
        await Assert.That(service).IsTypeOf<ViewModelOne>();
    }

    /// <summary>The resolver's non-generic GetService should return null when the service type cannot be resolved.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverGetServiceByTypeUnresolvableReturnsNull()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        var service = resolver.GetService(TestType.Erase(typeof(IViewModelOne)));

        await Assert.That(service).IsNull();
    }

    /// <summary>The resolver's non-generic GetService should treat a null service type as the null service type and return null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverGetServiceByNullTypeReturnsNull()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        var service = resolver.GetService((Type?)null);

        await Assert.That(service).IsNull();
    }

    /// <summary>The resolver's non-generic GetServices should return the single registration when no collection registration exists.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverGetServicesByTypeReturnsSingleRegistration()
    {
        const int expectedCount = 1;
        var container = new Container();
        container.RegisterSingleton<IScreen, MockScreen>();
        using var resolver = new SimpleInjectorDependencyResolver(container, new SimpleInjectorInitializer());

        var services = resolver.GetServices(TestType.Erase(typeof(IScreen))).ToList();

        using (Assert.Multiple())
        {
            await Assert.That(services).Count().IsEqualTo(expectedCount);
            await Assert.That(services[0]).IsTypeOf<MockScreen>();
        }
    }

    /// <summary>The resolver's non-generic GetServices should return an empty sequence for a null service type when nothing is registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverGetServicesByNullTypeReturnsEmpty()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        var services = resolver.GetServices((Type?)null).ToList();

        await Assert.That(services).Count().IsEqualTo(0);
    }

    /// <summary>The resolver's non-generic HasRegistration should reflect whether the container has a registration for a type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverHasRegistrationByTypeReflectsContainerState()
    {
        var container = new Container();
        container.RegisterSingleton<IScreen, MockScreen>();
        using var resolver = new SimpleInjectorDependencyResolver(container, new SimpleInjectorInitializer());

        using (Assert.Multiple())
        {
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(IScreen)))).IsTrue();
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(IViewModelOne)))).IsFalse();
        }
    }

    /// <summary>The resolver's non-generic HasRegistration should return false for a null service type when nothing is registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverHasRegistrationByNullTypeReturnsFalse()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        await Assert.That(resolver.HasRegistration((Type?)null)).IsFalse();
    }

    /// <summary>The resolver's service/implementation Register overload should register directly into the container and resolve the implementation.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverRegisterServiceImplementationResolvesImplementation()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        resolver.Register<IViewModelOne, ViewModelOne>();

        await Assert.That(resolver.GetService<IViewModelOne>()).IsTypeOf<ViewModelOne>();
    }

    /// <summary>The resolver does not support unregistering the current registration by type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverUnregisterCurrentByTypeThrows()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        await Assert.That(() => resolver.UnregisterCurrent(TestType.Erase(typeof(IViewModelOne)))).Throws<NotSupportedException>();
    }

    /// <summary>The resolver does not support unregistering the current registration by type with a contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverUnregisterCurrentByTypeWithContractThrows()
    {
        const string contract = "contract";
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        await Assert.That(() => resolver.UnregisterCurrent(TestType.Erase(typeof(IViewModelOne)), contract)).Throws<NotSupportedException>();
    }

    /// <summary>The resolver does not support unregistering the current registration generically.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverUnregisterCurrentGenericThrows()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        await Assert.That(() => resolver.UnregisterCurrent<IViewModelOne>()).Throws<NotSupportedException>();
    }

    /// <summary>The resolver does not support unregistering the current registration generically with a contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverUnregisterCurrentGenericWithContractThrows()
    {
        const string contract = "contract";
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        await Assert.That(() => resolver.UnregisterCurrent<IViewModelOne>(contract)).Throws<NotSupportedException>();
    }

    /// <summary>The resolver does not support unregistering all registrations by type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverUnregisterAllByTypeThrows()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        await Assert.That(() => resolver.UnregisterAll(TestType.Erase(typeof(IViewModelOne)))).Throws<NotSupportedException>();
    }

    /// <summary>The resolver does not support unregistering all registrations by type with a contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverUnregisterAllByTypeWithContractThrows()
    {
        const string contract = "contract";
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        await Assert.That(() => resolver.UnregisterAll(TestType.Erase(typeof(IViewModelOne)), contract)).Throws<NotSupportedException>();
    }

    /// <summary>The resolver does not support unregistering all registrations generically.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverUnregisterAllGenericThrows()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        await Assert.That(() => resolver.UnregisterAll<IViewModelOne>()).Throws<NotSupportedException>();
    }

    /// <summary>The resolver does not support unregistering all registrations generically with a contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverUnregisterAllGenericWithContractThrows()
    {
        const string contract = "contract";
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        await Assert.That(() => resolver.UnregisterAll<IViewModelOne>(contract)).Throws<NotSupportedException>();
    }

    /// <summary>The resolver does not support service registration callbacks by type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverServiceRegistrationCallbackByTypeThrows()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        await Assert.That(() => resolver.ServiceRegistrationCallback(TestType.Erase(typeof(IViewModelOne)), static _ => { })).Throws<NotSupportedException>();
    }

    /// <summary>The resolver does not support service registration callbacks by type with a contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverServiceRegistrationCallbackByTypeWithContractThrows()
    {
        const string contract = "contract";
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        await Assert.That(() => resolver.ServiceRegistrationCallback(TestType.Erase(typeof(IViewModelOne)), contract, static _ => { })).Throws<NotSupportedException>();
    }

    /// <summary>The resolver does not support service registration callbacks generically.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverServiceRegistrationCallbackGenericThrows()
    {
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        await Assert.That(() => resolver.ServiceRegistrationCallback<IViewModelOne>(static _ => { })).Throws<NotSupportedException>();
    }

    /// <summary>The resolver does not support service registration callbacks generically with a contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverServiceRegistrationCallbackGenericWithContractThrows()
    {
        const string contract = "contract";
        using var resolver = new SimpleInjectorDependencyResolver(new Container(), new SimpleInjectorInitializer());

        await Assert.That(() => resolver.ServiceRegistrationCallback<IViewModelOne>(contract, static _ => { })).Throws<NotSupportedException>();
    }

    /// <summary>Disposing the resolver without disposing managed resources should leave the underlying container usable.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverDisposeWithoutManagedResourcesLeavesContainerUsable()
    {
        var container = new Container();
        container.Register<ViewModelOne>();
        using var resolver = new DisposeProbeResolver(container, new SimpleInjectorInitializer());

        resolver.InvokeDispose(false);

        await Assert.That(container.GetInstance<ViewModelOne>()).IsNotNull();
    }

    /// <summary>The resolver's generic GetServices should return the container's registrations typed.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorDependencyResolverGetServicesGenericReturnsTypedRegistrations()
    {
        const int expectedCount = 1;
        var container = new Container();
        container.RegisterSingleton<IScreen, MockScreen>();
        using var resolver = new SimpleInjectorDependencyResolver(container, new SimpleInjectorInitializer());

        var services = resolver.GetServices<IScreen>().ToList();

        using (Assert.Multiple())
        {
            await Assert.That(services).Count().IsEqualTo(expectedCount);
            await Assert.That(services[0]).IsTypeOf<MockScreen>();
        }
    }

    /// <summary>The initializer should report no service when the registered factory list for a type is empty.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerGetServiceByTypeWithEmptyFactoryListReturnsNull()
    {
        var initializer = new SimpleInjectorInitializer();
        initializer.RegisteredFactories[typeof(IScreen)] = [];

        await Assert.That(initializer.GetService(TestType.Erase(typeof(IScreen)))).IsNull();
    }

    /// <summary>The initializer's generic GetService should report no service when the registered factory list is empty.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SimpleInjectorInitializerGetServiceGenericWithEmptyFactoryListReturnsDefault()
    {
        var initializer = new SimpleInjectorInitializer();
        initializer.RegisteredFactories[typeof(IScreen)] = [];

        await Assert.That(initializer.GetService<IScreen>()).IsNull();
    }

    /// <summary>Test-only resolver that exposes the protected dispose to exercise the non-managed dispose branch.</summary>
    /// <param name="container">The container the resolver adapts.</param>
    /// <param name="initializer">The initializer supplying the factory registrations.</param>
    private sealed class DisposeProbeResolver(Container container, SimpleInjectorInitializer initializer) : SimpleInjectorDependencyResolver(container, initializer)
    {
        /// <summary>Invokes the protected dispose with the supplied flag.</summary>
        /// <param name="disposing">Whether managed resources should be released.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void InvokeDispose(bool disposing) => Dispose(disposing);
    }
}
