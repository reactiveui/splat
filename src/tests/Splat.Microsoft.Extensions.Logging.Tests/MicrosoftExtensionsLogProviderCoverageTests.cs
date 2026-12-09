// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;

using Splat.Common.Test;
using Splat.Microsoft.Extensions.Logging;

using MsLogLevel = Microsoft.Extensions.Logging.LogLevel;

namespace Splat.Tests.Logging;

/// <summary>Tests that verify the <see cref="MicrosoftExtensionsLogProvider"/> class.</summary>
[NotInParallel]
public partial class MicrosoftExtensionsLogProviderCoverageTests
{
    /// <summary>The category name used when creating the logger under test.</summary>
    private const string Category = "MyCategory";

    /// <summary>The log state value passed to scope and write calls.</summary>
    private const string LogState = "state";

    /// <summary>A missing formatter for string state, held in a field so the log call does not build it on each call.</summary>
    private static readonly Func<string, Exception?, string> NullStringFormatter = NullArgument.Of<Func<string, Exception?, string>>(null);

    /// <summary>A missing formatter for integer state, held in a field so the log call does not build it on each call.</summary>
    private static readonly Func<int, Exception?, string> NullIntegerFormatter = NullArgument.Of<Func<int, Exception?, string>>(null);

    /// <summary>Verifies the provider creates a non-null logger.</summary>
    /// <returns>A task representing the asynchronous test operation.</returns>
    [Test]
    public async Task CreateLoggerReturnsLogger()
    {
        using var provider = new MicrosoftExtensionsLogProvider();

        var logger = provider.CreateLogger(Category);

        await Assert.That(logger).IsNotNull();
    }

    /// <summary>Verifies disposing the provider does not throw.</summary>
    /// <returns>A task representing the asynchronous test operation.</returns>
    [Test]
    public async Task DisposeDoesNotThrow()
    {
        var provider = new MicrosoftExtensionsLogProvider();

        await Assert.That(() => provider.Dispose()).ThrowsNothing();
    }

    /// <summary>Verifies the adapter logger is enabled for all levels except None.</summary>
    /// <param name="logLevel">The Microsoft log level to evaluate.</param>
    /// <returns>A task representing the asynchronous test operation.</returns>
    [Test]
    [Arguments(MsLogLevel.Trace)]
    [Arguments(MsLogLevel.Debug)]
    [Arguments(MsLogLevel.Information)]
    [Arguments(MsLogLevel.Warning)]
    [Arguments(MsLogLevel.Error)]
    [Arguments(MsLogLevel.Critical)]
    public async Task IsEnabledTrueForAllExceptNone(MsLogLevel logLevel)
    {
        using var provider = new MicrosoftExtensionsLogProvider();
        var logger = provider.CreateLogger(Category);

        await Assert.That(logger.IsEnabled(logLevel)).IsTrue();
    }

    /// <summary>Verifies the adapter logger is disabled for the None level.</summary>
    /// <returns>A task representing the asynchronous test operation.</returns>
    [Test]
    public async Task IsEnabledFalseForNone()
    {
        using var provider = new MicrosoftExtensionsLogProvider();
        var logger = provider.CreateLogger(Category);

        await Assert.That(logger.IsEnabled(MsLogLevel.None)).IsFalse();
    }

    /// <summary>Verifies the adapter logger returns a non-null disposable scope.</summary>
    /// <returns>A task representing the asynchronous test operation.</returns>
    [Test]
    public async Task BeginScopeDoesNotThrow()
    {
        using var provider = new MicrosoftExtensionsLogProvider();
        var logger = provider.CreateLogger(Category);

        await Assert.That(() => logger.BeginScope(LogState)).ThrowsNothing();
    }

    /// <summary>Verifies a None-level write is skipped and does not forward to Splat.</summary>
    /// <returns>A task representing the asynchronous test operation.</returns>
    [Test]
    public async Task LogNoneLevelDoesNotForward()
    {
        using var scope = new AppLocatorScope();
        var capture = RegisterCapturingLogManager();

        using var provider = new MicrosoftExtensionsLogProvider();
        var logger = provider.CreateLogger(Category);

        logger.Log(MsLogLevel.None, new(0), LogState, null, static (state, _) => state);

        await Assert.That(capture.Logs).IsEmpty();
    }

    /// <summary>Verifies an enabled-level write forwards the formatted message to Splat.</summary>
    /// <param name="microsoftLevel">The Microsoft log level used for the write.</param>
    /// <param name="expectedSplatLevel">The expected Splat log level after mapping.</param>
    /// <returns>A task representing the asynchronous test operation.</returns>
    [Test]
    [Arguments(MsLogLevel.Debug, LogLevel.Debug)]
    [Arguments(MsLogLevel.Information, LogLevel.Info)]
    [Arguments(MsLogLevel.Warning, LogLevel.Warn)]
    [Arguments(MsLogLevel.Error, LogLevel.Error)]
    [Arguments(MsLogLevel.Critical, LogLevel.Fatal)]
    public async Task LogEnabledLevelForwardsToSplat(MsLogLevel microsoftLevel, LogLevel expectedSplatLevel)
    {
        using var scope = new AppLocatorScope();
        var capture = RegisterCapturingLogManager();

        using var provider = new MicrosoftExtensionsLogProvider();
        var logger = provider.CreateLogger(Category);

        logger.Log(microsoftLevel, new(0), "hello", null, static (state, _) => state);

        await Assert.That(capture.Logs.Count).IsEqualTo(1);
        await Assert.That(capture.Logs[0].LogLevel).IsEqualTo(expectedSplatLevel);
    }

    /// <summary>Verifies a null formatter throws an <see cref="ArgumentNullException"/>.</summary>
    /// <returns>A task representing the asynchronous test operation.</returns>
    [Test]
    public async Task LogNullFormatterThrows()
    {
        using var scope = new AppLocatorScope();
        _ = RegisterCapturingLogManager();

        using var provider = new MicrosoftExtensionsLogProvider();
        var logger = provider.CreateLogger(Category);

        await Assert.That(() => logger.Log(MsLogLevel.Information, new(0), LogState, null, NullStringFormatter)).Throws<ArgumentNullException>();
    }

    /// <summary>Registers an <see cref="ILogManager"/> backed by a capturing logger so writes can be observed.</summary>
    /// <returns>The capturing logger used as the backing store.</returns>
    private static CapturingLogger RegisterCapturingLogManager()
    {
        var capture = new CapturingLogger();
        AppLocator.CurrentMutable.Register<ILogManager>(() => new FuncLogManager(_ => new WrappingFullLogger(capture)));
        return capture;
    }

    /// <summary>A minimal <see cref="ILogger"/> that records every write for verification.</summary>
    private sealed class CapturingLogger : ILogger
    {
        /// <summary>Gets the captured log entries.</summary>
        public List<(LogLevel LogLevel, string Message)> Logs { get; } = [];

        /// <inheritdoc/>
        public LogLevel Level => LogLevel.Debug;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Write(string message, LogLevel logLevel) => Logs.Add((logLevel, message));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Write(Exception exception, string message, LogLevel logLevel) => Logs.Add((logLevel, message));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Write(string message, Type type, LogLevel logLevel) => Logs.Add((logLevel, message));

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Write(Exception exception, string message, Type type, LogLevel logLevel) => Logs.Add((logLevel, message));
    }
}
