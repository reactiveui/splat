// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

using Splat.Tests.Mocks;

using static Splat.Tests.Logging.LoggerTestConstants;

namespace Splat.Tests.Logging;

/// <summary>A base class for testing full loggers that are available.</summary>
[InheritsTests]
public abstract class FullLoggerTestBase : AllocationFreeLoggerBaseTestBase<IFullLogger>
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

    /// <summary>Test to make sure the message is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugWithGenericTypeShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Debug<DummyObjectClass1>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the message is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugWithGenericTypeShouldWriteMessageProvided()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Debug<DummyObjectClass2>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the message is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoWithGenericTypeShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Info<DummyObjectClass1>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the message is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoWithGenericTypeShouldWriteMessageProvided()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Info<DummyObjectClass2>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the message is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnWithGenericTypeShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Warn<DummyObjectClass1>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the message is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnWithGenericTypeShouldWriteMessageProvided()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Warn<DummyObjectClass2>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the message is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorWithGenericTypeShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Error<DummyObjectClass1>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the message is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorWithGenericTypeShouldWriteMessageProvided()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Error<DummyObjectClass2>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the message is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalWithGenericTypeShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Fatal<DummyObjectClass1>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the message is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalWithGenericTypeShouldWriteMessageProvided()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Fatal<DummyObjectClass2>(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the debug emits something when enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugEnabledFormatProviderShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Debug(CultureInfo.InvariantCulture, TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure that when enabled debug emits values.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugMessageShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Debug(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure that when enabled debug emits values.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugObjectShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Debug(new DummyObjectClass1());

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(typeof(DummyObjectClass1).ToString());
    }

    /// <summary>Test to make sure the debug emits something when enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoEnabledFormatProviderShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Info);

        logger.Info(CultureInfo.InvariantCulture, TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure that when enabled debug emits values.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoObjectShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Info);

        logger.Info(new DummyObjectClass1());

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(typeof(DummyObjectClass1).ToString());
    }

    /// <summary>Test to make sure that when enabled debug emits values.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoMessageShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Info);

        logger.Info(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the debug emits something when enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnEnabledFormatProviderShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);

        logger.Warn(CultureInfo.InvariantCulture, TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure that when enabled debug emits values.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnMessageShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);

        logger.Warn(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure that when enabled debug emits values.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnObjectShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);

        logger.Warn(new DummyObjectClass1());

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(typeof(DummyObjectClass1).ToString());
    }

    /// <summary>Test to make sure the debug emits something when enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorEnabledFormatProviderShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Error);

        logger.Error(CultureInfo.InvariantCulture, TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure that when enabled debug emits values.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorMessageShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Error);

        logger.Error(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure that when enabled debug emits values.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorObjectShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Error);

        logger.Error(new DummyObjectClass1());

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(typeof(DummyObjectClass1).ToString());
    }

    /// <summary>Test to make sure the debug emits something when enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalEnabledFormatProviderShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);

        logger.Fatal(CultureInfo.InvariantCulture, TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure that when enabled debug emits values.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalObjectShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);

        logger.Fatal(new DummyObjectClass1());

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(typeof(DummyObjectClass1).ToString());
    }

    /// <summary>Test to make sure that when enabled debug emits values.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalMessageShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);

        logger.Fatal(TestMessage);

        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(TestMessage);
    }

    /// <summary>Test to make sure the debug func emits nothing when not enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugFuncDisabledShouldNotEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.Debug(() =>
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

    /// <summary>Test to make sure the debug func emits something when enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugFuncEnabledShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.Debug(() =>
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

    /// <summary>Test to make sure the info func emits nothing when not enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoFuncDisabledShouldNotEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.Info(() =>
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

    /// <summary>Test to make sure the info func emits something when enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoFuncEnabledShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.Info(() =>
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

    /// <summary>Test to make sure the warn func emits nothing when not enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnFuncDisabledShouldNotEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.Warn(() =>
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

    /// <summary>Test to make sure the warn func emits something when enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnFuncEnabledShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.Warn(() =>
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

    /// <summary>Test to make sure the error func emits nothing when not enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorFuncDisabledShouldNotEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.Error(() =>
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

    /// <summary>Test to make sure the error func emits something when enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorFuncEnabledShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.Error(() =>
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

    /// <summary>Test to make sure the fatal func emits something when enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalFuncEnabledShouldEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.Fatal(() =>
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
}
