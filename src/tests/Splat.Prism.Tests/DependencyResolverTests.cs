// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Common.Test;

namespace Splat.Prism.Tests;

/// <summary>Tests for the Prism dependency resolver.</summary>
[NotInParallel]
public class DependencyResolverTests
{
    /// <summary>Tracks CreateScope not being implemented in case it's changed in future.</summary>
    [Test]
    public void CreateScopeThrowsNotSupportedException()
    {
        using var container = new SplatContainerExtension();

        _ = Assert.Throws<NotSupportedException>(() => container.CreateScope());
    }

    /// <summary>Tracks RegisterScoped not being implemented in case it's changed in future.</summary>
    [Test]
    public void RegisterScopedThrowsNotSupportedException()
    {
        using var container = new SplatContainerExtension();

        _ = Assert.Throws<NotSupportedException>(() => container.RegisterScoped(
            typeof(IViewFor<ViewModelOne>),
            static () => new ViewOne()));
    }

    /// <summary>Tracks RegisterManySingleton not being implemented in case it's changed in future.</summary>
    [Test]
    public void RegisterManySingletonThrowsNotSupportedException()
    {
        using var container = new SplatContainerExtension();

        _ = Assert.Throws<NotSupportedException>(() => container.RegisterManySingleton(
            typeof(IViewFor<ViewModelOne>),
            typeof(ViewOne)));
    }

    /// <summary>Test to ensure register many succeeds.</summary>
    [Test]
    public void RegisterManySucceeds()
    {
        using var container = new SplatContainerExtension();

        _ = container.RegisterMany(
            typeof(IViewFor<ViewModelOne>),
            typeof(ViewOne));
    }

    /// <summary>Test to ensure a simple resolve succeeds.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ResolveSucceeds()
    {
        using var container = new SplatContainerExtension();
        _ = container.Register(typeof(IViewFor<ViewModelOne>), typeof(ViewOne));

        var instance = container.Resolve(typeof(IViewFor<ViewModelOne>));

        await Assert.That(instance).IsNotNull();
    }

    /// <summary>Test to ensure a resolve with name succeeds.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ResolveWithNameSucceeds()
    {
        using var container = new SplatContainerExtension();
        _ = container.Register(typeof(IViewFor<ViewModelOne>), typeof(ViewOne), "name");

        var instance = container.Resolve(typeof(IViewFor<ViewModelOne>), "name");

        await Assert.That(instance).IsNotNull();
    }

    /// <summary>Test to ensure a simple is registered check succeeds.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task IsRegisteredReturnsTrue()
    {
        using var container = new SplatContainerExtension();
        _ = container.Register(typeof(IViewFor<ViewModelOne>), typeof(ViewOne));

        var isRegistered = container.IsRegistered(typeof(IViewFor<ViewModelOne>));

        await Assert.That(isRegistered).IsTrue();
    }

    /// <summary>Test to ensure a simple is registered check succeeds.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task IsRegisteredWithNameReturnsTrue()
    {
        using var container = new SplatContainerExtension();
        _ = container.Register(typeof(IViewFor<ViewModelOne>), typeof(ViewOne), "name");

        var isRegistered = container.IsRegistered(typeof(IViewFor<ViewModelOne>), "name");

        await Assert.That(isRegistered).IsTrue();
    }

    /// <summary>Should resolve the views.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task PrismDependencyResolverShouldResolveViews()
    {
        using var container = new SplatContainerExtension();
        _ = container.Register(typeof(IViewFor<ViewModelOne>), typeof(ViewOne));
        _ = container.Register(typeof(IViewFor<ViewModelTwo>), typeof(ViewTwo));

        var viewOne = AppLocator.Current.GetService<IViewFor<ViewModelOne>>();
        var viewTwo = AppLocator.Current.GetService<IViewFor<ViewModelTwo>>();

        await Assert.That(viewOne).IsNotNull();
        using (Assert.Multiple())
        {
            await Assert.That(viewOne).IsTypeOf<ViewOne>();
            await Assert.That(viewTwo).IsNotNull();
        }

        await Assert.That(viewTwo).IsTypeOf<ViewTwo>();
    }

    /// <summary>Should resolve the views.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task PrismDependencyResolverShouldResolveNamedView()
    {
        using var container = new SplatContainerExtension();
        _ = container.Register(typeof(IViewFor<ViewModelTwo>), typeof(ViewTwo), "Other");

        var viewTwo = AppLocator.Current.GetService<IViewFor<ViewModelTwo>>("Other");

        await Assert.That(viewTwo).IsNotNull();
        await Assert.That(viewTwo).IsTypeOf<ViewTwo>();
    }

    /// <summary>Should resolve the view models.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task PrismDependencyResolverShouldResolveViewModels()
    {
        using var container = new SplatContainerExtension();

        _ = container.Register(typeof(ViewModelOne), typeof(ViewModelOne));
        _ = container.Register(typeof(ViewModelTwo), typeof(ViewModelTwo));

        var viewModelOne = AppLocator.Current.GetService<ViewModelOne>();
        var viewModelTwo = AppLocator.Current.GetService<ViewModelTwo>();

        using (Assert.Multiple())
        {
            await Assert.That(viewModelOne).IsNotNull();
            await Assert.That(viewModelTwo).IsNotNull();
        }
    }

    /// <summary>Should resolve the screen.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task PrismDependencyResolverShouldResolveScreen()
    {
        using var builder = new SplatContainerExtension();
        _ = builder.RegisterSingleton(typeof(IScreen), typeof(MockScreen));

        var screen = AppLocator.Current.GetService<IScreen>();

        await Assert.That(screen).IsNotNull();
        await Assert.That(screen).IsTypeOf<MockScreen>();
    }

