// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Tests.Mocks;

using static Splat.Tests.Logging.LoggerTestConstants;

namespace Splat.Tests.Logging;

/// <summary>Unit tests for the <see cref="WrappingPrefixLogger"/> class.</summary>
public class WrappingPrefixLoggerTests
{
    /// <summary>Gets the new line characters for the current environment.</summary>
    private static char[] NewLine => Environment.NewLine.ToCharArray();

    /// <summary>Test to make sure the message writes.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WriteShouldWriteMessage()
    {
        var textLogger = new TextLogger();
        var logger = new WrappingFullLogger(new WrappingPrefixLogger(textLogger, typeof(DummyObjectClass1)));

        logger.Write(TestMessage, LogLevel.Debug);

        await Assert.That(textLogger.Logs.Last().Message.Trim(NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass1)}: This is a test.");
    }

    /// <summary>Test to make sure the type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WriteShouldWriteMessageAndType()
    {
        var textLogger = new TextLogger();
        var logger = new WrappingFullLogger(new WrappingPrefixLogger(textLogger, typeof(DummyObjectClass1)));

        logger.Write(TestMessage, typeof(DummyObjectClass1), LogLevel.Debug);

        await Assert.That(textLogger.Logs.Last().Message.Trim(NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass1)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugWithGenericTypeShouldWriteMessageAndType()
    {
        var textLogger = new TextLogger();
        var logger = new WrappingFullLogger(new WrappingPrefixLogger(textLogger, typeof(DummyObjectClass1)));

        logger.Debug<DummyObjectClass1>(TestMessage);

        await Assert.That(textLogger.Logs.Last().Message.Trim(NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass1)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugWithGenericTypeShouldWriteMessageAndTypeProvided()
    {
        var textLogger = new TextLogger();
        var logger = new WrappingFullLogger(new WrappingPrefixLogger(textLogger, typeof(DummyObjectClass1)));

        logger.Debug<DummyObjectClass2>(TestMessage);

        await Assert.That(textLogger.Logs.Last().Message.Trim(NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass2)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoWithGenericTypeShouldWriteMessageAndType()
    {
        var textLogger = new TextLogger();
        var logger = new WrappingFullLogger(new WrappingPrefixLogger(textLogger, typeof(DummyObjectClass1)));

        logger.Info<DummyObjectClass1>(TestMessage);

        await Assert.That(textLogger.Logs.Last().Message.Trim(NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass1)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoWithGenericTypeShouldWriteMessageAndTypeProvided()
    {
        var textLogger = new TextLogger();
        var logger = new WrappingFullLogger(new WrappingPrefixLogger(textLogger, typeof(DummyObjectClass1)));

        logger.Info<DummyObjectClass2>(TestMessage);

        await Assert.That(textLogger.Logs.Last().Message.Trim(NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass2)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnWithGenericTypeShouldWriteMessageAndType()
    {
        var textLogger = new TextLogger();
        var logger = new WrappingFullLogger(new WrappingPrefixLogger(textLogger, typeof(DummyObjectClass1)));

        logger.Warn<DummyObjectClass1>(TestMessage);

        await Assert.That(textLogger.Logs.Last().Message.Trim(NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass1)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnWithGenericTypeShouldWriteMessageAndTypeProvided()
    {
        var textLogger = new TextLogger();
        var logger = new WrappingFullLogger(new WrappingPrefixLogger(textLogger, typeof(DummyObjectClass1)));

        logger.Warn<DummyObjectClass2>(TestMessage);

        await Assert.That(textLogger.Logs.Last().Message.Trim(NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass2)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorWithGenericTypeShouldWriteMessageAndType()
    {
        var textLogger = new TextLogger();
        var logger = new WrappingFullLogger(new WrappingPrefixLogger(textLogger, typeof(DummyObjectClass1)));

        logger.Error<DummyObjectClass1>(TestMessage);

        await Assert.That(textLogger.Logs.Last().Message.Trim(NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass1)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorWithGenericTypeShouldWriteMessageAndTypeProvided()
    {
        var textLogger = new TextLogger();
        var logger = new WrappingFullLogger(new WrappingPrefixLogger(textLogger, typeof(DummyObjectClass1)));

        logger.Error<DummyObjectClass2>(TestMessage);

        await Assert.That(textLogger.Logs.Last().Message.Trim(NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass2)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalWithGenericTypeShouldWriteMessageAndType()
    {
        var textLogger = new TextLogger();
        var logger = new WrappingFullLogger(new WrappingPrefixLogger(textLogger, typeof(DummyObjectClass1)));

        logger.Fatal<DummyObjectClass1>(TestMessage);

        await Assert.That(textLogger.Logs.Last().Message.Trim(NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass1)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalWithGenericTypeShouldWriteMessageAndTypeProvided()
    {
        var textLogger = new TextLogger();
        var logger = new WrappingFullLogger(new WrappingPrefixLogger(textLogger, typeof(DummyObjectClass1)));

        logger.Fatal<DummyObjectClass2>(TestMessage);

        await Assert.That(textLogger.Logs.Last().Message.Trim(NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass2)}: This is a test.");
    }
}
