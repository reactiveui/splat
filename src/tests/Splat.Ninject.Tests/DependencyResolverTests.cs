// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Ninject;

using Splat.Common.Test;

namespace Splat.Ninject.Tests;

/// <summary>Tests for the Ninject dependency resolver.</summary>
[NotInParallel]
public class DependencyResolverTests
{
    /// <summary>The Ninject kernel scope managing kernel and AppLocator state for the current test.</summary>
    private NinjectKernelScope? _scope;

    /// <summary>Setup method to initialize Ninject scope before each test.</summary>
    [Before(Test)]
    public void SetUp() => _scope = new();

    /// <summary>Teardown method to dispose Ninject scope after each test.</summary>
    [After(Test)]
    public void TearDown()
    {
        _scope?.Dispose();
        _scope = null;
    }

    /// <summary>Should resolve views.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task NinjectDependencyResolverShouldResolveViews()
    {
        var container = new StandardKernel();
        RequiredValue.Of(_scope).TrackKernel(container);
        _ = container.Bind<IViewFor<ViewModelOne>>().To<ViewOne>();
        _ = container.Bind<IViewFor<ViewModelTwo>>().To<ViewTwo>();
        container.UseNinjectDependencyResolver();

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

    /// <summary>Should return null when no binding exists.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task NinjectDependencyResolverShouldReturnNull()
    {
        var container = new StandardKernel();
        RequiredValue.Of(_scope).TrackKernel(container);
        container.UseNinjectDependencyResolver();

        var viewOne = AppLocator.Current.GetService<IViewFor<ViewModelOne>>();

        await Assert.That(viewOne).IsNull();
    }

    /// <summary>GetServices should return an empty collection when no bindings exist.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task NinjectDependencyResolverGetServicesShouldReturnEmptyCollection()
    {
        var container = new StandardKernel();
        RequiredValue.Of(_scope).TrackKernel(container);
        container.UseNinjectDependencyResolver();

        var viewOne = AppLocator.Current.GetServices<IViewFor<ViewModelOne>>();

        await Assert.That(viewOne).IsEmpty();
    }

    /// <summary>Should resolve views.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task NinjectDependencyResolverShouldResolveNamedView()
    {
        var container = new StandardKernel();
        RequiredValue.Of(_scope).TrackKernel(container);
        _ = container.Bind<IViewFor<ViewModelTwo>>().To<ViewTwo>();
        container.UseNinjectDependencyResolver();

        var viewTwo = AppLocator.Current.GetService<IViewFor<ViewModelTwo>>();

        await Assert.That(viewTwo).IsNotNull();
        await Assert.That(viewTwo).IsTypeOf<ViewTwo>();
    }

    /// <summary>Should resolve view models.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task NinjectDependencyResolverShouldResolveViewModels()
    {
        var container = new StandardKernel();
        RequiredValue.Of(_scope).TrackKernel(container);
        _ = container.Bind<ViewModelOne>().ToSelf();
        _ = container.Bind<ViewModelTwo>().ToSelf();
        container.UseNinjectDependencyResolver();

        var viewModelOne = AppLocator.Current.GetService<ViewModelOne>();
        var viewModelTwo = AppLocator.Current.GetService<ViewModelTwo>();

        using (Assert.Multiple())
        {
            await Assert.That(viewModelOne).IsNotNull();
            await Assert.That(viewModelTwo).IsNotNull();
        }
    }

    /// <summary>Should resolve screen.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task NinjectDependencyResolverShouldResolveScreen()
    {
        var container = new StandardKernel();
        RequiredValue.Of(_scope).TrackKernel(container);
        _ = container.Bind<IScreen>().ToConstant(new MockScreen());
        container.UseNinjectDependencyResolver();

        var screen = AppLocator.Current.GetService<IScreen>();

        await Assert.That(screen).IsNotNull();
        await Assert.That(screen).IsTypeOf<MockScreen>();
    }

    /// <summary>Should throw an exception if UnregisterCurrent is called. (Pending verification).</summary>
    [Test]
    [Skip("Further testing required")]
    public void NinjectDependencyResolverShouldThrowIfUnregisterCurrentCalled()
    {
        var container = new StandardKernel();
        RequiredValue.Of(_scope).TrackKernel(container);
        container.UseNinjectDependencyResolver();

        _ = Assert.Throws<NotSupportedException>(static () =>
            AppLocator.CurrentMutable.UnregisterCurrent<IScreen>());
    }

    /// <summary>Should unregister all.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task NinjectDependencyResolverShouldUnregisterAll()
    {
        var container = new StandardKernel();
        RequiredValue.Of(_scope).TrackKernel(container);
        _ = container.Bind<IScreen>().ToConstant(new MockScreen());
        container.UseNinjectDependencyResolver();

        var screen = AppLocator.Current.GetService<IScreen>();

        await Assert.That(screen).IsNotNull();
        await Assert.That(screen).IsTypeOf<MockScreen>();

        AppLocator.CurrentMutable.UnregisterAll<IScreen>();

        var result = AppLocator.Current.GetService<IScreen>();
        await Assert.That(result).IsNull();
    }

    /// <summary>Should throw an exception if service registration callback is called.</summary>
    [Test]
    public void NinjectDependencyResolverShouldThrowIfServiceRegistionCallbackCalled()
    {
        var container = new StandardKernel();
        RequiredValue.Of(_scope).TrackKernel(container);
        container.UseNinjectDependencyResolver();

        _ = Assert.Throws<NotSupportedException>(static () =>
            AppLocator.CurrentMutable.ServiceRegistrationCallback(TestType.Erase(typeof(IScreen)), static _ => { }));
    }
}
