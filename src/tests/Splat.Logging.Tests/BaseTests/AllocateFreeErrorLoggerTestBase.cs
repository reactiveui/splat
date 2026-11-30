// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static Splat.Tests.Logging.LoggerTestConstants;

namespace Splat.Tests.Logging;

/// <summary>Tests the error based allocation free logging.</summary>
/// <typeparam name="T">The type of logger.</typeparam>
[InheritsTests]
[NotInParallel]
public abstract class AllocateFreeErrorLoggerTestBase<T> : LoggerBase<T>
    where T : IAllocationFreeErrorLogger
{
    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionOneArgumentMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(FormatHelper.Exception, Format1, Arg1);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException1);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionOneArgumentMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Debug(FormatHelper.Exception, Format1, Arg1);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionTwoArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(FormatHelper.Exception, Format2, Arg1, Arg2);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException2);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionTwoArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Debug(FormatHelper.Exception, Format2, Arg1, Arg2);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionThreeArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(FormatHelper.Exception, Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException3);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionThreeArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Debug(FormatHelper.Exception, Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionFourArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(FormatHelper.Exception, Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException4);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionFourArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Debug(FormatHelper.Exception, Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionFiveArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(FormatHelper.Exception, Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException5);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionFiveArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Debug(FormatHelper.Exception, Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionSixArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(FormatHelper.Exception, Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException6);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionSixArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Debug(FormatHelper.Exception, Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionSevenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(FormatHelper.Exception, Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException7);
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionSevenArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Debug(FormatHelper.Exception, Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes eight arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionEightArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(FormatHelper.Exception, Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException8);
    }

    /// <summary>Tests the inner logger writes eight arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionEightArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Debug(FormatHelper.Exception, Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionNineArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(FormatHelper.Exception, Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException9);
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionNineArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Debug(FormatHelper.Exception, Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionTenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(FormatHelper.Exception, Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException10);
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionTenArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Debug(FormatHelper.Exception, Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionOneArgumentMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Info(FormatHelper.Exception, Format1, Arg1);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException1);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionOneArgumentMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Info(FormatHelper.Exception, Format1, Arg1);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionTwoArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Info(FormatHelper.Exception, Format2, Arg1, Arg2);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException2);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionTwoArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Info(FormatHelper.Exception, Format2, Arg1, Arg2);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionThreeArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Info(FormatHelper.Exception, Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException3);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionThreeArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Info(FormatHelper.Exception, Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes four arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionFourArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Info(FormatHelper.Exception, Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException4);
    }

    /// <summary>Tests the inner logger writes four arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionFourArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Info(FormatHelper.Exception, Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes five arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionFiveArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Info(FormatHelper.Exception, Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException5);
    }

    /// <summary>Tests the inner logger writes five arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionFiveArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Info(FormatHelper.Exception, Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes six arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionSixArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Info(FormatHelper.Exception, Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException6);
    }

    /// <summary>Tests the inner logger writes six arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionSixArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Info(FormatHelper.Exception, Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionSevenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Info(FormatHelper.Exception, Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException7);
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionSevenArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Info(FormatHelper.Exception, Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes eight arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionEightArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Info(FormatHelper.Exception, Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException8);
    }

    /// <summary>Tests the inner logger writes eight arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionEightArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Info(FormatHelper.Exception, Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionNineArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Info(FormatHelper.Exception, Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException9);
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionNineArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Info(FormatHelper.Exception, Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionTenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Info(FormatHelper.Exception, Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException10);
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionTenArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Info(FormatHelper.Exception, Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionOneArgumentMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Warn(FormatHelper.Exception, Format1, Arg1);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException1);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionOneArgumentMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Warn(FormatHelper.Exception, Format1, Arg1);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionTwoArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Warn(FormatHelper.Exception, Format2, Arg1, Arg2);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException2);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionTwoArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Warn(FormatHelper.Exception, Format2, Arg1, Arg2);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionThreeArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Warn(FormatHelper.Exception, Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException3);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionThreeArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Warn(FormatHelper.Exception, Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes four arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionFourArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Warn(FormatHelper.Exception, Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException4);
    }

    /// <summary>Tests the inner logger writes four arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionFourArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Warn(FormatHelper.Exception, Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes five arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionFiveArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Warn(FormatHelper.Exception, Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException5);
    }

    /// <summary>Tests the inner logger writes five arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionFiveArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Warn(FormatHelper.Exception, Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes six arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionSixArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Warn(FormatHelper.Exception, Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException6);
    }

    /// <summary>Tests the inner logger writes six arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionSixArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Warn(FormatHelper.Exception, Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionSevenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Warn(FormatHelper.Exception, Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException7);
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionSevenArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Warn(FormatHelper.Exception, Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes eight arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionEightArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Warn(FormatHelper.Exception, Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException8);
    }

    /// <summary>Tests the inner logger writes eight arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionEightArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Warn(FormatHelper.Exception, Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionNineArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Warn(FormatHelper.Exception, Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException9);
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionNineArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Warn(FormatHelper.Exception, Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionTenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Warn(FormatHelper.Exception, Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException10);
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionTenArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Warn(FormatHelper.Exception, Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes one argument.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionOneArgumentMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Error(FormatHelper.Exception, Format1, Arg1);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException1);
    }

    /// <summary>Tests the inner logger writes one argument.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionOneArgumentMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(FormatHelper.Exception, Format1, Arg1);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes two arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionTwoArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Error(FormatHelper.Exception, Format2, Arg1, Arg2);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException2);
    }

    /// <summary>Tests the inner logger writes two arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionTwoArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(FormatHelper.Exception, Format2, Arg1, Arg2);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionThreeArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Error(FormatHelper.Exception, Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException3);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionThreeArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(FormatHelper.Exception, Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes four arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionFourArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Error(FormatHelper.Exception, Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException4);
    }

    /// <summary>Tests the inner logger writes four arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionFourArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(FormatHelper.Exception, Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes five arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionFiveArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Error(FormatHelper.Exception, Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException5);
    }

    /// <summary>Tests the inner logger writes five arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionFiveArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(FormatHelper.Exception, Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes six arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionSixArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Error(FormatHelper.Exception, Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException6);
    }

    /// <summary>Tests the inner logger writes six arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionSixArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(FormatHelper.Exception, Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionSevenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Error(FormatHelper.Exception, Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException7);
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionSevenArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(FormatHelper.Exception, Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes eight arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionEightArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Error(FormatHelper.Exception, Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException8);
    }

    /// <summary>Tests the inner logger writes eight arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionEightArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(FormatHelper.Exception, Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionNineArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Error(FormatHelper.Exception, Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException9);
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionNineArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(FormatHelper.Exception, Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionTenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Error(FormatHelper.Exception, Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException10);
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionTenArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(FormatHelper.Exception, Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes one argument.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionOneArgumentMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Fatal(FormatHelper.Exception, Format1, Arg1);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException1);
    }

    /// <summary>Tests the inner logger writes two arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionTwoArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Fatal(FormatHelper.Exception, Format2, Arg1, Arg2);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException2);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionThreeArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Fatal(FormatHelper.Exception, Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException3);
    }

    /// <summary>Tests the inner logger writes four arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionFourArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Fatal(FormatHelper.Exception, Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException4);
    }

    /// <summary>Tests the inner logger writes five arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionFiveArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Fatal(FormatHelper.Exception, Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException5);
    }

    /// <summary>Tests the inner logger writes six arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionSixArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Fatal(FormatHelper.Exception, Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException6);
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionSevenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Fatal(FormatHelper.Exception, Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException7);
    }

    /// <summary>Tests the inner logger writes eight arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionEightArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Fatal(FormatHelper.Exception, Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException8);
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionNineArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Fatal(FormatHelper.Exception, Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException9);
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionTenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Fatal(FormatHelper.Exception, Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(ExpectedException10);
    }
}
