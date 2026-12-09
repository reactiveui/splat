// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using DryIoc;

using Splat.Builder;
using Splat.Common.Test;

namespace Splat.DryIoc.Tests;

/// <summary>Tests for <see cref="DryIocSplatModule"/>.</summary>
[NotInParallel] // Configure replaces the global AppLocator.
public sealed class DryIocSplatModuleTests
{
    /// <summary>Verifies the module refuses a missing container.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorWithNullContainerThrows() =>
        await Assert.That(static () => new DryIocSplatModule(NullArgument.Of<IContainer>(null))).Throws<ArgumentNullException>();

    /// <summary>Verifies configuring the module makes the supplied container the application's resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConfigureUsesTheContainerAsTheAppLocator()
    {
        using var scope = new AppLocatorScope();
        await using var container = new Container();
        container.Register<ViewModelOne>();
        using var resolver = new InstanceGenericFirstDependencyResolver();

        new DryIocSplatModule(container).Configure(resolver);

        using (Assert.Multiple())
        {
            await Assert.That(AppLocator.Current).IsTypeOf<DryIocDependencyResolver>();
            await Assert.That(AppLocator.Current.GetService<ViewModelOne>()).IsNotNull();
        }
    }
}
