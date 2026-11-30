// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Tests.Mocks;

using static Splat.Tests.Logging.LoggerTestConstants;

namespace Splat.Tests.Logging;

/// <summary>Tests for the wrapping full logger.</summary>
[InheritsTests]
public abstract class WrappingFullLoggerTestBase : AllocationFreeLoggerBaseTestBase<IFullLogger>
{
    /// <summary>Test to make sure the debug emits nothing when not enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugDisabledShouldNotEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.Debug<DummyObjectClass1>(
            () =>
            {
                invoked = true;
                return TestMessage;
            });

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs).IsEmpty();
            await Assert.That(invoked).IsFalse();
        }
    }

    /// <summary>Test to make sure the debug emits something when enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugEnabledShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.Debug<DummyObjectClass1>(
            () =>
            {
                invoked = true;
                return TestMessage;
            });

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
            await Assert.That(invoked).IsTrue();
        }
    }

    /// <summary>Test to make sure the Info emits nothing when not enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoDisabledShouldNotEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.Info<DummyObjectClass1>(
            () =>
            {
                invoked = true;
                return TestMessage;
            });

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs).IsEmpty();
            await Assert.That(invoked).IsFalse();
        }
    }

    /// <summary>Test to make sure the Info emits something when enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoEnabledShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.Info<DummyObjectClass1>(
            () =>
            {
                invoked = true;
                return TestMessage;
            });

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
            await Assert.That(invoked).IsTrue();
        }
    }

    /// <summary>Test to make sure the Warn emits nothing when not enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnDisabledShouldNotEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.Warn<DummyObjectClass1>(
            () =>
            {
                invoked = true;
                return TestMessage;
            });

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs).IsEmpty();
            await Assert.That(invoked).IsFalse();
        }
    }

    /// <summary>Test to make sure the Warn emits something when enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnEnabledShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.Warn<DummyObjectClass1>(
            () =>
            {
                invoked = true;
                return TestMessage;
            });

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
            await Assert.That(invoked).IsTrue();
        }
    }

    /// <summary>Test to make sure the Error emits nothing when not enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorDisabledShouldNotEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.Error<DummyObjectClass1>(
            () =>
            {
                invoked = true;
                return TestMessage;
            });

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs).IsEmpty();
            await Assert.That(invoked).IsFalse();
        }
    }

    /// <summary>Test to make sure the Error emits something when enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorEnabledShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.Error<DummyObjectClass1>(
            () =>
            {
                invoked = true;
                return TestMessage;
            });

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
            await Assert.That(invoked).IsTrue();
        }
    }

    /// <summary>Test to make sure the Fatal emits something when enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalEnabledShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.Fatal<DummyObjectClass1>(
            () =>
            {
                invoked = true;
                return TestMessage;
            });

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
            await Assert.That(invoked).IsTrue();
        }
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugWithGenericTypeShouldWriteMessageAndType()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Debug<DummyObjectClass1>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WriteShouldWriteMessageAndType()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Write(TestMessage, LogLevel.Debug);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugWithGenericTypeShouldWriteMessageAndTypeProvided()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Debug<DummyObjectClass2>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass2)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoWithGenericTypeShouldWriteMessageAndType()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Info<DummyObjectClass1>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass1)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoWithGenericTypeShouldWriteMessageAndTypeProvided()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Info<DummyObjectClass2>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass2)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnWithGenericTypeShouldWriteMessageAndType()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Warn<DummyObjectClass1>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass1)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnWithGenericTypeShouldWriteMessageAndTypeProvided()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Warn<DummyObjectClass2>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass2)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorWithGenericTypeShouldWriteMessageAndType()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Error<DummyObjectClass1>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass1)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorWithGenericTypeShouldWriteMessageAndTypeProvided()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Error<DummyObjectClass2>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass2)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalWithGenericTypeShouldWriteMessageAndType()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Fatal<DummyObjectClass1>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass1)}: This is a test.");
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalWithGenericTypeShouldWriteMessageAndTypeProvided()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Fatal<DummyObjectClass2>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo($"{nameof(DummyObjectClass2)}: This is a test.");
    }
}
