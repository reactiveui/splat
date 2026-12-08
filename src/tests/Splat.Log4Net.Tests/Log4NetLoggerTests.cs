// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using log4net;
using log4net.Core;
using log4net.Layout;
using log4net.Repository.Hierarchy;

using IMockLogTarget = Splat.Tests.Mocks.IMockLogTarget;
using Log4NetLogger = Splat.Log4Net.Log4NetLogger;

namespace Splat.Tests.Logging;

/// <summary>Tests that verify the <see cref="Log4NetLogger"/> class.</summary>
[InheritsTests]
[NotInParallel]
public class Log4NetLoggerTests : FullLoggerTestBase
{
    /// <summary>The log4net hierarchy repository used during the test.</summary>
    private Hierarchy? _hierarchy;

    /// <summary>The memory appender currently attached to the hierarchy root.</summary>
    private log4net.Appender.MemoryAppender? _currentAppender;

    /// <summary>Set up clean state before each test to prevent state leakage.</summary>
    [Before(HookType.Test)]
    public void SetupTest()
    {
        // Get the repository and clean up any existing appenders
        _hierarchy = (Hierarchy)LogManager.GetRepository(GetType().Assembly);

        // Remove all appenders from root to start with a clean state
        _hierarchy.Root.RemoveAllAppenders();

        // Reset the repository to unconfigured state
        _hierarchy.ResetConfiguration();
    }

    /// <summary>Clean up the current test's appender after each test.</summary>
    [After(HookType.Test)]
    public void CleanupTest()
    {
        if (_hierarchy is not null && _currentAppender is not null)
        {
            _ = _hierarchy.Root.RemoveAppender(_currentAppender);
            _currentAppender.Close();
            _currentAppender = null;
        }

        if (_hierarchy is null)
        {
            return;
        }

        // Reset to a clean state for the next test
        _hierarchy.Root.RemoveAllAppenders();
        _hierarchy.ResetConfiguration();
        _hierarchy = null;
    }

    /// <inheritdoc/>
    protected override (IFullLogger Logger, IMockLogTarget MockTarget) GetLogger(LogLevel minimumLogLevel)
    {
        _hierarchy = (Hierarchy)LogManager.GetRepository(GetType().Assembly);

        // Configure the repository with appender
        var memoryAppender = new log4net.Appender.MemoryAppender { Threshold = MapSplat2log4net(minimumLogLevel), Layout = new PatternLayout { ConversionPattern = "%m %exception", }, };

        memoryAppender.ActivateOptions();
        _currentAppender = memoryAppender;

        _hierarchy.Root.AddAppender(memoryAppender);
        _hierarchy.Root.Level = MapSplat2log4net(minimumLogLevel);
        _hierarchy.Configured = true;

        // Get a logger with a unique name
        var loggerName = Guid.NewGuid().ToString();
        var log4netLogger = LogManager.GetLogger(loggerName);
        ((Logger)log4netLogger.Logger).Level = MapSplat2log4net(minimumLogLevel);

        var memoryWrapper = new MemoryTargetWrapper(memoryAppender);

        return (new WrappingFullLogger(new Log4NetLogger(log4netLogger)), memoryWrapper);
    }

    /// <summary>Mappings of Splat log levels to equivalent log4net levels.</summary>
    /// <param name="key">The key to map.</param>
    /// <returns>The mapped value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the key has no mapping.</exception>
    private static Level MapSplat2log4net(LogLevel key)
    {
        if (key == LogLevel.Debug)
        {
            return Level.Debug;
        }

        if (key == LogLevel.Info)
        {
            return Level.Info;
        }

        if (key == LogLevel.Warn)
        {
            return Level.Warn;
        }

        if (key == LogLevel.Error)
        {
            return Level.Error;
        }

        if (key == LogLevel.Fatal)
        {
            return Level.Fatal;
        }

        throw new ArgumentOutOfRangeException(nameof(key));
    }

    /// <summary>Wraps a log4net memory appender and exposes captured events for assertions.</summary>
    /// <param name="memoryTarget">The memory appender to wrap.</param>
    private sealed class MemoryTargetWrapper(log4net.Appender.MemoryAppender memoryTarget) : IMockLogTarget
    {
        /// <summary>Mappings of log4net levels to equivalent Splat log levels.</summary>
        private static readonly Dictionary<Level, LogLevel> _log4Net2Splat = new()
        {
            { Level.Debug, LogLevel.Debug },
            { Level.Info, LogLevel.Info },
            { Level.Warn, LogLevel.Warn },
            { Level.Error, LogLevel.Error },
            { Level.Fatal, LogLevel.Fatal },
        };

        /// <inheritdoc/>
        public ICollection<(LogLevel LogLevel, string Message)> Logs => BuildLogs();

        /// <summary>Gets the underlying log4net memory appender.</summary>
        private log4net.Appender.MemoryAppender MemoryTarget { get; } = memoryTarget;

        /// <summary>Flushes the appender and projects its captured events into Splat log entries.</summary>
        /// <returns>The captured log entries.</returns>
        private List<(LogLevel LogLevel, string Message)> BuildLogs()
        {
            _ = MemoryTarget.Flush(0);
            return MemoryTarget.GetEvents().Select(static x =>
            {
#if NET8_0_OR_GREATER
                var currentLevel = _log4Net2Splat.GetValueOrDefault(x.Level ?? Level.Debug, LogLevel.Debug);
#else
                var levelKey = x.Level ?? Level.Debug;
                var currentLevel = _log4Net2Splat.ContainsKey(levelKey) ? _log4Net2Splat[levelKey] : LogLevel.Debug;
#endif

                return x.ExceptionObject switch
                {
                    not null => (currentLevel, $"{x.MessageObject} {x.ExceptionObject}"),
                    _ => (currentLevel, x.MessageObject?.ToString() ?? string.Empty)
                };
            }).ToList();
        }
    }
}
