// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using CsCheck;
using Serilog.Events;
using Serilog.Parsing;

namespace Splat.Tests.Logging;

/// <summary>Checks level translation and the distinction between literal values and Serilog templates.</summary>
public sealed class SerilogFullLoggerTests
{
    /// <summary>Uses Serilog's literal specifier to opt out of quoting the string argument.</summary>
    private const string ValueFormat = "amount {0:N1}: {1:l}!";

    /// <summary>The BCL template used as the independent formatting model.</summary>
    private static readonly CompositeFormat ParsedValueFormat = CompositeFormat.Parse(ValueFormat);

    /// <summary>Checks that the adapter emits an empty Debug message for null values and strings.</summary>
    /// <returns>A task that completes after verifying each overload.</returns>
    [Test]
    public async Task NullDebugInputsEmitEmptyMessages()
    {
        const int writeCount = 3;
        var (logger, sink) = RecordingSerilogSink.Create();
        logger.Debug((object?)null);
        await Assert.That(sink.LastMessage).IsEqualTo(string.Empty);
        logger.Debug((string?)null);
        await Assert.That(sink.LastMessage).IsEqualTo(string.Empty);
        logger.Debug<SerilogFullLoggerTests>((string?)null);
        await Assert.That(sink.LastMessage).IsEqualTo(string.Empty);
        await Assert.That(sink.Count).IsEqualTo(writeCount);
        await Assert.That(sink.LastLevel).IsEqualTo(LogEventLevel.Debug);
    }

    /// <summary>Checks every adapter level against a simulated minimum level.</summary>
    /// <returns>A task that completes after sampling log messages and thresholds.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task WritesObserveTheMappedThreshold() =>
        Gen.Select(Gen.OneOf(Enum.GetValues<LogEventLevel>()), Gen.String).SampleAsync(static async sample =>
        {
            var (minimum, suffix) = sample;
            var (logger, sink) = RecordingSerilogSink.CreateWithMinimumLevel(minimum);
            var message = $"prefix {{Name}} {{{{literal}}}} {{@data}} {suffix} end";
            var expected = new MessageTemplateParser().Parse(message).Render(new Dictionary<string, LogEventPropertyValue>(), CultureInfo.InvariantCulture);
            var count = 0;
            var lowest = (LogLevel)Math.Max((int)LogLevel.Debug, (int)minimum);
            await Assert.That(logger.Level).IsEqualTo(lowest);
            foreach (var level in Enum.GetValues<LogLevel>())
            {
                var mapped = (LogEventLevel)level;
                logger.Write(message, level);
                if (mapped >= minimum)
                {
                    count++;
                    await Assert.That(sink.LastLevel).IsEqualTo(mapped);
                    await Assert.That(sink.LastMessage).IsEqualTo(expected);
                }

                await Assert.That(sink.Count).IsEqualTo(count);
            }
        });

    /// <summary>Checks explicit-culture and typed formatting before forwarding the rendered text.</summary>
    /// <returns>A task that completes after sampling values with literal braces.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task FormattedValuesAreForwardedLiterally() =>
        Gen.Select(Gen.Int, Gen.String).SampleAsync(static async sample =>
        {
            var (number, suffix) = sample;
            var (logger, sink) = RecordingSerilogSink.Create();
            var culture = CultureInfo.GetCultureInfo("fr-FR");
            var text = $"{{{{literal}}}} {{Name}} {suffix}";
            logger.Debug(culture, ValueFormat, number, text);
            await Assert.That(sink.LastMessage).IsEqualTo(string.Format(culture, ParsedValueFormat, number, text));
            logger.Debug(ValueFormat, number, text);
            await Assert.That(sink.LastMessage).IsEqualTo(string.Format(CultureInfo.InvariantCulture, ParsedValueFormat, number, text));

            logger.Debug(number);
            await Assert.That(sink.LastMessage).IsEqualTo(number.ToString(CultureInfo.CurrentCulture));
        });
}
