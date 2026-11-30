// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Splat;

/// <summary>Further typed-argument overloads, one per argument count.</summary>
public abstract partial class AllocationFreeLoggerBase
{
    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Error<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7, TArgument8>(
        Exception exception,
        string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5,
        TArgument6 argument6,
        TArgument7 argument7,
        TArgument8 argument8) =>
        WriteFormatted(new(LogLevel.Error, messageFormat), exception, (argument1, argument2, argument3, argument4, argument5, argument6, argument7, argument8));

    /// <inheritdoc />
    public virtual void Error<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7, TArgument8, TArgument9>(
        [Localizable(false)] string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5,
        TArgument6 argument6,
        TArgument7 argument7,
        TArgument8 argument8,
        TArgument9 argument9) =>
        WriteFormatted(new(LogLevel.Error, messageFormat), (argument1, argument2, argument3, argument4, argument5, argument6, argument7, argument8, argument9));

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Error<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7, TArgument8, TArgument9>(
        Exception exception,
        string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5,
        TArgument6 argument6,
        TArgument7 argument7,
        TArgument8 argument8,
        TArgument9 argument9) =>
        WriteFormatted(new(LogLevel.Error, messageFormat), exception, (argument1, argument2, argument3, argument4, argument5, argument6, argument7, argument8, argument9));

    /// <inheritdoc />
    public virtual void Error<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7, TArgument8, TArgument9, TArgument10>(
        [Localizable(false)] string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5,
        TArgument6 argument6,
        TArgument7 argument7,
        TArgument8 argument8,
        TArgument9 argument9,
        TArgument10 argument10) =>
        WriteFormatted(new(LogLevel.Error, messageFormat), (argument1, argument2, argument3, argument4, argument5, argument6, argument7, argument8, argument9, argument10));

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Error<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7, TArgument8, TArgument9, TArgument10>(
        Exception exception,
        string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5,
        TArgument6 argument6,
        TArgument7 argument7,
        TArgument8 argument8,
        TArgument9 argument9,
        TArgument10 argument10) =>
        WriteFormatted(new(LogLevel.Error, messageFormat), exception, (argument1, argument2, argument3, argument4, argument5, argument6, argument7, argument8, argument9, argument10));

