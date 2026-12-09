// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using SkiaSharp;

using Splat.Builder;
using Splat.Common.Test;

namespace Splat.SkiaSharp.Tests;

/// <summary>Unit tests for registering Skia as the bitmap loader.</summary>
public sealed class SkiaSharpSplatModuleTests
{
    /// <summary>Verifies that the module registers a loader that can be resolved.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConfigureRegistersTheBitmapLoader()
    {
        using var resolver = new ModernDependencyResolver();

        new SkiaSharpSplatModule().Configure(resolver);

        using (Assert.Multiple())
        {
            await Assert.That(resolver.HasRegistration<IBitmapLoader>()).IsTrue();
            await Assert.That(resolver.GetService<IBitmapLoader>()).IsTypeOf<SkiaBitmapLoader>();
        }
    }

    /// <summary>Verifies that a module built with a sampling passes it to the loader.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConfigureWithASamplingPassesItToTheLoader()
    {
        using var resolver = new ModernDependencyResolver();
        var sampling = new SKSamplingOptions(SKFilterMode.Nearest);

        new SkiaSharpSplatModule(sampling).Configure(resolver);

        await Assert.That(((SkiaBitmapLoader)RequiredValue.Of(resolver.GetService<IBitmapLoader>())).Sampling).IsEqualTo(sampling);
    }

    /// <summary>Verifies that configuring twice leaves a usable registration.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConfigureTwiceLeavesAUsableRegistration()
    {
        using var resolver = new ModernDependencyResolver();
        var module = new SkiaSharpSplatModule();

        module.Configure(resolver);
        module.Configure(resolver);

        await Assert.That(resolver.GetService<IBitmapLoader>()).IsNotNull();
    }

    /// <summary>Verifies that the module rejects a missing resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConfigureWithoutAResolverThrows() =>
        await Assert.That(static () => new SkiaSharpSplatModule().Configure(NullArgument.Of<IMutableDependencyResolver>(null))).Throws<ArgumentNullException>();

    /// <summary>Verifies that the registration extension registers a loader that can be resolved.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UseSkiaSharpBitmapLoaderRegistersTheBitmapLoader()
    {
        using var resolver = new ModernDependencyResolver();

        resolver.UseSkiaSharpBitmapLoader();

        await Assert.That(resolver.GetService<IBitmapLoader>()).IsTypeOf<SkiaBitmapLoader>();
    }

    /// <summary>Verifies that the registration extension passes the chosen sampling to the loader.</summary>
    /// <param name="resampler">The cubic resampler coefficient to build the sampling from.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Arguments(0.33F)]
    public async Task UseSkiaSharpBitmapLoaderWithASamplingPassesItToTheLoader(float resampler)
    {
        using var resolver = new ModernDependencyResolver();
        var sampling = new SKSamplingOptions(new SKCubicResampler(resampler, resampler));

        resolver.UseSkiaSharpBitmapLoader(sampling);

        await Assert.That(((SkiaBitmapLoader)RequiredValue.Of(resolver.GetService<IBitmapLoader>())).Sampling).IsEqualTo(sampling);
    }

    /// <summary>Verifies that the registration extensions reject a missing resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UseSkiaSharpBitmapLoaderWithoutAResolverThrows()
    {
        var sampling = new SKSamplingOptions(SKFilterMode.Nearest);

        using (Assert.Multiple())
        {
            await Assert.That(static () => NullArgument.Of<IMutableDependencyResolver>(null).UseSkiaSharpBitmapLoader()).Throws<ArgumentNullException>();
            await Assert.That(() => NullArgument.Of<IMutableDependencyResolver>(null).UseSkiaSharpBitmapLoader(sampling)).Throws<ArgumentNullException>();
        }
    }

    /// <summary>Verifies that the module can be composed through the application builder.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [NotInParallel] // Mutates the builder's global built state.
    public async Task UsingModuleRegistersTheBitmapLoaderOnTheBuildersResolver()
    {
        using var resolver = new ModernDependencyResolver();
        AppBuilder.ResetBuilderStateForTests();

        _ = new AppBuilder(resolver).UsingModule(new SkiaSharpSplatModule()).Build();

        await Assert.That(resolver.GetService<IBitmapLoader>()).IsTypeOf<SkiaBitmapLoader>();
    }
}
