// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using CsCheck;

using Splat.Common.Test;

namespace Splat.Tests.Logging;

/// <summary>Tests lazy filtering and the formatting of values passed to the underlying logger.</summary>
public sealed class WrappingFullLoggerTests
{
    /// <summary>Exercises numeric, nullable and date formatting in a single message.</summary>
    private const string ValueFormat = "{0:D} / {1:F3} / {2} / {3:d}";

    /// <summary>The BCL template used as the independent formatting model.</summary>
    private static readonly CompositeFormat ParsedValueFormat = CompositeFormat.Parse(ValueFormat);

    /// <summary>Compares eager and deferred writes with the target threshold and console output.</summary>
    /// <returns>A task that completes after sampling thresholds and messages.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task EagerAndDeferredWritesHonorTheTargetThreshold() =>
        Gen.Select(Gen.OneOf(Enum.GetValues<LogLevel>()), Gen.String.Null()).SampleAsync(static async sample =>
        {
            var (minimum, message) = sample;
            await using var writer = new StringWriter(CultureInfo.InvariantCulture);
            var console = new ConsoleLogger(writer) { Level = minimum, ExceptionMessageFormat = "[{1}] {0}" };
            var logger = new WrappingFullLogger(console);
            var failure = new InvalidOperationException(message);
            var rendered = message ?? "(null)";
            var calls = 0;
            logger.Debug(message);
            logger.Debug(() =>
            {
                calls++;
                return rendered;
            });
            logger.Debug(failure, message);

            var expected = string.Format(CultureInfo.InvariantCulture, console.ExceptionMessageFormat, rendered, failure);
            var enabled = minimum == LogLevel.Debug;
            await Assert.That(calls).IsEqualTo(enabled ? 1 : 0);
            await Assert.That(writer.ToString()).IsEqualTo(enabled ? $"{rendered}{writer.NewLine}{rendered}{writer.NewLine}{expected}{writer.NewLine}" : string.Empty);
        });

    /// <summary>Checks invariant formatting of typed arguments and explicit formatting with the chosen culture.</summary>
    /// <returns>A task that completes after sampling values and cultures.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task TypedFormattingAgreesWithCompositeFormatting() =>
        Gen.Select(Gen.Int, Gen.Double[0, 1], Gen.String.Null(), Gen.OneOf("en-US", "fr-FR", "de-DE", "ja-JP")).SampleAsync(static async sample =>
        {
            var (number, fraction, text, name) = sample;
            var oldCulture = CultureInfo.CurrentCulture;
            var messages = new List<string>();
            var logger = new WrappingFullLogger(new ActionLogger(
                (message, _) => messages.Add(message),
                NullArgument.Of<Action<string, Type, LogLevel>>(null),
                NullArgument.Of<Action<Exception, string, LogLevel>>(null),
                NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null)));
            var date = DateTime.UnixEpoch;
            try
            {
                var culture = CultureInfo.GetCultureInfo(name);
                CultureInfo.CurrentCulture = culture;
                logger.Info<int, double, string?, DateTime>(ValueFormat, number, fraction, text, date);
                logger.Info(culture, ValueFormat, number, fraction, NullArgument.Of(text), date);

                await Assert.That(messages.SequenceEqual(
                    [string.Format(CultureInfo.InvariantCulture, ParsedValueFormat, number, fraction, text, date), string.Format(culture, ParsedValueFormat, number, fraction, text, date)])).IsTrue();
            }
            finally
            {
                CultureInfo.CurrentCulture = oldCulture;
            }
        });
}
