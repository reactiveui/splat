// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Common.Test;
using Splat.Tests.Mocks;

using static Splat.Tests.Logging.LoggerTestConstants;

namespace Splat.Tests.Logging;

/// <summary>Unit tests for the <see cref="ActionLogger"/> class.</summary>
public class ActionLoggerTests
{
    /// <summary>Test to make sure the message writes.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WriteShouldEmitMessage()
    {
        string? passedMessage = null;
        LogLevel? passedLevel = null;

        var logger = new ActionLogger(
            (message, level) =>
            {
                passedMessage = message;
                passedLevel = level;
            },
            NullArgument.Of<Action<string, Type, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null));

        var fullLogger = new WrappingFullLogger(logger);

        fullLogger.Write(TestMessage, LogLevel.Debug);

        using (Assert.Multiple())
        {
            await Assert.That(passedMessage).IsEqualTo(TestMessage);
            await Assert.That(passedLevel).IsEqualTo(LogLevel.Debug);
        }
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugWithGenericTypeShouldEmitMessageAndType()
    {
        string? passedMessage = null;
        LogLevel? passedLevel = null;
        Type? passedType = null;

        var logger = new ActionLogger(
            NullArgument.Of<Action<string, LogLevel>>(null),
            (message, type, level) =>
            {
                passedMessage = message;
                passedType = type;
                passedLevel = level;
            },
            NullArgument.Of<Action<Exception, string, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null));

        var fullLogger = new WrappingFullLogger(logger);

        fullLogger.Debug<DummyObjectClass1>(TestMessage);

        using (Assert.Multiple())
        {
            await Assert.That(passedMessage).IsEqualTo(TestMessage);
            await Assert.That(passedLevel).IsEqualTo(LogLevel.Debug);
            await Assert.That(passedType).IsEqualTo(typeof(DummyObjectClass1));
        }
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugWithGenericTypeShouldEmitMessageAndTypeProvided()
    {
        string? passedMessage = null;
        LogLevel? passedLevel = null;
        Type? passedType = null;

        var logger = new ActionLogger(
            NullArgument.Of<Action<string, LogLevel>>(null),
            (message, type, level) =>
            {
                passedMessage = message;
                passedType = type;
                passedLevel = level;
            },
            NullArgument.Of<Action<Exception, string, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null));

        var fullLogger = new WrappingFullLogger(logger);

        fullLogger.Debug<DummyObjectClass2>(TestMessage);

        using (Assert.Multiple())
        {
            await Assert.That(passedMessage).IsEqualTo(TestMessage);
            await Assert.That(passedLevel).IsEqualTo(LogLevel.Debug);
            await Assert.That(passedType).IsEqualTo(typeof(DummyObjectClass2));
        }
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoWithGenericTypeShouldEmitMessageAndType()
    {
        string? passedMessage = null;
        LogLevel? passedLevel = null;
        Type? passedType = null;

        var logger = new ActionLogger(
            NullArgument.Of<Action<string, LogLevel>>(null),
            (message, type, level) =>
            {
                passedMessage = message;
                passedType = type;
                passedLevel = level;
            },
            NullArgument.Of<Action<Exception, string, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null));

        var fullLogger = new WrappingFullLogger(logger);

        fullLogger.Info<DummyObjectClass1>(TestMessage);

        using (Assert.Multiple())
        {
            await Assert.That(passedMessage).IsEqualTo(TestMessage);
            await Assert.That(passedLevel).IsEqualTo(LogLevel.Info);
            await Assert.That(passedType).IsEqualTo(typeof(DummyObjectClass1));
        }
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoWithGenericTypeShouldEmitMessageAndTypeProvided()
    {
        string? passedMessage = null;
        LogLevel? passedLevel = null;
        Type? passedType = null;

        var logger = new ActionLogger(
            NullArgument.Of<Action<string, LogLevel>>(null),
            (message, type, level) =>
            {
                passedMessage = message;
                passedType = type;
                passedLevel = level;
            },
            NullArgument.Of<Action<Exception, string, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null));

        var fullLogger = new WrappingFullLogger(logger);

        fullLogger.Info<DummyObjectClass2>(TestMessage);

        using (Assert.Multiple())
        {
            await Assert.That(passedMessage).IsEqualTo(TestMessage);
            await Assert.That(passedLevel).IsEqualTo(LogLevel.Info);
            await Assert.That(passedType).IsEqualTo(typeof(DummyObjectClass2));
        }
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnWithGenericTypeShouldEmitMessageAndType()
    {
        string? passedMessage = null;
        LogLevel? passedLevel = null;
        Type? passedType = null;

        var logger = new ActionLogger(
            NullArgument.Of<Action<string, LogLevel>>(null),
            (message, type, level) =>
            {
                passedMessage = message;
                passedType = type;
                passedLevel = level;
            },
            NullArgument.Of<Action<Exception, string, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null));

