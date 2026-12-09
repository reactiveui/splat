// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Splat.Common.Test;

namespace Splat.Builder.Tests;

/// <summary>Unit tests for the <see cref="AppBuilder"/> class.</summary>
[NotInParallel]
public partial class AppBuilderTests
{
    /// <summary>The scope that isolates the <see cref="AppBuilder"/> state for each test.</summary>
    private AppBuilderScope? _appBuilderScope;

    /// <summary>Setup method to initialize AppBuilderScope before each test.</summary>
    [Before(Test)]
    public void SetUpAppBuilderScope() => _appBuilderScope = new();

    /// <summary>Teardown method to dispose AppBuilderScope after each test.</summary>
    [After(Test)]
    public void TearDownAppBuilderScope()
    {
        _appBuilderScope?.Dispose();
        _appBuilderScope = null;
    }

    /// <summary>Constructors the throws on null resolver.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [Test]
    public void ConstructorThrowsOnNullResolver() =>
        Assert.Throws<ArgumentNullException>(static () => _ = new AppBuilder(NullArgument.Of<IMutableDependencyResolver>(null)));

    /// <summary>Constructors the sets using builder true.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorSetsUsingBuilderTrue()
    {
        var resolver = new InternalLocator();
        _ = new AppBuilder(resolver.CurrentMutable);
        await Assert.That(AppBuilder.UsingBuilder).IsTrue();
        resolver.Dispose();
    }

    /// <summary>Creates the splat builder returns builder.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CreateSplatBuilderReturnsBuilder()
    {
        var builder = AppBuilder.CreateSplatBuilder();
        await Assert.That(builder).IsNotNull();
    }

    /// <summary>Resets the state of the builder state for tests resets static.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ResetBuilderStateForTestsResetsStaticState()
    {
        AppBuilder.ResetBuilderStateForTests();
        using (Assert.Multiple())
        {
            await Assert.That(AppBuilder.HasBeenBuilt).IsFalse();
            await Assert.That(AppBuilder.UsingBuilder).IsFalse();
        }
    }

    /// <summary>Uses the current splat locator changes resolver provider.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UseCurrentSplatLocatorChangesResolverProvider()
    {
        var resolver = new InternalLocator();
        var builder = new AppBuilder(resolver.CurrentMutable);
        var result = builder.UseCurrentSplatLocator();
        await Assert.That(result).IsSameReferenceAs(builder);
        resolver.Dispose();
    }

    /// <summary>Usings the module throws on null module.</summary>
    [Test]
    public void UsingModuleThrowsOnNullModule()
    {
        var resolver = new InternalLocator();
        var builder = new AppBuilder(resolver.CurrentMutable);
        _ = Assert.Throws<ArgumentNullException>(() => builder.UsingModule(NullArgument.Of<IModule>(null)));
        resolver.Dispose();
    }

    /// <summary>Usings the module adds module.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UsingModuleAddsModule()
    {
        var resolver = new InternalLocator();
        var builder = new AppBuilder(resolver.CurrentMutable);
        var result = builder.UsingModule(new MockModule());
        await Assert.That(result).IsSameReferenceAs(builder);
        resolver.Dispose();
    }

    /// <summary>Withes the custom registration throws on null action.</summary>
    [Test]
    public void WithCustomRegistrationThrowsOnNullAction()
    {
        var resolver = new InternalLocator();
        var builder = new AppBuilder(resolver.CurrentMutable);
        _ = Assert.Throws<ArgumentNullException>(() =>
            builder.WithCustomRegistration(NullArgument.Of<Action<IMutableDependencyResolver>>(null)));
        resolver.Dispose();
    }

    /// <summary>Withes the custom registration adds action.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WithCustomRegistrationAddsAction()
    {
        var resolver = new InternalLocator();
        var builder = new AppBuilder(resolver.CurrentMutable);
        var result = builder.WithCustomRegistration(static _ => { });
        await Assert.That(result).IsSameReferenceAs(builder);
        resolver.Dispose();
    }

    /// <summary>Withes the core services returns self.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WithCoreServicesReturnsSelf()
    {
        var resolver = new InternalLocator();
        var builder = new AppBuilder(resolver.CurrentMutable);
        var result = builder.WithCoreServices();
        await Assert.That(result).IsSameReferenceAs(builder);
        resolver.Dispose();
    }

    /// <summary>Builds the applies registrations.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task BuildAppliesRegistrations()
    {
        var resolver = new InternalLocator();
        var builder = new AppBuilder(resolver.CurrentMutable);
        var called = false;
        _ = builder.WithCustomRegistration(_ => called = true);
        _ = builder.Build();
        await Assert.That(called).IsTrue();
        resolver.Dispose();
    }

    /// <summary>Builds the does nothing if already built.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task BuildDoesNothingIfAlreadyBuilt()
    {
        var resolver = new InternalLocator();
        var builder = new AppBuilder(resolver.CurrentMutable);
        _ = builder.Build(); // sets HasBeenBuilt
        var called = false;
        _ = builder.WithCustomRegistration(_ => called = true);
        _ = builder.Build(); // should not call registration again
        await Assert.That(called).IsFalse();
        resolver.Dispose();
    }
}
