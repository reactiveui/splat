// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Exceptions;
using Serilog.Formatting.Display;

using Splat.Common.Test;
using Splat.Serilog;
using Splat.Tests.Mocks;

namespace Splat.Tests.Logging;

/// <summary>Tests that verify the <see cref="SerilogFullLogger"/> class.</summary>
[NotInParallel] // touches global static state (AppLocator, Serilog.Log.Logger)
[InheritsTests]
public class SerilogLoggerTests : FullLoggerTestBase
{
    /// <summary>The newline characters used to trim log messages.</summary>
    private static readonly char[] _newLine = Environment.NewLine.ToCharArray();

    /// <summary>The app locator scope used to isolate registrations per test.</summary>
    private AppLocatorScope? _appLocatorScope;

    /// <summary>Setup method to initialize AppLocatorScope before each test.</summary>
    [Before(Test)]
    public void SetUpAppLocatorScope() => _appLocatorScope = new();

    /// <summary>Teardown method to dispose AppLocatorScope after each test.</summary>
    [After(Test)]
    public void TearDownAppLocatorScope()
    {
        _appLocatorScope?.Dispose();
        _appLocatorScope = null;
    }

    /// <summary>Test to make sure the calling `UseSerilogWithWrappingFullLogger` logs.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConfiguringWithStaticLogShouldWriteMessage()
    {
        var (seriLogger, target) = CreateSerilogger(LogLevel.Debug);
        Log.Logger = seriLogger;

        Locator.CurrentMutable.UseSerilogFullLogger();

        await Assert.That(target.Logs).IsEmpty();

        const IEnableLogger logger = null!;
        logger!.Log().Debug<DummyObjectClass2>(LoggerTestConstants.TestMessage);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs).Count().IsEqualTo(1);
            await Assert.That(target.Logs.Last().Message.Trim(_newLine).Trim()).IsEqualTo(LoggerTestConstants.TestMessage);
        }
    }

    /// <summary>Test to make calling `UseSerilogWithWrappingFullLogger(Serilog.ILogger)` logs.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConfiguringWithPreConfiguredLogShouldWriteMessage()
    {
        var (seriLogger, target) = CreateSerilogger(LogLevel.Debug);
        AppLocator.CurrentMutable.UseSerilogFullLogger(seriLogger);

        await Assert.That(target.Logs).IsEmpty();
        const IEnableLogger logger = null!;
        logger!.Log().Debug<DummyObjectClass2>(LoggerTestConstants.TestMessage);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs).Count().IsEqualTo(1);
            await Assert.That(target.Logs.Last().Message.Trim(_newLine).Trim()).IsEqualTo(LoggerTestConstants.TestMessage);
        }
    }

    /// <inheritdoc/>
    protected override (IFullLogger Logger, IMockLogTarget MockTarget) GetLogger(LogLevel minimumLogLevel)
    {
        var (log, messages) = CreateSerilogger(minimumLogLevel);
        return (new SerilogFullLogger(log), messages);
    }

    /// <summary>Creates a Serilog logger and its associated mock log target.</summary>
    /// <param name="minimumLogLevel">The minimum log level to capture.</param>
    /// <returns>A tuple containing the Serilog logger and the mock log target.</returns>
    private static (Logger Logger, IMockLogTarget MockTarget) CreateSerilogger(LogLevel minimumLogLevel)
    {
        var messages = new LogTarget();

        var log = new LoggerConfiguration()
            .Enrich
            .WithExceptionDetails()
            .MinimumLevel
            .Is(MapMappingsToSerilog(minimumLogLevel))
            .WriteTo
            .Sink(messages)
            .CreateLogger();

        return (log, messages);
    }

    /// <summary>Gets a list of mappings of Serilog levels and equivalent Splat log levels.</summary>
    /// <param name="key">The key to map.</param>
    /// <returns>The mapped value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the key has no mapping.</exception>
    private static LogEventLevel MapMappingsToSerilog(LogLevel key)
    {
        if (key == LogLevel.Debug)
        {
            return LogEventLevel.Debug;
        }

        if (key == LogLevel.Info)
        {
            return LogEventLevel.Information;
        }

        if (key == LogLevel.Warn)
        {
            return LogEventLevel.Warning;
        }

        if (key == LogLevel.Error)
        {
            return LogEventLevel.Error;
        }

        if (key == LogLevel.Fatal)
        {
            return LogEventLevel.Fatal;
        }

        throw new ArgumentOutOfRangeException(nameof(key));
    }

    /// <summary>A Serilog sink that captures emitted log events for assertions.</summary>
    private sealed class LogTarget : ILogEventSink, IMockLogTarget
    {
        /// <summary>The formatter used to render captured log events.</summary>
        private static readonly MessageTemplateTextFormatter _formatter = new("{Message} {Exception}", CultureInfo.InvariantCulture);

        /// <summary>The captured log entries.</summary>
        private readonly List<(LogLevel LogLevel, string Message)> _logs = [];

        /// <inheritdoc/>
        public ICollection<(LogLevel LogLevel, string Message)> Logs => _logs;

        /// <inheritdoc/>
        public void Emit(LogEvent logEvent)
        {
            using var buffer = new StringWriter();
            var logLevel = MapMappingsToSplat(logEvent.Level);
            _formatter.Format(logEvent, buffer);
            var message = buffer.ToString();

            _logs.Add((logLevel, message));
        }

        /// <summary>Gets a list of mappings of Serilog levels and equivalent Splat log levels.</summary>
        /// <param name="key">The key to map.</param>
        /// <returns>The mapped value.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the key has no mapping.</exception>
        private static LogLevel MapMappingsToSplat(LogEventLevel key)
        {
            if (key == LogEventLevel.Debug)
            {
                return LogLevel.Debug;
            }

            if (key == LogEventLevel.Information)
            {
                return LogLevel.Info;
            }

            if (key == LogEventLevel.Warning)
            {
                return LogLevel.Warn;
            }

            if (key == LogEventLevel.Error)
            {
                return LogLevel.Error;
            }

            if (key == LogEventLevel.Fatal)
            {
                return LogLevel.Fatal;
            }

            throw new ArgumentOutOfRangeException(nameof(key));
        }
    }
}