        var fullLogger = new WrappingFullLogger(logger);

        fullLogger.Warn<DummyObjectClass1>(TestMessage);

        using (Assert.Multiple())
        {
            await Assert.That(passedMessage).IsEqualTo(TestMessage);
            await Assert.That(passedLevel).IsEqualTo(LogLevel.Warn);
            await Assert.That(passedType).IsEqualTo(typeof(DummyObjectClass1));
        }
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnWithGenericTypeShouldEmitMessageAndTypeProvided()
    {
        string? passedMessage = null;
        LogLevel? passedLevel = null;
        Type? passedType = null;

        var logger = new ActionLogger(
            NullArgument.Of<Action<string, LogLevel>>(null),
            (message, type, level) =>
            {
                passedMessage = message;
                passedType = type;
                passedLevel = level;
            },
            NullArgument.Of<Action<Exception, string, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null));

        var fullLogger = new WrappingFullLogger(logger);

        fullLogger.Warn<DummyObjectClass2>(TestMessage);

        using (Assert.Multiple())
        {
            await Assert.That(passedMessage).IsEqualTo(TestMessage);
            await Assert.That(passedLevel).IsEqualTo(LogLevel.Warn);
            await Assert.That(passedType).IsEqualTo(typeof(DummyObjectClass2));
        }
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorWithGenericTypeShouldEmitMessageAndType()
    {
        string? passedMessage = null;
        LogLevel? passedLevel = null;
        Type? passedType = null;

        var logger = new ActionLogger(
            NullArgument.Of<Action<string, LogLevel>>(null),
            (message, type, level) =>
            {
                passedMessage = message;
                passedType = type;
                passedLevel = level;
            },
            NullArgument.Of<Action<Exception, string, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null));

        var fullLogger = new WrappingFullLogger(logger);

        fullLogger.Error<DummyObjectClass1>(TestMessage);

        using (Assert.Multiple())
        {
            await Assert.That(passedMessage).IsEqualTo(TestMessage);
            await Assert.That(passedLevel).IsEqualTo(LogLevel.Error);
            await Assert.That(passedType).IsEqualTo(typeof(DummyObjectClass1));
        }
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorWithGenericTypeShouldEmitMessageAndTypeProvided()
    {
        string? passedMessage = null;
        LogLevel? passedLevel = null;
        Type? passedType = null;

        var logger = new ActionLogger(
            NullArgument.Of<Action<string, LogLevel>>(null),
            (message, type, level) =>
            {
                passedMessage = message;
                passedType = type;
                passedLevel = level;
            },
            NullArgument.Of<Action<Exception, string, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null));

        var fullLogger = new WrappingFullLogger(logger);

        fullLogger.Error<DummyObjectClass2>(TestMessage);

        using (Assert.Multiple())
        {
            await Assert.That(passedMessage).IsEqualTo(TestMessage);
            await Assert.That(passedLevel).IsEqualTo(LogLevel.Error);
            await Assert.That(passedType).IsEqualTo(typeof(DummyObjectClass2));
        }
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalWithGenericTypeShouldEmitMessageAndType()
    {
        string? passedMessage = null;
        LogLevel? passedLevel = null;
        Type? passedType = null;

        var logger = new ActionLogger(
            NullArgument.Of<Action<string, LogLevel>>(null),
            (message, type, level) =>
            {
                passedMessage = message;
                passedType = type;
                passedLevel = level;
            },
            NullArgument.Of<Action<Exception, string, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null));

        var fullLogger = new WrappingFullLogger(logger);

        fullLogger.Fatal<DummyObjectClass1>(TestMessage);

        using (Assert.Multiple())
        {
            await Assert.That(passedMessage).IsEqualTo(TestMessage);
            await Assert.That(passedLevel).IsEqualTo(LogLevel.Fatal);
            await Assert.That(passedType).IsEqualTo(typeof(DummyObjectClass1));
        }
    }

    /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalWithGenericTypeShouldEmitMessageAndTypeProvided()
    {
        string? passedMessage = null;
        LogLevel? passedLevel = null;
        Type? passedType = null;

        var logger = new ActionLogger(
            NullArgument.Of<Action<string, LogLevel>>(null),
            (message, type, level) =>
            {
                passedMessage = message;
                passedType = type;
                passedLevel = level;
            },
            NullArgument.Of<Action<Exception, string, LogLevel>>(null),
            NullArgument.Of<Action<Exception, string, Type, LogLevel>>(null));

        var fullLogger = new WrappingFullLogger(logger);

        fullLogger.Fatal<DummyObjectClass2>(TestMessage);

        using (Assert.Multiple())
        {
            await Assert.That(passedMessage).IsEqualTo(TestMessage);
            await Assert.That(passedLevel).IsEqualTo(LogLevel.Fatal);
            await Assert.That(passedType).IsEqualTo(typeof(DummyObjectClass2));
        }
    }
}
