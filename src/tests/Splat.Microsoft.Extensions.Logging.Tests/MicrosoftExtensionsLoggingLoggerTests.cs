// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;

using ReactiveUI.Primitives.Disposables;

using Splat.Microsoft.Extensions.Logging;
using Splat.Tests.Mocks;

namespace Splat.Tests.Logging;

/// <summary>Tests that verify the <see cref="MicrosoftExtensionsLoggingLogger"/> class.</summary>
[InheritsTests]
public class MicrosoftExtensionsLoggingLoggerTests : FullLoggerTestBase
{
    /// <summary>Verifies the effective level falls back to <see cref="LogLevel.Fatal"/> when the wrapped logger enables no level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LevelWhenNoLevelEnabledReturnsFatal()
    {
        var mockLogger = new MockActualMicrosoftExtensionsLoggingLogger(global::Microsoft.Extensions.Logging.LogLevel.None);
        var logger = new MicrosoftExtensionsLoggingLogger(mockLogger);

        await Assert.That(logger.Level).IsEqualTo(LogLevel.Fatal);
    }

    /// <inheritdoc/>
    protected override (IFullLogger Logger, IMockLogTarget MockTarget) GetLogger(LogLevel minimumLogLevel)
    {
        var mockLogger = new MockActualMicrosoftExtensionsLoggingLogger(MapSplat2MSLog(minimumLogLevel));

        return (new WrappingFullLogger(new MicrosoftExtensionsLoggingLogger(mockLogger)), mockLogger);
    }

    /// <summary>Mappings of Splat log levels to equivalent Microsoft.Extensions.Logging log levels.</summary>
    /// <param name="key">The key to map.</param>
    /// <returns>The mapped value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the key has no mapping.</exception>
    private static global::Microsoft.Extensions.Logging.LogLevel MapSplat2MSLog(LogLevel key)
    {
        if (key == LogLevel.Debug)
        {
            return global::Microsoft.Extensions.Logging.LogLevel.Debug;
        }

        if (key == LogLevel.Info)
        {
            return global::Microsoft.Extensions.Logging.LogLevel.Information;
        }

        if (key == LogLevel.Warn)
        {
            return global::Microsoft.Extensions.Logging.LogLevel.Warning;
        }

        if (key == LogLevel.Error)
        {
            return global::Microsoft.Extensions.Logging.LogLevel.Error;
        }

        if (key == LogLevel.Fatal)
        {
            return global::Microsoft.Extensions.Logging.LogLevel.Critical;
        }

        throw new ArgumentOutOfRangeException(nameof(key));
    }

    /// <summary>Mock Logger for Testing Microsoft.Extensions.Logging.</summary>
    /// <param name="level">The minimum log level the logger is enabled for.</param>
    private sealed class MockActualMicrosoftExtensionsLoggingLogger(global::Microsoft.Extensions.Logging.LogLevel level) : global::Microsoft.Extensions.Logging.ILogger, IMockLogTarget
    {
        /// <summary>The captured log entries.</summary>
        private readonly List<(LogLevel LogLevel, string Message)> _logs = [];

        /// <inheritdoc/>
        public ICollection<(LogLevel LogLevel, string Message)> Logs => _logs;

        /// <inheritdoc/>
        public void Log<TState>(
            global::Microsoft.Extensions.Logging.LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
            {
                return;
            }

            _logs.Add((MapMSLog2Splat(logLevel), $"{state} {exception}"));
        }

        /// <inheritdoc/>
        public bool IsEnabled(global::Microsoft.Extensions.Logging.LogLevel logLevel) => logLevel >= level;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IDisposable BeginScope<TState>(TState state)
             where TState : notnull =>
            EmptyDisposable.Instance;

        /// <summary>Mappings of Microsoft.Extensions.Logging log levels to equivalent Splat log levels.</summary>
        /// <param name="key">The key to map.</param>
        /// <returns>The mapped value.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the key has no mapping.</exception>
        private static LogLevel MapMSLog2Splat(global::Microsoft.Extensions.Logging.LogLevel key)
        {
            if (key == global::Microsoft.Extensions.Logging.LogLevel.Debug)
            {
                return LogLevel.Debug;
            }

            if (key == global::Microsoft.Extensions.Logging.LogLevel.Information)
            {
                return LogLevel.Info;
            }

            if (key == global::Microsoft.Extensions.Logging.LogLevel.Warning)
            {
                return LogLevel.Warn;
            }

            if (key == global::Microsoft.Extensions.Logging.LogLevel.Error)
            {
                return LogLevel.Error;
            }

            if (key == global::Microsoft.Extensions.Logging.LogLevel.Critical)
            {
                return LogLevel.Fatal;
            }

            throw new ArgumentOutOfRangeException(nameof(key));
        }
    }
}
