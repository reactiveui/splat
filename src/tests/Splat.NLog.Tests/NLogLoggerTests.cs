// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using NLog;
using NLog.Config;
using NLog.Targets;

using Splat.NLog;
using Splat.Tests.Mocks;

namespace Splat.Tests.Logging;

/// <summary>Tests that verify the <see cref="NLogLogger"/> class.</summary>
[InheritsTests]
public class NLogLoggerTests : FullLoggerTestBase
{
    /// <inheritdoc/>
    protected override (IFullLogger Logger, IMockLogTarget MockTarget) GetLogger(LogLevel minimumLogLevel)
    {
        var configuration = new LoggingConfiguration();

        var errorTarget = new MemoryTargetWrapper { Layout = "${message} ${exception:format=tostring}", };

        configuration.AddTarget(errorTarget);
        var errorLoggingRule = new LoggingRule("*", MapSplat2NLog(minimumLogLevel), errorTarget);
        configuration.LoggingRules.Add(errorLoggingRule);

        LogManager.Configuration = configuration;

        return (new NLogLogger(LogManager.GetCurrentClassLogger()), errorTarget);
    }

    /// <summary>Mappings of Splat log levels to equivalent NLog log levels.</summary>
    /// <param name="key">The key to map.</param>
    /// <returns>The mapped value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the key has no mapping.</exception>
    private static global::NLog.LogLevel MapSplat2NLog(LogLevel key)
    {
        if (key == LogLevel.Debug)
        {
            return global::NLog.LogLevel.Debug;
        }

        if (key == LogLevel.Error)
        {
            return global::NLog.LogLevel.Error;
        }

        if (key == LogLevel.Warn)
        {
            return global::NLog.LogLevel.Warn;
        }

        if (key == LogLevel.Fatal)
        {
            return global::NLog.LogLevel.Fatal;
        }

        if (key == LogLevel.Info)
        {
            return global::NLog.LogLevel.Info;
        }

        throw new ArgumentOutOfRangeException(nameof(key));
    }

    /// <summary>An NLog target that captures rendered log events for assertions.</summary>
    private sealed class MemoryTargetWrapper : TargetWithLayout, IMockLogTarget
    {
        /// <summary>The captured log entries.</summary>
        private readonly List<(LogLevel LogLevel, string Message)> _logs = [];

        /// <summary>Initializes a new instance of the <see cref="MemoryTargetWrapper"/> class.</summary>
        public MemoryTargetWrapper() => Name = "test wrapper";

        /// <inheritdoc/>
        public ICollection<(LogLevel LogLevel, string Message)> Logs => _logs;

        /// <summary>Renders the logging event message and adds it to the internal ArrayList of log messages.</summary>
        /// <param name="logEvent">The logging event.</param>
        protected override void Write(LogEventInfo logEvent) => _logs.Add((MapNlog2Splat(logEvent.Level), RenderLogEvent(Layout, logEvent)));

        /// <summary>Mappings of NLog log levels to equivalent Splat log levels.</summary>
        /// <param name="key">The key to map.</param>
        /// <returns>The mapped value.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the key has no mapping.</exception>
        private static LogLevel MapNlog2Splat(global::NLog.LogLevel key)
        {
            if (Equals(key, global::NLog.LogLevel.Debug))
            {
                return LogLevel.Debug;
            }

            if (Equals(key, global::NLog.LogLevel.Error))
            {
                return LogLevel.Error;
            }

            if (Equals(key, global::NLog.LogLevel.Warn))
            {
                return LogLevel.Warn;
            }

            if (Equals(key, global::NLog.LogLevel.Fatal))
            {
                return LogLevel.Fatal;
            }

            if (Equals(key, global::NLog.LogLevel.Info))
            {
                return LogLevel.Info;
            }

            throw new ArgumentOutOfRangeException(nameof(key));
        }
    }
}
