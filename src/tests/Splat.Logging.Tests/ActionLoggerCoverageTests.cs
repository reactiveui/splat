// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Common.Test;

namespace Splat.Tests.Logging;

/// <summary>Coverage tests for the <see cref="ActionLogger"/> class.</summary>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2201:Do not raise reserved exception types", Justification = "Deliberate usage of Exception for testing")]
public class ActionLoggerCoverageTests
{
    /// <summary>The message written and asserted on by the logger tests.</summary>
    private const string TestMessage = "This is a test.";

    /// <summary>Test that the Level property is settable and gettable.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LevelShouldBeSettable()
    {
        var logger = new ActionLogger(
            NullArgument.Of<Action<string, LogLevel>>(null),
            NullArgument.Of<Action<string, Type, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null))
        { Level = LogLevel.Warn };

        await Assert.That(logger.Level).IsEqualTo(LogLevel.Warn);
    }

    /// <summary>Test that the simple Write overload invokes the no-type action.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WriteMessageInvokesNoTypeAction()
    {
        string? message = null;
        LogLevel? level = null;
        var logger = new ActionLogger(
            (m, l) =>
            {
                message = m;
                level = l;
            },
            NullArgument.Of<Action<string, Type, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null));

        logger.Write(TestMessage, LogLevel.Info);

        using (Assert.Multiple())
        {
            await Assert.That(message).IsEqualTo(TestMessage);
            await Assert.That(level).IsEqualTo(LogLevel.Info);
        }
    }

    /// <summary>Test that the typed Write overload invokes the with-type action.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WriteMessageWithTypeInvokesWithTypeAction()
    {
        string? message = null;
        Type? type = null;
        LogLevel? level = null;
        var logger = new ActionLogger(
            NullArgument.Of<Action<string, LogLevel>>(null),
            (m, t, l) =>
            {
                message = m;
                type = t;
                level = l;
            },
            NullArgument.Of<Action<Exception, string, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null));

        logger.Write(TestMessage, typeof(ActionLoggerCoverageTests), LogLevel.Warn);

        using (Assert.Multiple())
        {
            await Assert.That(message).IsEqualTo(TestMessage);
            await Assert.That(type).IsEqualTo(typeof(ActionLoggerCoverageTests));
            await Assert.That(level).IsEqualTo(LogLevel.Warn);
        }
    }

    /// <summary>Test that the exception Write overload invokes the no-type-with-exception action.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WriteExceptionMessageInvokesNoTypeExceptionAction()
    {
        Exception? captured = null;
        string? message = null;
        LogLevel? level = null;
        var expected = new Exception("boom");
        var logger = new ActionLogger(
            NullArgument.Of<Action<string, LogLevel>>(null),
            NullArgument.Of<Action<string, Type, LogLevel>>(null),
            (e, m, l) =>
            {
                captured = e;
                message = m;
                level = l;
            },
            NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null));

        logger.Write(expected, TestMessage, LogLevel.Error);

        using (Assert.Multiple())
        {
            await Assert.That(captured).IsSameReferenceAs(expected);
            await Assert.That(message).IsEqualTo(TestMessage);
            await Assert.That(level).IsEqualTo(LogLevel.Error);
        }
    }

    /// <summary>Test that the typed exception Write overload invokes the with-type-and-exception action.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WriteExceptionMessageWithTypeInvokesWithTypeExceptionAction()
    {
        Exception? captured = null;
        string? message = null;
        Type? type = null;
        LogLevel? level = null;
        var expected = new Exception("boom");
        var logger = new ActionLogger(
            NullArgument.Of<Action<string, LogLevel>>(null),
            NullArgument.Of<Action<string, Type, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, LogLevel>>(null),
            (e, m, t, l) =>
            {
                captured = e;
                message = m;
                type = t;
                level = l;
            });

        logger.Write(expected, TestMessage, typeof(ActionLoggerCoverageTests), LogLevel.Fatal);

        using (Assert.Multiple())
        {
            await Assert.That(captured).IsSameReferenceAs(expected);
            await Assert.That(message).IsEqualTo(TestMessage);
            await Assert.That(type).IsEqualTo(typeof(ActionLoggerCoverageTests));
            await Assert.That(level).IsEqualTo(LogLevel.Fatal);
        }
    }

    /// <summary>Test that Write overloads do not throw when the backing actions are null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WriteWithNullActionsShouldNotThrow()
    {
        var logger = new ActionLogger(
            NullArgument.Of<Action<string, LogLevel>>(null),
            NullArgument.Of<Action<string, Type, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null));

        await Assert.That(() =>
        {
            logger.Write(TestMessage, LogLevel.Debug);
            logger.Write(TestMessage, typeof(ActionLoggerCoverageTests), LogLevel.Debug);
            logger.Write(new("boom"), TestMessage, LogLevel.Debug);
            logger.Write(new("boom"), TestMessage, typeof(ActionLoggerCoverageTests), LogLevel.Debug);
        }).ThrowsNothing();
    }
}
