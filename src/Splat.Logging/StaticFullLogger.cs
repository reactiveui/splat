// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Splat;

/// <summary>Provides a sealed implementation of <see cref="IStaticFullLogger"/> that wraps an <see cref="IFullLogger"/> instance for static logging scenarios.</summary>
/// <remarks>This class enables static-style logging by delegating all logging operations to the provided <see
/// cref="IFullLogger"/> instance. It is typically used to facilitate logging in static contexts where dependency
/// injection is not available. All log messages are automatically suffixed with the caller member name to aid in
/// tracing log origins.</remarks>
[System.Diagnostics.DebuggerDisplay("StaticFullLogger: {Level}")]
public sealed partial class StaticFullLogger : IStaticFullLogger
{
    /// <summary>The wrapped logger that log calls are forwarded to.</summary>
    private readonly IFullLogger _fullLogger;

    /// <summary>Initializes a new instance of the <see cref="StaticFullLogger"/> class.</summary>
    /// <param name="fullLogger">The <see cref="IFullLogger"/> to wrap in this class.</param>
    public StaticFullLogger(IFullLogger fullLogger)
    {
        ArgumentExceptionHelper.ThrowIfNull(fullLogger);
        _fullLogger = fullLogger;
    }

    /// <inheritdoc/>
    public LogLevel Level => _fullLogger.Level;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Debug(Exception exception, string? message, [CallerMemberName] string? callerMemberName = null) => _fullLogger.Debug(exception, GetSuffixedCallerData(message, callerMemberName));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Debug(string? message, [CallerMemberName] string? callerMemberName = null) => _fullLogger.Debug(GetSuffixedCallerData(message, callerMemberName));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Debug<T>(string? message, [CallerMemberName] string? callerMemberName = null) => _fullLogger.Debug<T>(GetSuffixedCallerData(message, callerMemberName));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Info(Exception exception, string? message, [CallerMemberName] string? callerMemberName = null) => _fullLogger.Info(exception, GetSuffixedCallerData(message, callerMemberName));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Info(string? message, [CallerMemberName] string? callerMemberName = null) => _fullLogger.Info(GetSuffixedCallerData(message, callerMemberName));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Info<T>(string? message, [CallerMemberName] string? callerMemberName = null) => _fullLogger.Info<T>(GetSuffixedCallerData(message, callerMemberName));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Warn(Exception exception, string? message, [CallerMemberName] string? callerMemberName = null) => _fullLogger.Warn(exception, GetSuffixedCallerData(message, callerMemberName));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Warn(string? message, [CallerMemberName] string? callerMemberName = null) => _fullLogger.Warn(GetSuffixedCallerData(message, callerMemberName));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Warn<T>(string? message, [CallerMemberName] string? callerMemberName = null) => _fullLogger.Warn<T>(GetSuffixedCallerData(message, callerMemberName));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Error(Exception exception, string? message, [CallerMemberName] string? callerMemberName = null) => _fullLogger.Error(exception, GetSuffixedCallerData(message, callerMemberName));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Error(string? message, [CallerMemberName] string? callerMemberName = null) => _fullLogger.Error(GetSuffixedCallerData(message, callerMemberName));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Error<T>(string? message, [CallerMemberName] string? callerMemberName = null) => _fullLogger.Error<T>(GetSuffixedCallerData(message, callerMemberName));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal(Exception exception, string? message, [CallerMemberName] string? callerMemberName = null) => _fullLogger.Fatal(exception, GetSuffixedCallerData(message, callerMemberName));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal(string? message, [CallerMemberName] string? callerMemberName = null) => _fullLogger.Fatal(GetSuffixedCallerData(message, callerMemberName));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal<T>(string? message, [CallerMemberName] string? callerMemberName = null) => _fullLogger.Fatal<T>(GetSuffixedCallerData(message, callerMemberName));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Write(string? message, LogLevel logLevel, [CallerMemberName] string? callerMemberName = null) => _fullLogger.Write(GetSuffixedCallerData(message, callerMemberName), logLevel);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Write(Exception exception, string? message, LogLevel logLevel, [CallerMemberName] string? callerMemberName = null) =>
        _fullLogger.Write(exception, GetSuffixedCallerData(message, callerMemberName), logLevel);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Write([Localizable(false)] string? message, [Localizable(false)] Type type, LogLevel logLevel, [CallerMemberName] string? callerMemberName = null) =>
        _fullLogger.Write(GetSuffixedCallerData(message, callerMemberName), type, logLevel);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Write(Exception exception, [Localizable(false)] string? message, [Localizable(false)] Type type, LogLevel logLevel, [CallerMemberName] string? callerMemberName = null) =>
        _fullLogger.Write(exception, GetSuffixedCallerData(message, callerMemberName), type, logLevel);

    /// <summary>Appends the calling member name to a log message.</summary>
    /// <param name="message">The log message.</param>
    /// <param name="callerMemberName">The name of the calling member.</param>
    /// <returns>The message suffixed with the caller member name.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string GetSuffixedCallerData(string? message, string? callerMemberName) =>
        $"{message} ({callerMemberName})";
}
