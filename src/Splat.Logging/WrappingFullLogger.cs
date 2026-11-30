// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace Splat;

/// <summary>
/// Provides a logger implementation that wraps an existing <see cref="ILogger"/> and exposes the full logging API
/// defined by <see cref="IFullLogger"/>. Supports logging messages at various severity levels with formatting and
/// exception support.
/// </summary>
/// <remarks>This class delegates all logging operations to the wrapped <see cref="ILogger"/> instance, adding
/// convenience overloads and formatting capabilities as defined by <see cref="IFullLogger"/>. It enables
/// allocation-free logging patterns and supports structured and formatted messages. Thread safety and performance
/// characteristics depend on the underlying <see cref="ILogger"/> implementation.</remarks>
[System.Diagnostics.DebuggerDisplay("WrappingFullLogger: {_inner}")]
public partial class WrappingFullLogger : AllocationFreeLoggerBase, IFullLogger
{
    /// <summary>Text substituted for a <see langword="null"/> argument when formatting a message.</summary>
    private const string NullText = "(null)";

#if NET8_0_OR_GREATER
    /// <summary>Cached composite format used to emit a single value without reparsing the format string on every call.</summary>
    private static readonly System.Text.CompositeFormat _singleValueFormat = System.Text.CompositeFormat.Parse("{0}");
#endif

    /// <summary>The underlying logger that formatted messages are forwarded to.</summary>
    private readonly ILogger _inner;

    /// <summary>Initializes a new instance of the <see cref="WrappingFullLogger"/> class.</summary>
    /// <param name="inner">The <see cref="ILogger"/> to wrap in this class.</param>
    public WrappingFullLogger(ILogger inner)
        : base(inner)
    {
        ArgumentExceptionHelper.ThrowIfNull(inner);
        _inner = inner;
    }

