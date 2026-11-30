// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static Splat.Tests.Logging.LoggerTestConstants;

namespace Splat.Tests.Logging;

/// <summary>Base test fixture for verifying allocation-free logger implementations.</summary>
/// <typeparam name="T">The type of allocation-free logger under test.</typeparam>
[InheritsTests]
[NotInParallel]
public abstract class AllocationFreeLoggerBaseTestBase<T> : AllocateFreeErrorLoggerTestBase<T>
    where T : IAllocationFreeLogger
{
    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugOneArgumentMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(Format1, Arg1);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected1);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugOneArgumentMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Debug(Format1, Arg1);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugTwoArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(Format2, Arg1, Arg2);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected2);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugTwoArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Debug(Format2, Arg1, Arg2);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugThreeArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected3);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugThreeArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Debug(Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugFourArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected4);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugFourArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Debug(Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugFiveArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected5);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugFiveArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Debug(Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugSixArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected6);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugSixArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Debug(Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugSevenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected7);
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugSevenArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Debug(Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes eight arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugEightArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected8);
    }

    /// <summary>Tests the inner logger writes eighth arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugEightArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Debug(Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugNineArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected9);
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugNineArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Debug(Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugTenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        logger.Debug(Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected10);
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugTenArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Debug(Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoOneArgumentMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Info(Format1, Arg1);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected1);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoOneArgumentMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Info(Format1, Arg1);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoTwoArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Info(Format2, Arg1, Arg2);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected2);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoTwoArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Info(Format2, Arg1, Arg2);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoThreeArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Info(Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected3);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoThreeArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Info(Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoFourArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Info(Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected4);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoFourArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Info(Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoFiveArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Info(Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected5);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoFiveArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Info(Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoSixArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Info(Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected6);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoSixArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Info(Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoSevenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Info(Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected7);
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoSevenArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Info(Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes eight arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoEightArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Info(Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected8);
    }

    /// <summary>Tests the inner logger writes eight arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoEightArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Info(Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoNineArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Info(Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected9);
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoNineArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Info(Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoTenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Info);
        logger.Info(Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected10);
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoTenArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Info(Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnOneArgumentMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Warn(Format1, Arg1);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected1);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnOneArgumentMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Error);
        logger.Warn(Format1, Arg1);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnTwoArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Warn(Format2, Arg1, Arg2);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected2);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnTwoArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Error);
        logger.Warn(Format2, Arg1, Arg2);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnThreeArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Warn(Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected3);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnThreeArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Error);
        logger.Warn(Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnFourArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Warn(Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected4);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnFourArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Error);
        logger.Warn(Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnFiveArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Warn(Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected5);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnFiveArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Error);
        logger.Warn(Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnSixArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Warn(Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected6);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnSixArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Error);
        logger.Warn(Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnSevenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Warn(Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected7);
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnSevenArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Warn(Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes eighth arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnEightArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Warn(Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected8);
    }

    /// <summary>Tests the inner logger writes eighth arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnEightArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Warn(Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnNineArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Warn(Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected9);
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnNineArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Warn(Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnTenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Warn(Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected10);
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnTenArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Warn(Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorOneArgumentMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Error(Format1, Arg1);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected1);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorOneArgumentMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(Format1, Arg1);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorTwoArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Error(Format2, Arg1, Arg2);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected2);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorTwoArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(Format2, Arg1, Arg2);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorThreeArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Error(Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected3);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorThreeArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorFourArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Error(Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected4);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorFourArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorFiveArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Error(Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected5);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorFiveArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorSixArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Error(Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected6);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorSixArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorSevenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Error(Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected7);
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorSevenArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes eighth arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorEightArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Error(Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected8);
    }

    /// <summary>Tests the inner logger writes eighth arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorEightArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorNineArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Error(Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected9);
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorNineArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorTenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Error(Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected10);
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorTenArgumentsMethodShouldNotWriteIfHigherLevel()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        logger.Error(Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalOneArgumentMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Fatal(Format1, Arg1);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected1);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalTwoArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Fatal(Format2, Arg1, Arg2);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected2);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalThreeArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Fatal(Format3, Arg1, Arg2, Arg3);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected3);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalFourArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Fatal(Format4, Arg1, Arg2, Arg3, Arg4);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected4);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalFiveArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Fatal(Format5, Arg1, Arg2, Arg3, Arg4, Arg5);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected5);
    }

    /// <summary>Tests the inner logger writes three arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalSixArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Fatal(Format6, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected6);
    }

    /// <summary>Tests the inner logger writes seven arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalSevenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Fatal(Format7, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected7);
    }

    /// <summary>Tests the inner logger writes eighth arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalEightArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Fatal(Format8, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected8);
    }

    /// <summary>Tests the inner logger writes nine arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalNineArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Fatal(Format9, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected9);
    }

    /// <summary>Tests the inner logger writes ten arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalTenArgumentsMethodShouldWriteMessage()
    {
        var (logger, target) = GetLogger(LogLevel.Warn);
        logger.Fatal(Format10, Arg1, Arg2, Arg3, Arg4, Arg5, Arg6, Arg7, Arg8, Arg9, Arg10);
        await Assert.That(target.Logs.Last().Message.Trim(FormatHelper.NewLine).Trim()).IsEqualTo(Expected10);
    }
}
