// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !ANDROID

using Exceptionless;
using Exceptionless.Models;
using Exceptionless.Plugins;

using Splat.Common.Test;
using Splat.Exceptionless;
using Splat.Tests.Mocks;

namespace Splat.Tests.Logging.WrappingFullLoggers;

/// <summary>Unit tests for the Exceptionless Logger.</summary>
[InheritsTests]
public partial class ExceptionlessLoggerTests : FullLoggerTestBase
{
    /// <inheritdoc/>
    protected override (IFullLogger Logger, IMockLogTarget MockTarget) GetLogger(LogLevel minimumLogLevel)
    {
        var logTarget = new InMemoryExceptionlessLogTarget();

        var exceptionlessClient = new ExceptionlessClient();
        exceptionlessClient.Configuration.ApiKey = GeneratedApiKey.Create();

        var exceptionlessMinLogLevel = MapSplat2Exceptionless(minimumLogLevel);
        _ = exceptionlessClient.Configuration.UseInMemoryLogger(exceptionlessMinLogLevel);
        exceptionlessClient.Configuration.SetDefaultMinLogLevel(exceptionlessMinLogLevel);
        exceptionlessClient.Configuration.AddPlugin("Use Mock Log Target Interceptor", context => PluginAction(context, logTarget));
        var inner = new ExceptionlessSplatLogger(typeof(ExceptionlessLoggerTests), exceptionlessClient);
        return (new WrappingFullLogger(inner), logTarget);
    }

    /// <summary>Maps an Exceptionless log level to a Splat log level.</summary>
    /// <param name="logLevel">The Exceptionless log level.</param>
    /// <returns>The equivalent Splat log level.</returns>
    private static LogLevel GetSplatLogLevel(global::Exceptionless.Logging.LogLevel logLevel) => MapExceptionless2Splat(logLevel);

    /// <summary>Intercepts an Exceptionless event and records it in the mock log target.</summary>
    /// <param name="obj">The event plugin context.</param>
    /// <param name="logTarget">The in-memory log target to record the event in.</param>
    private static void PluginAction(EventPluginContext obj, InMemoryExceptionlessLogTarget logTarget)
    {
        obj.Cancel = true;
        if (!obj.Event.Type.Equals(Event.KnownTypes.Log, StringComparison.Ordinal))
        {
            return;
        }

        var level = obj.Event.Data.GetValueOrDefault(Event.KnownDataKeys.Level) as string;

        var logLevel = global::Exceptionless.Logging.LogLevel.FromString(RequiredValue.Of(level));

        var splatLogLevel = GetSplatLogLevel(logLevel);
        var exception = obj.ContextData.HasException() ? obj.ContextData.GetException() : null;

        var exceptionMessageSuffix = exception is not null ? $" {exception}" : string.Empty;
        (LogLevel LogLevel, string Message) tuple = (splatLogLevel, obj.Event.Message + exceptionMessageSuffix);
        logTarget.Logs.Add(tuple);
    }

    /// <summary>Maps each Exceptionless log level to the equivalent Splat <see cref="LogLevel"/>.</summary>
    /// <param name="key">The key to map.</param>
    /// <returns>The mapped value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the key has no mapping.</exception>
    private static LogLevel MapExceptionless2Splat(global::Exceptionless.Logging.LogLevel key)
    {
        if (Equals(key, global::Exceptionless.Logging.LogLevel.Debug))
        {
            return LogLevel.Debug;
        }

        if (Equals(key, global::Exceptionless.Logging.LogLevel.Info))
        {
            return LogLevel.Info;
        }

        if (Equals(key, global::Exceptionless.Logging.LogLevel.Warn))
        {
            return LogLevel.Warn;
        }

        if (Equals(key, global::Exceptionless.Logging.LogLevel.Error))
        {
            return LogLevel.Error;
        }

        if (Equals(key, global::Exceptionless.Logging.LogLevel.Fatal))
        {
            return LogLevel.Fatal;
        }

        throw new ArgumentOutOfRangeException(nameof(key));
    }

    /// <summary>Maps each Splat <see cref="LogLevel"/> to the equivalent Exceptionless log level.</summary>
    /// <param name="key">The key to map.</param>
    /// <returns>The mapped value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the key has no mapping.</exception>
    private static global::Exceptionless.Logging.LogLevel MapSplat2Exceptionless(LogLevel key)
    {
        if (key == LogLevel.Debug)
        {
            return global::Exceptionless.Logging.LogLevel.Debug;
        }

        if (key == LogLevel.Info)
        {
            return global::Exceptionless.Logging.LogLevel.Info;
        }

        if (key == LogLevel.Warn)
        {
            return global::Exceptionless.Logging.LogLevel.Warn;
        }

        if (key == LogLevel.Error)
        {
            return global::Exceptionless.Logging.LogLevel.Error;
        }

        if (key == LogLevel.Fatal)
        {
            return global::Exceptionless.Logging.LogLevel.Fatal;
        }

        throw new ArgumentOutOfRangeException(nameof(key));
    }

    /// <summary>An in-memory <see cref="IMockLogTarget"/> that captures Exceptionless log events.</summary>
    private sealed class InMemoryExceptionlessLogTarget : IMockLogTarget
    {
        /// <summary>Initializes a new instance of the <see cref="InMemoryExceptionlessLogTarget"/> class.</summary>
        public InMemoryExceptionlessLogTarget() => Logs = [];

        /// <inheritdoc />
        public ICollection<(LogLevel LogLevel, string Message)> Logs { get; }
    }
}
#endif
