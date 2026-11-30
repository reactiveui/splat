// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Tests.Mocks;

using static Splat.Tests.Logging.LoggerTestConstants;

namespace Splat.Tests.Logging;

/// <summary>Contains common tests associated with all loggers.</summary>
/// <typeparam name="T">The type of logger.</typeparam>
[NotInParallel]
public abstract class LoggerBase<T>
    where T : ILogger
{
    /// <summary>Test to make sure the message writes.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LoggerLevelDebugShouldBeCorrect()
    {
        var (logger, _) = GetLogger(LogLevel.Debug);

        await Assert.That(logger.Level).IsEqualTo(LogLevel.Debug);
    }

    /// <summary>Test to make sure the message writes.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LoggerLevelInfoShouldBeCorrect()
    {
        var (logger, _) = GetLogger(LogLevel.Info);

        await Assert.That(logger.Level).IsEqualTo(LogLevel.Info);
    }

    /// <summary>Test to make sure the message writes.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LoggerLevelWarnShouldBeCorrect()
    {
        var (logger, _) = GetLogger(LogLevel.Warn);

        await Assert.That(logger.Level).IsEqualTo(LogLevel.Warn);
    }

    /// <summary>Test to make sure the message writes.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LoggerLevelErrorShouldBeCorrect()
    {
        var (logger, _) = GetLogger(LogLevel.Error);

        await Assert.That(logger.Level).IsEqualTo(LogLevel.Error);
    }

    /// <summary>Test to make sure the message writes.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LoggerLevelFatalShouldBeCorrect()
    {
        var (logger, _) = GetLogger(LogLevel.Fatal);

        await Assert.That(logger.Level).IsEqualTo(LogLevel.Fatal);
    }

    /// <summary>Test to make sure the message writes.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WriteShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Write(TestMessage, LogLevel.Debug);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the message writes.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoWriteShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Info);

        logger.Write(TestMessage, LogLevel.Info);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the message writes.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnWriteShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);

        logger.Write(TestMessage, LogLevel.Warn);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the message writes.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorWriteShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Error);

        logger.Write(TestMessage, LogLevel.Error);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the message writes.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalWriteShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);

        logger.Write(TestMessage, LogLevel.Fatal);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Write(FormatHelper.Exception, "1", LogLevel.Debug);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"1 {FormatHelper.Exception}");
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Write(FormatHelper.Exception, "1", LogLevel.Debug);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Write(FormatHelper.Exception, "1", LogLevel.Info);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"1 {FormatHelper.Exception}");
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Write(FormatHelper.Exception, "1", LogLevel.Info);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Write(FormatHelper.Exception, "1", LogLevel.Warn);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"1 {FormatHelper.Exception}");
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Error);
        logger.Write(FormatHelper.Exception, "1", LogLevel.Warn);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Error);
        logger.Write(FormatHelper.Exception, "1", LogLevel.Error);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"1 {FormatHelper.Exception}");
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Write(FormatHelper.Exception, "1", LogLevel.Error);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Write(FormatHelper.Exception, "1", LogLevel.Fatal);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"1 {FormatHelper.Exception}");
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugTypeShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Write("1", typeof(DummyObjectClass1), LogLevel.Debug);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo("1");
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugTypeShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Write("1", typeof(DummyObjectClass1), LogLevel.Debug);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoTypeShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Write("1", typeof(DummyObjectClass1), LogLevel.Info);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo("1");
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoTypeShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Write("1", typeof(DummyObjectClass1), LogLevel.Info);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnTypeShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Write("1", typeof(DummyObjectClass1), LogLevel.Warn);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo("1");
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnTypeShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Error);
        logger.Write("1", typeof(DummyObjectClass1), LogLevel.Warn);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorTypeShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Error);
        logger.Write("1", typeof(DummyObjectClass1), LogLevel.Error);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo("1");
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorTypeShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Write("1", typeof(DummyObjectClass1), LogLevel.Error);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalTypeShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Write("1", typeof(DummyObjectClass1), LogLevel.Fatal);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo("1");
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugTypeExceptionShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Write(FormatHelper.Exception, "1", typeof(DummyObjectClass1), LogLevel.Debug);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"1 {FormatHelper.Exception}");
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugTypeExceptionShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Write(FormatHelper.Exception, "1", typeof(DummyObjectClass1), LogLevel.Debug);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoTypeExceptionShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Write(FormatHelper.Exception, "1", typeof(DummyObjectClass1), LogLevel.Info);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"1 {FormatHelper.Exception}");
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoTypeExceptionShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Write(FormatHelper.Exception, "1", typeof(DummyObjectClass1), LogLevel.Info);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnTypeExceptionShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Write(FormatHelper.Exception, "1", typeof(DummyObjectClass1), LogLevel.Warn);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"1 {FormatHelper.Exception}");
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnTypeExceptionShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Error);
        logger.Write(FormatHelper.Exception, "1", typeof(DummyObjectClass1), LogLevel.Warn);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorTypeExceptionShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Error);
        logger.Write(FormatHelper.Exception, "1", typeof(DummyObjectClass1), LogLevel.Error);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"1 {FormatHelper.Exception}");
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorTypeExceptionShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Write(FormatHelper.Exception, "1", typeof(DummyObjectClass1), LogLevel.Error);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests that the inner logger writes correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalTypeExceptionShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Write(FormatHelper.Exception, "1", typeof(DummyObjectClass1), LogLevel.Fatal);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"1 {FormatHelper.Exception}");
    }

    /// <summary>Gets the logger to test.</summary>
    /// <param name="minimumLogLevel">The minimum log level.</param>
    /// <returns>The logger.</returns>
    protected abstract (T Logger, IMockLogTarget MockTarget) GetLogger(LogLevel minimumLogLevel);
}