    /// <inheritdoc />
    public virtual void Fatal<TArgument>([Localizable(false)] string messageFormat, TArgument argument) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), argument);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal<TArgument>(Exception exception, string messageFormat, TArgument argument) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), exception, argument);

    /// <inheritdoc />
    public virtual void Fatal<TArgument1, TArgument2>([Localizable(false)] string messageFormat, TArgument1 argument1, TArgument2 argument2) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), (argument1, argument2));

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal<TArgument1, TArgument2>(
        Exception exception,
        string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), exception, (argument1, argument2));

    /// <inheritdoc />
    public virtual void Fatal<TArgument1, TArgument2, TArgument3>(
        [Localizable(false)] string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), (argument1, argument2, argument3));

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal<TArgument1, TArgument2, TArgument3>(
        Exception exception,
        string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), exception, (argument1, argument2, argument3));

    /// <inheritdoc />
    public virtual void Fatal<TArgument1, TArgument2, TArgument3, TArgument4>(
        [Localizable(false)] string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), (argument1, argument2, argument3, argument4));

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal<TArgument1, TArgument2, TArgument3, TArgument4>(
        Exception exception,
        string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), exception, (argument1, argument2, argument3, argument4));

    /// <inheritdoc />
    public virtual void Fatal<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5>(
        [Localizable(false)] string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), (argument1, argument2, argument3, argument4, argument5));

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5>(
        Exception exception,
        string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), exception, (argument1, argument2, argument3, argument4, argument5));

    /// <inheritdoc />
    public virtual void Fatal<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6>(
        [Localizable(false)] string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5,
        TArgument6 argument6) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), (argument1, argument2, argument3, argument4, argument5, argument6));

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6>(
        Exception exception,
        string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5,
        TArgument6 argument6) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), exception, (argument1, argument2, argument3, argument4, argument5, argument6));

    /// <inheritdoc />
    public virtual void Fatal<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7>(
        [Localizable(false)] string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5,
        TArgument6 argument6,
        TArgument7 argument7) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), (argument1, argument2, argument3, argument4, argument5, argument6, argument7));

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7>(
        Exception exception,
        string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5,
        TArgument6 argument6,
        TArgument7 argument7) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), exception, (argument1, argument2, argument3, argument4, argument5, argument6, argument7));

    /// <inheritdoc />
    public virtual void Fatal<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7, TArgument8>(
        [Localizable(false)] string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5,
        TArgument6 argument6,
        TArgument7 argument7,
        TArgument8 argument8) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), (argument1, argument2, argument3, argument4, argument5, argument6, argument7, argument8));

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7, TArgument8>(
        Exception exception,
        string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5,
        TArgument6 argument6,
        TArgument7 argument7,
        TArgument8 argument8) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), exception, (argument1, argument2, argument3, argument4, argument5, argument6, argument7, argument8));

    /// <inheritdoc />
    public virtual void Fatal<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7, TArgument8, TArgument9>(
        [Localizable(false)] string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5,
        TArgument6 argument6,
        TArgument7 argument7,
        TArgument8 argument8,
        TArgument9 argument9) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), (argument1, argument2, argument3, argument4, argument5, argument6, argument7, argument8, argument9));

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7, TArgument8, TArgument9>(
        Exception exception,
        string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5,
        TArgument6 argument6,
        TArgument7 argument7,
        TArgument8 argument8,
        TArgument9 argument9) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), exception, (argument1, argument2, argument3, argument4, argument5, argument6, argument7, argument8, argument9));

    /// <inheritdoc />
    public virtual void Fatal<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7, TArgument8, TArgument9, TArgument10>(
        [Localizable(false)] string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5,
        TArgument6 argument6,
        TArgument7 argument7,
        TArgument8 argument8,
        TArgument9 argument9,
        TArgument10 argument10) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), (argument1, argument2, argument3, argument4, argument5, argument6, argument7, argument8, argument9, argument10));

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fatal<
        TArgument1,
        TArgument2,
        TArgument3,
        TArgument4,
        TArgument5,
        TArgument6,
        TArgument7,
        TArgument8,
        TArgument9,
        TArgument10>(
        Exception exception,
        string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5,
        TArgument6 argument6,
        TArgument7 argument7,
        TArgument8 argument8,
        TArgument9 argument9,
        TArgument10 argument10) =>
        WriteFormatted(new(LogLevel.Fatal, messageFormat), exception, (argument1, argument2, argument3, argument4, argument5, argument6, argument7, argument8, argument9, argument10));

    /// <inheritdoc />
    public virtual void Info<TArgument>([Localizable(false)] string messageFormat, TArgument argument) =>
        WriteFormatted(new(LogLevel.Info, messageFormat), argument);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Info<TArgument>(Exception exception, string messageFormat, TArgument argument) =>
        WriteFormatted(new(LogLevel.Info, messageFormat), exception, argument);

    /// <inheritdoc />
    public virtual void Info<TArgument1, TArgument2>([Localizable(false)] string messageFormat, TArgument1 argument1, TArgument2 argument2) =>
        WriteFormatted(new(LogLevel.Info, messageFormat), (argument1, argument2));

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Info<TArgument1, TArgument2>(
        Exception exception,
        string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2) =>
        WriteFormatted(new(LogLevel.Info, messageFormat), exception, (argument1, argument2));

    /// <inheritdoc />
    public virtual void Info<TArgument1, TArgument2, TArgument3>(
        [Localizable(false)] string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3) =>
        WriteFormatted(new(LogLevel.Info, messageFormat), (argument1, argument2, argument3));

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Info<TArgument1, TArgument2, TArgument3>(
        Exception exception,
        string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3) =>
        WriteFormatted(new(LogLevel.Info, messageFormat), exception, (argument1, argument2, argument3));

    /// <inheritdoc />
    public virtual void Info<TArgument1, TArgument2, TArgument3, TArgument4>(
        [Localizable(false)] string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4) =>
        WriteFormatted(new(LogLevel.Info, messageFormat), (argument1, argument2, argument3, argument4));

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Info<TArgument1, TArgument2, TArgument3, TArgument4>(
        Exception exception,
        string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4) =>
        WriteFormatted(new(LogLevel.Info, messageFormat), exception, (argument1, argument2, argument3, argument4));

    /// <inheritdoc />
    public virtual void Info<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5>(
        [Localizable(false)] string messageFormat,
        TArgument1 argument1,
        TArgument2 argument2,
        TArgument3 argument3,
        TArgument4 argument4,
        TArgument5 argument5) =>
        WriteFormatted(new(LogLevel.Info, messageFormat), (argument1, argument2, argument3, argument4, argument5));
}
