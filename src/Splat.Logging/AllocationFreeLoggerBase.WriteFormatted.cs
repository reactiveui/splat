// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

namespace Splat;

/// <summary>The shared bodies of the typed-argument overloads: every level writes the same way, so each overload
/// passes its level and arguments to one of these helpers.</summary>
public abstract partial class AllocationFreeLoggerBase
{
    /// <summary>Writes the formatted message at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="argument">The argument to format.</param>
    private void WriteFormatted<TArgument1>(
        FormattedLogEntry entry,
        TArgument1 argument)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            string.Format(CultureInfo.InvariantCulture, entry.MessageFormat, argument),
            entry.Level);
    }

    /// <summary>Writes the formatted message and exception at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="exception">The exception to write with the message.</param>
    /// <param name="argument">The argument to format.</param>
    private void WriteFormatted<TArgument1>(
        FormattedLogEntry entry,
        Exception exception,
        TArgument1 argument)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            exception,
            string.Format(CultureInfo.InvariantCulture, entry.MessageFormat, argument),
            entry.Level);
    }

    /// <summary>Writes the formatted message at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2>(
        FormattedLogEntry entry,
        (TArgument1 Argument1,
            TArgument2 Argument2) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            string.Format(CultureInfo.InvariantCulture, entry.MessageFormat, arguments.Argument1, arguments.Argument2),
            entry.Level);
    }

    /// <summary>Writes the formatted message and exception at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="exception">The exception to write with the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2>(
        FormattedLogEntry entry,
        Exception exception,
        (TArgument1 Argument1,
            TArgument2 Argument2) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            exception,
            string.Format(CultureInfo.InvariantCulture, entry.MessageFormat, arguments.Argument1, arguments.Argument2),
            entry.Level);
    }

    /// <summary>Writes the formatted message at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <typeparam name="TArgument3">The type of the third argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2, TArgument3>(
        FormattedLogEntry entry,
        (TArgument1 Argument1,
            TArgument2 Argument2,
            TArgument3 Argument3) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            string.Format(
                CultureInfo.InvariantCulture,
                entry.MessageFormat,
                arguments.Argument1,
                arguments.Argument2,
                arguments.Argument3),
            entry.Level);
    }

    /// <summary>Writes the formatted message and exception at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <typeparam name="TArgument3">The type of the third argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="exception">The exception to write with the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2, TArgument3>(
        FormattedLogEntry entry,
        Exception exception,
        (TArgument1 Argument1,
            TArgument2 Argument2,
            TArgument3 Argument3) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            exception,
            string.Format(
                CultureInfo.InvariantCulture,
                entry.MessageFormat,
                arguments.Argument1,
                arguments.Argument2,
                arguments.Argument3),
            entry.Level);
    }

    /// <summary>Writes the formatted message at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <typeparam name="TArgument3">The type of the third argument.</typeparam>
    /// <typeparam name="TArgument4">The type of the fourth argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2, TArgument3, TArgument4>(
        FormattedLogEntry entry,
        (TArgument1 Argument1,
            TArgument2 Argument2,
            TArgument3 Argument3,
            TArgument4 Argument4) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            string.Format(
                CultureInfo.InvariantCulture,
                entry.MessageFormat,
                arguments.Argument1,
                arguments.Argument2,
                arguments.Argument3,
                arguments.Argument4),
            entry.Level);
    }

    /// <summary>Writes the formatted message and exception at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <typeparam name="TArgument3">The type of the third argument.</typeparam>
    /// <typeparam name="TArgument4">The type of the fourth argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="exception">The exception to write with the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2, TArgument3, TArgument4>(
        FormattedLogEntry entry,
        Exception exception,
        (TArgument1 Argument1,
            TArgument2 Argument2,
            TArgument3 Argument3,
            TArgument4 Argument4) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            exception,
            string.Format(
                CultureInfo.InvariantCulture,
                entry.MessageFormat,
                arguments.Argument1,
                arguments.Argument2,
                arguments.Argument3,
                arguments.Argument4),
            entry.Level);
    }

    /// <summary>Writes the formatted message at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <typeparam name="TArgument3">The type of the third argument.</typeparam>
    /// <typeparam name="TArgument4">The type of the fourth argument.</typeparam>
    /// <typeparam name="TArgument5">The type of the fifth argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5>(
        FormattedLogEntry entry,
        (TArgument1 Argument1,
            TArgument2 Argument2,
            TArgument3 Argument3,
            TArgument4 Argument4,
            TArgument5 Argument5) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            string.Format(
                CultureInfo.InvariantCulture,
                entry.MessageFormat,
                arguments.Argument1,
                arguments.Argument2,
                arguments.Argument3,
                arguments.Argument4,
                arguments.Argument5),
            entry.Level);
    }

    /// <summary>Writes the formatted message and exception at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <typeparam name="TArgument3">The type of the third argument.</typeparam>
    /// <typeparam name="TArgument4">The type of the fourth argument.</typeparam>
    /// <typeparam name="TArgument5">The type of the fifth argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="exception">The exception to write with the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5>(
        FormattedLogEntry entry,
        Exception exception,
        (TArgument1 Argument1,
            TArgument2 Argument2,
            TArgument3 Argument3,
            TArgument4 Argument4,
            TArgument5 Argument5) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            exception,
            string.Format(
                CultureInfo.InvariantCulture,
                entry.MessageFormat,
                arguments.Argument1,
                arguments.Argument2,
                arguments.Argument3,
                arguments.Argument4,
                arguments.Argument5),
            entry.Level);
    }

    /// <summary>Writes the formatted message at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <typeparam name="TArgument3">The type of the third argument.</typeparam>
    /// <typeparam name="TArgument4">The type of the fourth argument.</typeparam>
    /// <typeparam name="TArgument5">The type of the fifth argument.</typeparam>
    /// <typeparam name="TArgument6">The type of the sixth argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6>(
        FormattedLogEntry entry,
        (TArgument1 Argument1,
            TArgument2 Argument2,
            TArgument3 Argument3,
            TArgument4 Argument4,
            TArgument5 Argument5,
            TArgument6 Argument6) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            string.Format(
                CultureInfo.InvariantCulture,
                entry.MessageFormat,
                arguments.Argument1,
                arguments.Argument2,
                arguments.Argument3,
                arguments.Argument4,
                arguments.Argument5,
                arguments.Argument6),
            entry.Level);
    }

    /// <summary>Writes the formatted message and exception at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <typeparam name="TArgument3">The type of the third argument.</typeparam>
    /// <typeparam name="TArgument4">The type of the fourth argument.</typeparam>
    /// <typeparam name="TArgument5">The type of the fifth argument.</typeparam>
    /// <typeparam name="TArgument6">The type of the sixth argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="exception">The exception to write with the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6>(
        FormattedLogEntry entry,
        Exception exception,
        (TArgument1 Argument1,
            TArgument2 Argument2,
            TArgument3 Argument3,
            TArgument4 Argument4,
            TArgument5 Argument5,
            TArgument6 Argument6) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            exception,
            string.Format(
                CultureInfo.InvariantCulture,
                entry.MessageFormat,
                arguments.Argument1,
                arguments.Argument2,
                arguments.Argument3,
                arguments.Argument4,
                arguments.Argument5,
                arguments.Argument6),
            entry.Level);
    }

    /// <summary>Writes the formatted message at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <typeparam name="TArgument3">The type of the third argument.</typeparam>
    /// <typeparam name="TArgument4">The type of the fourth argument.</typeparam>
    /// <typeparam name="TArgument5">The type of the fifth argument.</typeparam>
    /// <typeparam name="TArgument6">The type of the sixth argument.</typeparam>
    /// <typeparam name="TArgument7">The type of the seventh argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7>(
        FormattedLogEntry entry,
        (TArgument1 Argument1,
            TArgument2 Argument2,
            TArgument3 Argument3,
            TArgument4 Argument4,
            TArgument5 Argument5,
            TArgument6 Argument6,
            TArgument7 Argument7) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            string.Format(
                CultureInfo.InvariantCulture,
                entry.MessageFormat,
                arguments.Argument1,
                arguments.Argument2,
                arguments.Argument3,
                arguments.Argument4,
                arguments.Argument5,
                arguments.Argument6,
                arguments.Argument7),
            entry.Level);
    }

    /// <summary>Writes the formatted message and exception at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <typeparam name="TArgument3">The type of the third argument.</typeparam>
    /// <typeparam name="TArgument4">The type of the fourth argument.</typeparam>
    /// <typeparam name="TArgument5">The type of the fifth argument.</typeparam>
    /// <typeparam name="TArgument6">The type of the sixth argument.</typeparam>
    /// <typeparam name="TArgument7">The type of the seventh argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="exception">The exception to write with the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7>(
        FormattedLogEntry entry,
        Exception exception,
        (TArgument1 Argument1,
            TArgument2 Argument2,
            TArgument3 Argument3,
            TArgument4 Argument4,
            TArgument5 Argument5,
            TArgument6 Argument6,
            TArgument7 Argument7) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            exception,
            string.Format(
                CultureInfo.InvariantCulture,
                entry.MessageFormat,
                arguments.Argument1,
                arguments.Argument2,
                arguments.Argument3,
                arguments.Argument4,
                arguments.Argument5,
                arguments.Argument6,
                arguments.Argument7),
            entry.Level);
    }

    /// <summary>Writes the formatted message at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <typeparam name="TArgument3">The type of the third argument.</typeparam>
    /// <typeparam name="TArgument4">The type of the fourth argument.</typeparam>
    /// <typeparam name="TArgument5">The type of the fifth argument.</typeparam>
    /// <typeparam name="TArgument6">The type of the sixth argument.</typeparam>
    /// <typeparam name="TArgument7">The type of the seventh argument.</typeparam>
    /// <typeparam name="TArgument8">The type of the eighth argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7, TArgument8>(
        FormattedLogEntry entry,
        (TArgument1 Argument1,
            TArgument2 Argument2,
            TArgument3 Argument3,
            TArgument4 Argument4,
            TArgument5 Argument5,
            TArgument6 Argument6,
            TArgument7 Argument7,
            TArgument8 Argument8) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            string.Format(
                CultureInfo.InvariantCulture,
                entry.MessageFormat,
                arguments.Argument1,
                arguments.Argument2,
                arguments.Argument3,
                arguments.Argument4,
                arguments.Argument5,
                arguments.Argument6,
                arguments.Argument7,
                arguments.Argument8),
            entry.Level);
    }

    /// <summary>Writes the formatted message and exception at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <typeparam name="TArgument3">The type of the third argument.</typeparam>
    /// <typeparam name="TArgument4">The type of the fourth argument.</typeparam>
    /// <typeparam name="TArgument5">The type of the fifth argument.</typeparam>
    /// <typeparam name="TArgument6">The type of the sixth argument.</typeparam>
    /// <typeparam name="TArgument7">The type of the seventh argument.</typeparam>
    /// <typeparam name="TArgument8">The type of the eighth argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="exception">The exception to write with the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7, TArgument8>(
        FormattedLogEntry entry,
        Exception exception,
        (TArgument1 Argument1,
            TArgument2 Argument2,
            TArgument3 Argument3,
            TArgument4 Argument4,
            TArgument5 Argument5,
            TArgument6 Argument6,
            TArgument7 Argument7,
            TArgument8 Argument8) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            exception,
            string.Format(
                CultureInfo.InvariantCulture,
                entry.MessageFormat,
                arguments.Argument1,
                arguments.Argument2,
                arguments.Argument3,
                arguments.Argument4,
                arguments.Argument5,
                arguments.Argument6,
                arguments.Argument7,
                arguments.Argument8),
            entry.Level);
    }

    /// <summary>Writes the formatted message at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <typeparam name="TArgument3">The type of the third argument.</typeparam>
    /// <typeparam name="TArgument4">The type of the fourth argument.</typeparam>
    /// <typeparam name="TArgument5">The type of the fifth argument.</typeparam>
    /// <typeparam name="TArgument6">The type of the sixth argument.</typeparam>
    /// <typeparam name="TArgument7">The type of the seventh argument.</typeparam>
    /// <typeparam name="TArgument8">The type of the eighth argument.</typeparam>
    /// <typeparam name="TArgument9">The type of the ninth argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7, TArgument8, TArgument9>(
        FormattedLogEntry entry,
        (TArgument1 Argument1,
            TArgument2 Argument2,
            TArgument3 Argument3,
            TArgument4 Argument4,
            TArgument5 Argument5,
            TArgument6 Argument6,
            TArgument7 Argument7,
            TArgument8 Argument8,
            TArgument9 Argument9) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            string.Format(
                CultureInfo.InvariantCulture,
                entry.MessageFormat,
                arguments.Argument1,
                arguments.Argument2,
                arguments.Argument3,
                arguments.Argument4,
                arguments.Argument5,
                arguments.Argument6,
                arguments.Argument7,
                arguments.Argument8,
                arguments.Argument9),
            entry.Level);
    }

    /// <summary>Writes the formatted message and exception at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <typeparam name="TArgument3">The type of the third argument.</typeparam>
    /// <typeparam name="TArgument4">The type of the fourth argument.</typeparam>
    /// <typeparam name="TArgument5">The type of the fifth argument.</typeparam>
    /// <typeparam name="TArgument6">The type of the sixth argument.</typeparam>
    /// <typeparam name="TArgument7">The type of the seventh argument.</typeparam>
    /// <typeparam name="TArgument8">The type of the eighth argument.</typeparam>
    /// <typeparam name="TArgument9">The type of the ninth argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="exception">The exception to write with the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7, TArgument8, TArgument9>(
        FormattedLogEntry entry,
        Exception exception,
        (TArgument1 Argument1,
            TArgument2 Argument2,
            TArgument3 Argument3,
            TArgument4 Argument4,
            TArgument5 Argument5,
            TArgument6 Argument6,
            TArgument7 Argument7,
            TArgument8 Argument8,
            TArgument9 Argument9) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            exception,
            string.Format(
                CultureInfo.InvariantCulture,
                entry.MessageFormat,
                arguments.Argument1,
                arguments.Argument2,
                arguments.Argument3,
                arguments.Argument4,
                arguments.Argument5,
                arguments.Argument6,
                arguments.Argument7,
                arguments.Argument8,
                arguments.Argument9),
            entry.Level);
    }

    /// <summary>Writes the formatted message at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <typeparam name="TArgument3">The type of the third argument.</typeparam>
    /// <typeparam name="TArgument4">The type of the fourth argument.</typeparam>
    /// <typeparam name="TArgument5">The type of the fifth argument.</typeparam>
    /// <typeparam name="TArgument6">The type of the sixth argument.</typeparam>
    /// <typeparam name="TArgument7">The type of the seventh argument.</typeparam>
    /// <typeparam name="TArgument8">The type of the eighth argument.</typeparam>
    /// <typeparam name="TArgument9">The type of the ninth argument.</typeparam>
    /// <typeparam name="TArgument10">The type of the tenth argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7, TArgument8, TArgument9, TArgument10>(
        FormattedLogEntry entry,
        (TArgument1 Argument1,
            TArgument2 Argument2,
            TArgument3 Argument3,
            TArgument4 Argument4,
            TArgument5 Argument5,
            TArgument6 Argument6,
            TArgument7 Argument7,
            TArgument8 Argument8,
            TArgument9 Argument9,
            TArgument10 Argument10) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            string.Format(
                CultureInfo.InvariantCulture,
                entry.MessageFormat,
                arguments.Argument1,
                arguments.Argument2,
                arguments.Argument3,
                arguments.Argument4,
                arguments.Argument5,
                arguments.Argument6,
                arguments.Argument7,
                arguments.Argument8,
                arguments.Argument9,
                arguments.Argument10),
            entry.Level);
    }

    /// <summary>Writes the formatted message and exception at the entry's level when that level is enabled.</summary>
    /// <typeparam name="TArgument1">The type of the first argument.</typeparam>
    /// <typeparam name="TArgument2">The type of the second argument.</typeparam>
    /// <typeparam name="TArgument3">The type of the third argument.</typeparam>
    /// <typeparam name="TArgument4">The type of the fourth argument.</typeparam>
    /// <typeparam name="TArgument5">The type of the fifth argument.</typeparam>
    /// <typeparam name="TArgument6">The type of the sixth argument.</typeparam>
    /// <typeparam name="TArgument7">The type of the seventh argument.</typeparam>
    /// <typeparam name="TArgument8">The type of the eighth argument.</typeparam>
    /// <typeparam name="TArgument9">The type of the ninth argument.</typeparam>
    /// <typeparam name="TArgument10">The type of the tenth argument.</typeparam>
    /// <param name="entry">The level and format string of the message.</param>
    /// <param name="exception">The exception to write with the message.</param>
    /// <param name="arguments">The arguments to format, in order.</param>
    private void WriteFormatted<TArgument1, TArgument2, TArgument3, TArgument4, TArgument5, TArgument6, TArgument7, TArgument8, TArgument9, TArgument10>(
        FormattedLogEntry entry,
        Exception exception,
        (TArgument1 Argument1,
            TArgument2 Argument2,
            TArgument3 Argument3,
            TArgument4 Argument4,
            TArgument5 Argument5,
            TArgument6 Argument6,
            TArgument7 Argument7,
            TArgument8 Argument8,
            TArgument9 Argument9,
            TArgument10 Argument10) arguments)
    {
        if (Level > entry.Level)
        {
            return;
        }

        inner.Write(
            exception,
            string.Format(
                CultureInfo.InvariantCulture,
                entry.MessageFormat,
                arguments.Argument1,
                arguments.Argument2,
                arguments.Argument3,
                arguments.Argument4,
                arguments.Argument5,
                arguments.Argument6,
                arguments.Argument7,
                arguments.Argument8,
                arguments.Argument9,
                arguments.Argument10),
            entry.Level);
    }
}
