// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Extensions.DependencyInjection;

using Splat.Builder;
using Splat.Common.Test;

namespace Splat.Microsoft.Extensions.DependencyInjection.Tests;

/// <summary>Tests for <see cref="MicrosoftDependencyResolverModule"/>.</summary>
[NotInParallel] // Configure replaces the global AppLocator.
public sealed class MicrosoftDependencyResolverModuleTests
{
    /// <summary>Verifies the module refuses a missing service collection.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorWithNullServiceCollectionThrows() =>
        await Assert.That(static () => new MicrosoftDependencyResolverModule(NullArgument.Of<IServiceCollection>(null))).Throws<ArgumentNullException>();

    /// <summary>Verifies configuring the module makes the supplied service collection the application's resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConfigureUsesTheServiceCollectionAsTheAppLocator()
    {
        using var scope = new AppLocatorScope();
        var services = new ServiceCollection();
        _ = services.AddTransient<ViewModelOne>();
        using var resolver = new InstanceGenericFirstDependencyResolver();

        new MicrosoftDependencyResolverModule(services).Configure(resolver);

        using (Assert.Multiple())
        {
            await Assert.That(AppLocator.Current).IsTypeOf<MicrosoftDependencyResolver>();
            await Assert.That(AppLocator.Current.GetService<ViewModelOne>()).IsNotNull();
        }
    }
}
