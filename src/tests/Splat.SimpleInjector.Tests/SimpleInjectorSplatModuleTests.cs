// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using SimpleInjector;

using Splat.Builder;
using Splat.Common.Test;

namespace Splat.SimpleInjector.Tests;

/// <summary>Tests for <see cref="SimpleInjectorSplatModule"/>.</summary>
[NotInParallel] // Configure replaces the global AppLocator.
public sealed class SimpleInjectorSplatModuleTests
{
    /// <summary>Verifies the module refuses a missing container.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorWithNullContainerThrows()
    {
        using var initializer = new SimpleInjectorInitializer();

        await Assert.That(() => new SimpleInjectorSplatModule(NullArgument.Of<Container>(null), initializer)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies the module refuses a missing initializer.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorWithNullInitializerThrows()
    {
        await using var container = new Container();

        await Assert.That(() => new SimpleInjectorSplatModule(container, NullArgument.Of<SimpleInjectorInitializer>(null))).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies configuring the module makes the supplied container the application's resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConfigureUsesTheContainerAsTheAppLocator()
    {
        using var scope = new AppLocatorScope();
        await using var container = new Container();
        container.Register<ViewModelOne>();
        using var initializer = new SimpleInjectorInitializer();
        using var resolver = new InstanceGenericFirstDependencyResolver();

        new SimpleInjectorSplatModule(container, initializer).Configure(resolver);

        using (Assert.Multiple())
        {
            await Assert.That(AppLocator.Current).IsTypeOf<SimpleInjectorDependencyResolver>();
            await Assert.That(AppLocator.Current.GetService<ViewModelOne>()).IsNotNull();
        }
    }
}
