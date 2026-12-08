// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Ninject;

using Splat.Builder;
using Splat.Common.Test;

namespace Splat.Ninject.Tests;

/// <summary>Tests for <see cref="NinjectSplatModule"/>.</summary>
[NotInParallel] // Configure replaces the global AppLocator.
public sealed class NinjectSplatModuleTests
{
    /// <summary>Verifies the module refuses a missing kernel.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorWithNullKernelThrows() =>
        await Assert.That(static () => new NinjectSplatModule(NullArgument.Of<IKernel>(null))).Throws<ArgumentNullException>();

    /// <summary>Verifies configuring the module makes the supplied kernel the application's resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConfigureUsesTheKernelAsTheAppLocator()
    {
        using var scope = new NinjectKernelScope();
        var kernel = new StandardKernel();
        scope.TrackKernel(kernel);
        _ = kernel.Bind<ViewModelOne>().ToSelf();
        using var resolver = new InstanceGenericFirstDependencyResolver();

        new NinjectSplatModule(kernel).Configure(resolver);

        using (Assert.Multiple())
        {
            await Assert.That(AppLocator.Current).IsTypeOf<NinjectDependencyResolver>();
            await Assert.That(AppLocator.Current.GetService<ViewModelOne>()).IsNotNull();
        }
    }
}