    /// <summary>Should unregister the screen.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task PrismDependencyResolverShouldUnregisterCurrentScreen()
    {
        using var builder = new SplatContainerExtension();
        _ = builder.RegisterSingleton(typeof(IScreen), typeof(MockScreen));

        await Assert.That(AppLocator.Current.GetService<IScreen>()).IsNotNull();

        AppLocator.CurrentMutable.UnregisterCurrent<IScreen>();

        await Assert.That(AppLocator.Current.GetService<IScreen>()).IsNull();
    }

    /// <summary>Should unregister the screen.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task PrismDependencyResolverShouldUnregisterCurrentScreenWithContract()
    {
        using var builder = new SplatContainerExtension();
        _ = builder.RegisterSingleton(typeof(IScreen), typeof(MockScreen), nameof(MockScreen));

        await Assert.That(AppLocator.Current.GetService<IScreen>(nameof(MockScreen))).IsNotNull();

        AppLocator.CurrentMutable.UnregisterCurrent<IScreen>(nameof(MockScreen));

        await Assert.That(AppLocator.Current.GetService<IScreen>(nameof(MockScreen))).IsNull();
    }

    /// <summary>Should unregister the screen.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task PrismDependencyResolverShouldUnregisterAllScreen()
    {
        using var builder = new SplatContainerExtension();
        _ = builder.RegisterSingleton(typeof(IScreen), typeof(MockScreen));

        await Assert.That(AppLocator.Current.GetService<IScreen>()).IsNotNull();

        AppLocator.CurrentMutable.UnregisterAll<IScreen>();

        await Assert.That(AppLocator.Current.GetService<IScreen>()).IsNull();
    }

    /// <summary>Should unregister the screen.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task PrismDependencyResolverShouldUnregisterAllScreenWithContract()
    {
        using var builder = new SplatContainerExtension();
        _ = builder.RegisterSingleton(typeof(IScreen), typeof(MockScreen), nameof(MockScreen));

        await Assert.That(AppLocator.Current.GetService<IScreen>(nameof(MockScreen))).IsNotNull();

        AppLocator.CurrentMutable.UnregisterAll<IScreen>(nameof(MockScreen));

        await Assert.That(AppLocator.Current.GetService<IScreen>(nameof(MockScreen))).IsNull();
    }

    /// <summary>Check to ensure the correct logger is returned.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    /// <remarks>
    /// Introduced for Splat #331.
    /// </remarks>
    [Test]
    public async Task PrismDependencyResolverShouldReturnRegisteredLogger()
    {
        using var c = new SplatContainerExtension();
        _ = c.Register(typeof(ILogger), typeof(ConsoleLogger));
        AppLocator.CurrentMutable.RegisterConstant<ILogManager>(
            new FuncLogManager(static _ => new WrappingFullLogger(new ConsoleLogger())));

        var d = AppLocator.Current.GetService<ILogManager>();

        await Assert.That(d).IsTypeOf<FuncLogManager>();
    }

    /// <summary>Test that a pre-init logger isn't overridden.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    /// <remarks>
    /// Introduced for Splat #331.
    /// </remarks>
    [Test]
    public async Task PrismDependencyResolverPreInitShouldReturnRegisteredLogger()
    {
        using var c = new SplatContainerExtension();
        _ = c.RegisterInstance(
            typeof(ILogManager),
            new FuncLogManager(static _ => new WrappingFullLogger(new ConsoleLogger())));

        var d = AppLocator.Current.GetService<ILogManager>();

        await Assert.That(d).IsTypeOf<FuncLogManager>();
    }

    /// <summary>Resolving a registered type with constructor parameters should build it from the supplied parameters.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ResolveWithParametersCreatesInstanceFromRegisteredType()
    {
        const string parameterValue = "payload";
        using var container = new SplatContainerExtension();
        _ = container.Register(typeof(ConstructorParameterService), typeof(ConstructorParameterService));

        var resolved = container.Resolve(typeof(ConstructorParameterService), (typeof(string), (object)parameterValue));

        await Assert.That(resolved).IsTypeOf<ConstructorParameterService>();

        var typed = (ConstructorParameterService)resolved;
        using (Assert.Multiple())
        {
            await Assert.That(typed.Parameters).Count().IsEqualTo(1);
            await Assert.That(typed.Parameters[0]).IsEqualTo(parameterValue);
        }
    }

    /// <summary>Resolving a named registration with constructor parameters builds it from the supplied parameters.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ResolveWithNameAndParametersCreatesInstanceFromNamedRegistration()
    {
        const string parameterValue = "payload";
        const string registrationName = "named";
        using var container = new SplatContainerExtension();
        _ = container.Register(typeof(ConstructorParameterService), typeof(ConstructorParameterService), registrationName);

        var resolved = container.Resolve(typeof(ConstructorParameterService), registrationName, (typeof(string), (object)parameterValue));

        await Assert.That(resolved).IsTypeOf<ConstructorParameterService>();

        var typed = (ConstructorParameterService)resolved;
        using (Assert.Multiple())
        {
            await Assert.That(typed.Parameters).Count().IsEqualTo(1);
            await Assert.That(typed.Parameters[0]).IsEqualTo(parameterValue);
        }
    }

    /// <summary>A service whose constructor records the activation parameters the container supplied to it.</summary>
    private sealed class ConstructorParameterService
    {
        /// <summary>Initializes a new instance of the <see cref="ConstructorParameterService"/> class.</summary>
        /// <param name="parameters">The activation parameters supplied by the container.</param>
        public ConstructorParameterService(IEnumerable<object> parameters) => Parameters = parameters.ToArray();

        /// <summary>Gets the activation parameters the instance was constructed with.</summary>
        public object[] Parameters { get; }
    }
}
