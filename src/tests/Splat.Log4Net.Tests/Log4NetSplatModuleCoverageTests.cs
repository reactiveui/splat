// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Builder;
using Splat.Common.Test;

namespace Splat.Tests.Logging;

/// <summary>Tests that verify the <see cref="Log4NetSplatModule"/> registers log4net logging.</summary>
public class Log4NetSplatModuleCoverageTests
{
    /// <summary>Verifies that <see cref="Log4NetSplatModule.Configure"/> registers an <see cref="ILogManager"/>.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConfigureRegistersILogManager()
    {
        var resolver = new ModernDependencyResolver();
        var module = new Log4NetSplatModule();

        module.Configure(resolver);

        var logManager = resolver.GetService(TestType.Erase(typeof(ILogManager)));

        await Assert.That(logManager).IsNotNull();
    }

    /// <summary>Verifies that the module's registered manager produces a usable logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConfigureRegisteredManagerProducesLogger()
    {
        var resolver = new ModernDependencyResolver();
        var module = new Log4NetSplatModule();

        module.Configure(resolver);

        var logManager = (ILogManager)RequiredValue.Of(resolver.GetService(TestType.Erase(typeof(ILogManager))));
        var logger = RequiredValue.Of(logManager).GetLogger(typeof(Log4NetSplatModuleCoverageTests));

        await Assert.That(logger).IsNotNull();
    }
}
