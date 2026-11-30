// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

using Splat.Tests.Mocks;

namespace Splat.Tests.Logging;

/// <summary>
/// Tests for the single-value <see cref="IFormatProvider"/> overloads of <see cref="WrappingFullLogger"/>
/// (Debug/Info/Warn/Error/Fatal). Each renders the value through
/// <see cref="string.Format(IFormatProvider, string, object?)"/> using the caller-supplied provider and
/// forwards the resulting text to the wrapped <see cref="ILogger"/> at the matching level.
/// </summary>
public class WrappingFullLoggerFormatProviderTests
{
    /// <summary>The value passed to each single-value overload.</summary>
    private const int SampleValue = 42;

    /// <summary>The text the value renders to under <see cref="CultureInfo.InvariantCulture"/>.</summary>
    private const string ExpectedText = "42";

    /// <summary>Test that the Debug single-value format-provider overload forwards the formatted text at Debug level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugWithFormatProviderValueForwardsFormattedText()
    {
        var (logger, target) = CreateLogger();

        logger.Debug(CultureInfo.InvariantCulture, SampleValue);

        var entry = target.Logs.Last();
        using (Assert.Multiple())
        {
            await Assert.That(entry.Message).IsEqualTo(ExpectedText);
            await Assert.That(entry.LogLevel).IsEqualTo(LogLevel.Debug);
        }
    }

    /// <summary>Test that the Info single-value format-provider overload forwards the formatted text at Info level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoWithFormatProviderValueForwardsFormattedText()
    {
        var (logger, target) = CreateLogger();

        logger.Info(CultureInfo.InvariantCulture, SampleValue);

        var entry = target.Logs.Last();
        using (Assert.Multiple())
        {
            await Assert.That(entry.Message).IsEqualTo(ExpectedText);
            await Assert.That(entry.LogLevel).IsEqualTo(LogLevel.Info);
        }
    }

    /// <summary>Test that the Warn single-value format-provider overload forwards the formatted text at Warn level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnWithFormatProviderValueForwardsFormattedText()
    {
        var (logger, target) = CreateLogger();

        logger.Warn(CultureInfo.InvariantCulture, SampleValue);

        var entry = target.Logs.Last();
        using (Assert.Multiple())
        {
            await Assert.That(entry.Message).IsEqualTo(ExpectedText);
            await Assert.That(entry.LogLevel).IsEqualTo(LogLevel.Warn);
        }
    }

    /// <summary>Test that the Error single-value format-provider overload forwards the formatted text at Error level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorWithFormatProviderValueForwardsFormattedText()
    {
        var (logger, target) = CreateLogger();

        logger.Error(CultureInfo.InvariantCulture, SampleValue);

        var entry = target.Logs.Last();
        using (Assert.Multiple())
        {
            await Assert.That(entry.Message).IsEqualTo(ExpectedText);
            await Assert.That(entry.LogLevel).IsEqualTo(LogLevel.Error);
        }
    }

    /// <summary>Test that the Fatal single-value format-provider overload forwards the formatted text at Fatal level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalWithFormatProviderValueForwardsFormattedText()
    {
        var (logger, target) = CreateLogger();

        logger.Fatal(CultureInfo.InvariantCulture, SampleValue);

        var entry = target.Logs.Last();
        using (Assert.Multiple())
        {
            await Assert.That(entry.Message).IsEqualTo(ExpectedText);
            await Assert.That(entry.LogLevel).IsEqualTo(LogLevel.Fatal);
        }
    }

    /// <summary>Creates a <see cref="WrappingFullLogger"/> over a <see cref="TextLogger"/> capture target.</summary>
    /// <returns>The wrapping logger and the capture target it forwards to.</returns>
    private static (WrappingFullLogger Logger, TextLogger Target) CreateLogger()
    {
        var target = new TextLogger { Level = LogLevel.Debug };
        return (new WrappingFullLogger(target), target);
    }
}
