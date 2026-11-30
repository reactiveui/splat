// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.CompilerServices;

using Exceptionless;

namespace Splat.Exceptionless;

/// <summary>
/// Provides an implementation of the ILogger interface that writes log messages to Exceptionless using the specified
/// source type and client configuration.
/// </summary>
/// <remarks>This logger maps Splat log levels to Exceptionless log levels and respects the current Exceptionless
/// configuration for log filtering. The effective log level is determined from the Exceptionless client settings and is
/// updated automatically when the configuration changes. Instances of this logger are typically created per source type
/// to provide contextual logging.</remarks>
[DebuggerDisplay("Name={_sourceType} Level={Level}")]
public sealed class ExceptionlessSplatLogger : ILogger
{
    /// <summary>Mapping pairs from Splat <see cref="LogLevel"/> to the equivalent Exceptionless log level.</summary>
    private static readonly KeyValuePair<LogLevel, global::Exceptionless.Logging.LogLevel>[] _mappings =
    [
        new(LogLevel.Debug, global::Exceptionless.Logging.LogLevel.Debug),
        new(LogLevel.Info, global::Exceptionless.Logging.LogLevel.Info),
        new(LogLevel.Warn, global::Exceptionless.Logging.LogLevel.Warn),
        new(LogLevel.Error, global::Exceptionless.Logging.LogLevel.Error),
        new(LogLevel.Fatal, global::Exceptionless.Logging.LogLevel.Fatal)];

    /// <summary>Immutable lookup built from <see cref="_mappings"/> for translating log levels.</summary>
    private static readonly ImmutableDictionary<LogLevel, global::Exceptionless.Logging.LogLevel> _mappingsDictionary = _mappings.ToImmutableDictionary();

    /// <summary>Name of the source type this logger was created for; used as the log source.</summary>
    private readonly string _sourceType;

    /// <summary>The Exceptionless client that log events are submitted to.</summary>
    private readonly ExceptionlessClient _exceptionlessClient;

    /// <summary>Initializes a new instance of the <see cref="ExceptionlessSplatLogger"/> class.</summary>
    /// <param name="sourceType">The type that this logger will represent.</param>
    /// <param name="exceptionlessClient">The Exceptionless client instance to use.</param>
    public ExceptionlessSplatLogger(
        Type sourceType,
        ExceptionlessClient exceptionlessClient)
    {
        ArgumentExceptionHelper.ThrowIfNull(sourceType);

        ArgumentGuard.ThrowIfNullWithMessage(sourceType.FullName, "Cannot find the source type name");
        _sourceType = sourceType.FullName!;
        ArgumentExceptionHelper.ThrowIfNull(exceptionlessClient);
        _exceptionlessClient = exceptionlessClient;
        _exceptionlessClient.Configuration.Changed += OnInnerLoggerReconfigured;
        SetLogLevel();
    }

    /// <inheritdoc />
    public LogLevel Level { get; private set; }

    /// <inheritdoc />
    public void Write(string message, LogLevel logLevel)
    {
        if ((int)logLevel < (int)Level)
        {
            return;
        }

        CreateLog(message, _mappingsDictionary[logLevel]);
    }

    /// <inheritdoc />
    public void Write(Exception exception, string message, LogLevel logLevel)
    {
        if ((int)logLevel < (int)Level)
        {
            return;
        }

        CreateLog(exception, message, _mappingsDictionary[logLevel]);
    }

    /// <inheritdoc />
    public void Write(string message, Type type, LogLevel logLevel)
    {
        ArgumentExceptionHelper.ThrowIfNull(type);

        if ((int)logLevel < (int)Level)
        {
            return;
        }

        CreateLog(type.FullName ?? "(unknown)", message, _mappingsDictionary[logLevel]);
    }

    /// <inheritdoc />
    public void Write(Exception exception, string message, Type type, LogLevel logLevel)
    {
        ArgumentExceptionHelper.ThrowIfNull(type);

        if ((int)logLevel < (int)Level)
        {
            return;
        }

        CreateLog(exception, type.FullName ?? "(unknown)", message, _mappingsDictionary[logLevel]);
    }

    /// <summary>Submits a log entry for the logger's source type.</summary>
    /// <param name="message">The log message to submit.</param>
    /// <param name="level">The Exceptionless log level to submit the message at.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void CreateLog(string message, global::Exceptionless.Logging.LogLevel level) => CreateLog(_sourceType, message, level);

    /// <summary>Submits a log entry for the specified source type.</summary>
    /// <param name="type">The source type name to associate with the log entry.</param>
    /// <param name="message">The log message to submit.</param>
    /// <param name="level">The Exceptionless log level to submit the message at.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void CreateLog(string type, string message, global::Exceptionless.Logging.LogLevel level) =>
        _exceptionlessClient.SubmitLog(type, message, level);

    /// <summary>Submits a log entry with an associated exception for the logger's source type.</summary>
    /// <param name="exception">The exception to attach to the log entry.</param>
    /// <param name="message">The log message to submit.</param>
    /// <param name="level">The Exceptionless log level to submit the message at.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void CreateLog(Exception exception, string message, global::Exceptionless.Logging.LogLevel level) => CreateLog(exception, _sourceType, message, level);

    /// <summary>Submits a log entry with an associated exception for the specified source type.</summary>
    /// <param name="exception">The exception to attach to the log entry.</param>
    /// <param name="type">The source type name to associate with the log entry.</param>
    /// <param name="message">The log message to submit.</param>
    /// <param name="level">The Exceptionless log level to submit the message at.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void CreateLog(Exception exception, string type, string message, global::Exceptionless.Logging.LogLevel level) =>
        _exceptionlessClient.CreateLog(
            type,
            message,
            level)
            .SetException(exception)
            .Submit();

    /// <summary>Determines the current effective log level based on Exceptionless configuration.</summary>
    /// <remarks>
    /// This optimization avoids re-evaluating the log level on each Write method call.
    /// </remarks>
    private void SetLogLevel()
    {
        if (_exceptionlessClient.Configuration.Settings.TryGetValue("@@log:*", out var logLevel))
        {
            var l = global::Exceptionless.Logging.LogLevel.FromString(logLevel);
            foreach (var mapping in _mappingsDictionary)
            {
                if (mapping.Value != l)
                {
                    continue;
                }

                Level = mapping.Key;
                break;
            }
        }
        else
        {
            // Default to Debug if no configuration is found
            Level = LogLevel.Debug;
        }
    }

    /// <summary>Handles the Exceptionless configuration changed event by recalculating the effective log level.</summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The event data.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnInnerLoggerReconfigured(object? sender, EventArgs e) => SetLogLevel();
}
