// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Common.Test;
using Splat.NLog;

namespace Splat.Tests.Logging;

/// <summary>Tests that verify the NLog <see cref="MutableDependencyResolverExtensions"/> registration helpers.</summary>
public class MutableDependencyResolverExtensionsCoverageTests
{
    /// <summary>Verifies that calling the extension registers an <see cref="ILogManager"/> on the resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UseNLogWithWrappingFullLoggerRegistersILogManager()
    {
        using var resolver = new ModernDependencyResolver();

        resolver.UseNLogWithWrappingFullLogger();

        var logManager = resolver.GetService(TestType.Erase(typeof(ILogManager)));

        await Assert.That(logManager).IsNotNull();
    }

    /// <summary>Verifies that the registered <see cref="ILogManager"/> yields a working logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UseNLogWithWrappingFullLoggerResolvesWorkingLogger()
    {
        using var resolver = new ModernDependencyResolver();

        resolver.UseNLogWithWrappingFullLogger();

        var logManager = (ILogManager)RequiredValue.Of(resolver.GetService(TestType.Erase(typeof(ILogManager))));
        var logger = RequiredValue.Of(logManager).GetLogger(typeof(MutableDependencyResolverExtensionsCoverageTests));

        await Assert.That(logger).IsNotNull();
        await Assert.That(logger).IsTypeOf<NLogLogger>();
    }

    /// <summary>Verifies that the extension throws when invoked on a null resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UseNLogWithWrappingFullLoggerNullResolverThrows() =>
        await Assert.That(static () => NullArgument.Of<IMutableDependencyResolver>(null).UseNLogWithWrappingFullLogger()).Throws<ArgumentNullException>();
}