    /// <inheritdoc />
    public void Debug<T>(T value)
    {
        if (!IsDebugEnabled || value is null)
        {
            return;
        }

        _inner.Write(value.ToString() ?? NullText, LogLevel.Debug);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Debug<T>(IFormatProvider formatProvider, T value) =>
#if NET8_0_OR_GREATER
        _inner.Write(string.Format(formatProvider, _singleValueFormat, value), LogLevel.Debug);
#else
        _inner.Write(string.Format(formatProvider, "{0}", value), LogLevel.Debug);
#endif

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Debug(Exception exception, string? message) => _inner.Write(exception, message ?? NullText, LogLevel.Debug);

    /// <inheritdoc />
    public void Debug(IFormatProvider formatProvider, string message, params object[] args)
    {
        var result = InvokeStringFormat(formatProvider, message, args);

        _inner.Write(result, LogLevel.Debug);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Debug(string? message) => _inner.Write(message ?? NullText, LogLevel.Debug);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Debug<T>(string? message) => _inner.Write(message ?? NullText, typeof(T), LogLevel.Debug);

    /// <inheritdoc />
    public void Debug(string message, params object[] args)
    {
        var result = InvokeStringFormat(CultureInfo.InvariantCulture, message, args);
        _inner.Write(result, LogLevel.Debug);
    }

    /// <inheritdoc />
    public void Debug<T>(string message, params object[] args)
    {
        var result = InvokeStringFormat(CultureInfo.InvariantCulture, message, args);
        _inner.Write(result, typeof(T), LogLevel.Debug);
    }

    /// <inheritdoc />
    public void Debug(Func<string> function)
    {
        ArgumentExceptionHelper.ThrowIfNull(function);

        if (!IsDebugEnabled)
        {
            return;
        }

        _inner.Write(function.Invoke(), LogLevel.Debug);
    }

    /// <inheritdoc />
    public void Debug<T>(Func<string> function)
    {
        ArgumentExceptionHelper.ThrowIfNull(function);

        if (!IsDebugEnabled)
        {
            return;
        }

        _inner.Write(function.Invoke(), typeof(T), LogLevel.Debug);
    }

    /// <inheritdoc />
    public void Debug(Exception exception, Func<string> function)
    {
        ArgumentExceptionHelper.ThrowIfNull(function);

        if (!IsDebugEnabled)
        {
            return;
        }

        _inner.Write(exception, function.Invoke(), LogLevel.Debug);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void DebugException(string? message, Exception exception) => _inner.Write(exception, $"{message}: {exception}", LogLevel.Debug);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void DebugException(Func<string> function, Exception exception) =>
        WriteException(LogLevel.Debug, function, exception);

    /// <inheritdoc />
    public void Info<T>(T value)
    {
        if (!IsInfoEnabled || value is null)
        {
            return;
        }

        _inner.Write(value.ToString() ?? NullText, LogLevel.Info);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Info<T>(IFormatProvider formatProvider, T value) =>
#if NET8_0_OR_GREATER
        _inner.Write(string.Format(formatProvider, _singleValueFormat, value), LogLevel.Info);
#else
        _inner.Write(string.Format(formatProvider, "{0}", value), LogLevel.Info);
#endif

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Info(Exception exception, string? message) => _inner.Write(exception, message ?? NullText, LogLevel.Info);

    /// <inheritdoc />
    public void Info(IFormatProvider formatProvider, string message, params object[] args)
    {
        var result = InvokeStringFormat(formatProvider, message, args);
        _inner.Write(result, LogLevel.Info);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Info(string? message) => _inner.Write(message ?? NullText, LogLevel.Info);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Info<T>(string? message) => _inner.Write(message ?? NullText, typeof(T), LogLevel.Info);

    /// <inheritdoc />
    public void Info(string message, params object[] args)
    {
        var result = InvokeStringFormat(CultureInfo.InvariantCulture, message, args);
        _inner.Write(result, LogLevel.Info);
    }

    /// <inheritdoc />
    public void Info<T>(string message, params object[] args)
    {
        var result = InvokeStringFormat(CultureInfo.InvariantCulture, message, args);
        _inner.Write(result, typeof(T), LogLevel.Info);
    }

    /// <inheritdoc />
    public void Info(Func<string> function)
    {
        ArgumentExceptionHelper.ThrowIfNull(function);

        if (!IsInfoEnabled)
        {
            return;
        }

        _inner.Write(function.Invoke(), LogLevel.Info);
    }

    /// <inheritdoc />
    public void Info<T>(Func<string> function)
    {
        ArgumentExceptionHelper.ThrowIfNull(function);

        if (!IsInfoEnabled)
        {
            return;
        }

        _inner.Write(function.Invoke(), typeof(T), LogLevel.Info);
    }

    /// <inheritdoc />
    public void Info(Exception exception, Func<string> function)
    {
        ArgumentExceptionHelper.ThrowIfNull(function);

        if (!IsInfoEnabled)
        {
            return;
        }

        _inner.Write(exception, function.Invoke(), LogLevel.Info);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InfoException(string? message, Exception exception) => _inner.Write(exception, $"{message}: {exception}", LogLevel.Info);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InfoException(Func<string> function, Exception exception) =>
        WriteException(LogLevel.Info, function, exception);

    /// <inheritdoc />
    public void Warn<T>(T value)
    {
        if (!IsWarnEnabled || value is null)
        {
            return;
        }

        _inner.Write(value.ToString() ?? NullText, LogLevel.Warn);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Warn<T>(IFormatProvider formatProvider, T value) =>
#if NET8_0_OR_GREATER
        _inner.Write(string.Format(formatProvider, _singleValueFormat, value), LogLevel.Warn);
#else
        _inner.Write(string.Format(formatProvider, "{0}", value), LogLevel.Warn);
#endif

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Warn(Exception exception, string? message) => _inner.Write(exception, message ?? NullText, LogLevel.Warn);

    /// <inheritdoc />
    public void Warn(IFormatProvider formatProvider, string message, params object[] args)
    {
        var result = InvokeStringFormat(formatProvider, message, args);
        _inner.Write(result, LogLevel.Warn);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Warn(string? message) => _inner.Write(message ?? NullText, LogLevel.Warn);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Warn<T>(string? message) => _inner.Write(message ?? NullText, typeof(T), LogLevel.Warn);

    /// <inheritdoc />
    public void Warn(string message, params object[] args)
    {
        var result = InvokeStringFormat(CultureInfo.InvariantCulture, message, args);
        _inner.Write(result, LogLevel.Warn);
    }

    /// <inheritdoc />
    public void Warn<T>(string message, params object[] args)
    {
        var result = InvokeStringFormat(CultureInfo.InvariantCulture, message, args);
        _inner.Write(result, typeof(T), LogLevel.Warn);
    }

    /// <inheritdoc />
    public void Warn(Func<string> function)
    {
        ArgumentExceptionHelper.ThrowIfNull(function);

        if (!IsWarnEnabled)
        {
            return;
        }

        _inner.Write(function.Invoke(), LogLevel.Warn);
    }

    /// <inheritdoc />
    public void Warn<T>(Func<string> function)
    {
        ArgumentExceptionHelper.ThrowIfNull(function);

        if (!IsWarnEnabled)
        {
            return;
        }

        _inner.Write(function.Invoke(), typeof(T), LogLevel.Warn);
    }

    /// <inheritdoc />
    public void Warn(Exception exception, Func<string> function)
    {
        ArgumentExceptionHelper.ThrowIfNull(function);

        if (!IsWarnEnabled)
        {
            return;
        }

        _inner.Write(exception, function.Invoke(), LogLevel.Warn);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WarnException(string? message, Exception exception) => _inner.Write(exception, $"{message}: {exception}", LogLevel.Warn);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WarnException(Func<string> function, Exception exception) =>
        WriteException(LogLevel.Warn, function, exception);

    /// <inheritdoc />
    public void Error<T>(T value)
    {
        if (!IsErrorEnabled || value is null)
        {
            return;
        }

        _inner.Write(value.ToString() ?? NullText, LogLevel.Error);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Error<T>(IFormatProvider formatProvider, T value) =>
#if NET8_0_OR_GREATER
        _inner.Write(string.Format(formatProvider, _singleValueFormat, value), LogLevel.Error);
#else
        _inner.Write(string.Format(formatProvider, "{0}", value), LogLevel.Error);
#endif

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Error(Exception exception, string? message) => _inner.Write(exception, message ?? NullText, LogLevel.Error);

    /// <inheritdoc />
    public void Error(IFormatProvider formatProvider, string message, params object[] args)
    {
        var result = InvokeStringFormat(formatProvider, message, args);
        _inner.Write(result, LogLevel.Error);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Error(string? message) => _inner.Write(message ?? NullText, LogLevel.Error);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Error<T>(string? message) => _inner.Write(message ?? NullText, typeof(T), LogLevel.Error);

    /// <inheritdoc />
    public void Error(string message, params object[] args)
    {
        var result = InvokeStringFormat(CultureInfo.InvariantCulture, message, args);
        _inner.Write(result, LogLevel.Error);
    }

    /// <inheritdoc />
    public void Error<T>(string message, params object[] args)
    {
        var result = InvokeStringFormat(CultureInfo.InvariantCulture, message, args);
        _inner.Write(result, typeof(T), LogLevel.Error);
    }

    /// <inheritdoc />
    public void Error(Func<string> function)
    {
        ArgumentExceptionHelper.ThrowIfNull(function);

        if (!IsErrorEnabled)
        {
            return;
        }

        _inner.Write(function.Invoke(), LogLevel.Error);
    }

    /// <inheritdoc />
    public void Error<T>(Func<string> function)
    {
        ArgumentExceptionHelper.ThrowIfNull(function);

        if (!IsErrorEnabled)
        {
            return;
        }

        _inner.Write(function.Invoke(), typeof(T), LogLevel.Error);
    }

    /// <inheritdoc />
    public void Error(Exception exception, Func<string> function)
    {
        ArgumentExceptionHelper.ThrowIfNull(function);

        if (!IsErrorEnabled)
        {
            return;
        }

        _inner.Write(exception, function.Invoke(), LogLevel.Error);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ErrorException(string? message, Exception exception) => _inner.Write(exception, $"{message}: {exception}", LogLevel.Error);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ErrorException(Func<string> function, Exception exception) =>
        WriteException(LogLevel.Error, function, exception);

    /// <inheritdoc />
    public void Fatal<T>(T value)
    {
        if (!IsFatalEnabled || value is null)
        {
            return;
        }

        _inner.Write(value.ToString() ?? NullText, LogLevel.Fatal);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal<T>(IFormatProvider formatProvider, T value) =>
#if NET8_0_OR_GREATER
        _inner.Write(string.Format(formatProvider, _singleValueFormat, value), LogLevel.Fatal);
#else
        _inner.Write(string.Format(formatProvider, "{0}", value), LogLevel.Fatal);
#endif

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal(Exception exception, string? message) => _inner.Write(exception, message ?? NullText, LogLevel.Fatal);

    /// <inheritdoc />
    public void Fatal(IFormatProvider formatProvider, string message, params object[] args)
    {
        var result = InvokeStringFormat(formatProvider, message, args);
        _inner.Write(result, LogLevel.Fatal);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal(string? message) => _inner.Write(message ?? NullText, LogLevel.Fatal);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal<T>(string? message) => _inner.Write(message ?? NullText, typeof(T), LogLevel.Fatal);

    /// <inheritdoc />
    public void Fatal(string message, params object[] args)
    {
        var result = InvokeStringFormat(CultureInfo.InvariantCulture, message, args);
        _inner.Write(result, LogLevel.Fatal);
    }

    /// <inheritdoc />
    public void Fatal<T>(string message, params object[] args)
    {
        var result = InvokeStringFormat(CultureInfo.InvariantCulture, message, args);
        _inner.Write(result, typeof(T), LogLevel.Fatal);
    }

    /// <inheritdoc />
    public void Fatal(Func<string> function)
    {
        ArgumentExceptionHelper.ThrowIfNull(function);

        if (!IsFatalEnabled)
        {
            return;
        }

        _inner.Write(function.Invoke(), LogLevel.Fatal);
    }

    /// <inheritdoc />
    public void Fatal<T>(Func<string> function)
    {
        ArgumentExceptionHelper.ThrowIfNull(function);

        if (!IsFatalEnabled)
        {
            return;
        }

        _inner.Write(function.Invoke(), typeof(T), LogLevel.Fatal);
    }

    /// <inheritdoc />
    public void Fatal(Exception exception, Func<string> function)
    {
        ArgumentExceptionHelper.ThrowIfNull(function);

        if (!IsFatalEnabled)
        {
            return;
        }

        _inner.Write(exception, function.Invoke(), LogLevel.Fatal);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void FatalException(string? message, Exception exception) => _inner.Write(exception, $"{message}: {exception}", LogLevel.Fatal);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void FatalException(Func<string> function, Exception exception) =>
        WriteException(LogLevel.Fatal, function, exception);

    /// <summary>Formats a message with the supplied arguments using the given format provider.</summary>
    /// <param name="formatProvider">The format provider used to format the message.</param>
    /// <param name="message">The composite format string.</param>
    /// <param name="args">The arguments to substitute into the format string.</param>
    /// <returns>The formatted message.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string InvokeStringFormat(IFormatProvider formatProvider, string message, object[] args) => string.Format(formatProvider, message, args);

    /// <summary>Writes the message the function builds, followed by the exception, when <paramref name="level"/> is enabled.</summary>
    /// <param name="level">The level the message is written at.</param>
    /// <param name="function">Builds the message; it only runs when the level is enabled.</param>
    /// <param name="exception">The exception to write with the message.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="function"/> is <see langword="null"/>.</exception>
    private void WriteException(LogLevel level, Func<string> function, Exception exception)
    {
        ArgumentExceptionHelper.ThrowIfNull(function);

        if (Level > level)
        {
            return;
        }

        _inner.Write(exception, $"{function.Invoke()}: {exception}", level);
    }
}
