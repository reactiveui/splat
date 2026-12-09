// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Builder;
using Splat.Common.Test;
using Splat.Tests.Mocks;

namespace Splat.Tests.Logging;

/// <summary>Coverage tests for the <see cref="SplatLogManagerModule"/> class.</summary>
public class SplatLogManagerModuleCoverageTests
{
    /// <summary>Test that Configure registers an ILogManager on an empty resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConfigureOnEmptyResolverRegistersLogManager()
    {
        var resolver = new ModernDependencyResolver();
        resolver.Register<ILogger>(static () => new TextLogger());

        new SplatLogManagerModule(resolver).Configure(resolver);

        await Assert.That(resolver.HasRegistration<ILogManager>()).IsTrue();
    }

    /// <summary>Test that Configure registers a DefaultLogManager on an empty resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConfigureOnEmptyResolverRegistersDefaultLogManager()
    {
        var resolver = new ModernDependencyResolver();
        resolver.Register<ILogger>(static () => new TextLogger());

        new SplatLogManagerModule(resolver).Configure(resolver);

        await Assert.That(resolver.GetService<ILogManager>()).IsTypeOf<DefaultLogManager>();
    }

    /// <summary>Test that Configure does not replace an already registered ILogManager.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConfigureDoesNotReplaceExistingLogManager()
    {
        var resolver = new ModernDependencyResolver();
        var existing = new FuncLogManager(static _ => new WrappingFullLogger(new TextLogger()));
        resolver.Register<ILogManager>(() => existing);

        new SplatLogManagerModule(resolver).Configure(resolver);

        await Assert.That(resolver.GetService<ILogManager>()).IsSameReferenceAs(existing);
    }

    /// <summary>Test that Configure throws when the resolver is null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConfigureWithNullResolverThrows()
    {
        var current = new ModernDependencyResolver();

        await Assert.That(() => new SplatLogManagerModule(current).Configure(NullArgument.Of<IMutableDependencyResolver>(null))).Throws<ArgumentNullException>();
    }
}
