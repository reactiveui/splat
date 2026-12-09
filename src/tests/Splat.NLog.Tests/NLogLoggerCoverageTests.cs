// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

using Splat.Common.Test;
using Splat.NLog;

namespace Splat.Tests.Logging;

/// <summary>Tests that cover the <see cref="NLogLogger"/> Write overloads and level mapping.</summary>
[NotInParallel]
public partial class NLogLoggerCoverageTests
{
    /// <summary>A log-level value outside the defined range, used to verify out-of-range handling.</summary>
    private const int OutOfRangeLogLevel = 999;

    /// <summary>A plain message used to verify simple emission.</summary>
    private const string PlainMessage = "coverage plain message";

    /// <summary>The message carried by exceptions passed to the logger.</summary>
    private const string ExceptionMessage = "coverage boom";

    /// <summary>A single-placeholder format string.</summary>
    private const string OneArgumentFormat = "value {0}";

    /// <summary>A two-placeholder format string.</summary>
    private const string TwoArgumentFormat = "values {0} {1}";

    /// <summary>A three-placeholder format string.</summary>
    private const string ThreeArgumentFormat = "values {0} {1} {2}";

    /// <summary>The first format argument.</summary>
    private const string FirstArgument = "alpha";

    /// <summary>The second format argument.</summary>
    private const string SecondArgument = "beta";

    /// <summary>The third format argument.</summary>
    private const string ThirdArgument = "gamma";

    /// <summary>The end-relative index of the second most recent captured log entry.</summary>
    private const int SecondNewestLog = 2;

    /// <summary>The end-relative index of the third most recent captured log entry.</summary>
    private const int ThirdNewestLog = 3;

    /// <summary>Verifies the simple <see cref="NLogLogger.Write(string, LogLevel)"/> overload emits at each level.</summary>
    /// <param name="logLevel">The Splat log level under test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Arguments(LogLevel.Debug)]
    [Arguments(LogLevel.Info)]
    [Arguments(LogLevel.Warn)]
    [Arguments(LogLevel.Error)]
    [Arguments(LogLevel.Fatal)]
    public async Task WriteMessageLogLevelEmits(LogLevel logLevel)
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Write("a message", logLevel);

        await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(logLevel);
        await Assert.That(target.Logs[^1].Message.Trim()).IsEqualTo("a message");
    }

    /// <summary>Verifies the <see cref="NLogLogger.Write(Exception, string, LogLevel)"/> overload emits message and exception.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WriteExceptionMessageLogLevelEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Write(new InvalidOperationException("boom"), "with exception", LogLevel.Error);

        await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Error);
        await Assert.That(target.Logs[^1].Message).Contains("with exception");
        await Assert.That(target.Logs[^1].Message).Contains("boom");
    }

    /// <summary>Verifies the <see cref="NLogLogger.Write(string, Type, LogLevel)"/> type-based overload emits.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WriteMessageTypeLogLevelEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Write("typed message", typeof(NLogLoggerCoverageTests), LogLevel.Warn);

        await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Warn);
        await Assert.That(target.Logs[^1].Message.Trim()).IsEqualTo("typed message");
    }

    /// <summary>Verifies the <see cref="NLogLogger.Write(Exception, string, Type, LogLevel)"/> type-and-exception overload emits.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WriteExceptionMessageTypeLogLevelEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Write(new InvalidOperationException("kaboom"), "typed with exception", typeof(NLogLoggerCoverageTests), LogLevel.Fatal);

        await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Fatal);
        await Assert.That(target.Logs[^1].Message).Contains("typed with exception");
        await Assert.That(target.Logs[^1].Message).Contains("kaboom");
    }

    /// <summary>Verifies that writing below the configured minimum level emits nothing.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WriteBelowMinimumLevelDoesNotEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Error);

        logger.Write("ignored", LogLevel.Debug);

        await Assert.That(target.Logs).IsEmpty();
    }

    /// <summary>Verifies that the cached <see cref="NLogLogger.Level"/> reflects the configured minimum level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LevelReflectsConfiguredMinimum()
    {
        var (logger, _) = GetLogger(LogLevel.Warn);

        await Assert.That(logger.Level).IsEqualTo(LogLevel.Warn);
    }

    /// <summary>Verifies the IsXxxEnabled flags follow the configured minimum level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task IsEnabledFlagsFollowMinimumLevel()
    {
        var (logger, _) = GetLogger(LogLevel.Warn);

        using (Assert.Multiple())
        {
            await Assert.That(logger.IsDebugEnabled).IsFalse();
            await Assert.That(logger.IsInfoEnabled).IsFalse();
            await Assert.That(logger.IsWarnEnabled).IsTrue();
            await Assert.That(logger.IsErrorEnabled).IsTrue();
            await Assert.That(logger.IsFatalEnabled).IsTrue();
        }
    }

    /// <summary>Verifies that an unknown <see cref="LogLevel"/> value throws when mapped.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WriteUnknownLogLevelThrows()
    {
        var (logger, _) = GetLogger(LogLevel.Debug);

        await Assert.That(() => logger.Write("bad", (LogLevel)OutOfRangeLogLevel)).Throws<ArgumentOutOfRangeException>();
    }

    /// <summary>Verifies that disposing the logger does not throw.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeDoesNotThrow()
    {
        var (logger, _) = GetLogger(LogLevel.Debug);

        await Assert.That(() => logger.Dispose()).ThrowsNothing();
    }

    /// <summary>Verifies that the constructor throws when given a null inner logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorNullInnerThrows() =>
        await Assert.That(static () => new NLogLogger(NullArgument.Of<global::NLog.Logger>(null))).Throws<ArgumentNullException>();

    /// <summary>Verifies the format-provider value overload emits at debug level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugFormatProviderValueEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        object value = PlainMessage;

        logger.Debug(CultureInfo.InvariantCulture, value);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^1].Message.Trim()).IsEqualTo(PlainMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Debug);
        }
    }

    /// <summary>Verifies the exception-and-message overload emits for both a supplied and a null message.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionMessageEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var exception = new InvalidOperationException(ExceptionMessage);

        logger.Debug(exception, PlainMessage);
        logger.Debug(exception, (string?)null);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^SecondNewestLog].LogLevel).IsEqualTo(LogLevel.Debug);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Debug);
        }
    }

    /// <summary>Verifies the exception-and-function overload emits when debug is enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionFuncEmitsWhenEnabled()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.Debug(new InvalidOperationException(ExceptionMessage), () =>
        {
            invoked = true;
            return PlainMessage;
        });

        using (Assert.Multiple())
        {
            await Assert.That(invoked).IsTrue();
            await Assert.That(target.Logs[^1].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Debug);
        }
    }

    /// <summary>Verifies the exception-and-function overload skips work when debug is disabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionFuncDoesNotEmitWhenDisabled()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.Debug(new InvalidOperationException(ExceptionMessage), () =>
        {
            invoked = true;
            return PlainMessage;
        });

        using (Assert.Multiple())
        {
            await Assert.That(invoked).IsFalse();
            await Assert.That(target.Logs).IsEmpty();
        }
    }

    /// <summary>Verifies the params-array message overloads emit at debug level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugMessageArgsEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        object[] args = [FirstArgument, SecondArgument];

        // Invoke the invariant-culture params overload through a delegate so the call site does not require a format provider.
        Action<string, object[]> emit = logger.Debug;
        emit(TwoArgumentFormat, args);
        logger.Debug<NLogLoggerCoverageTests>(TwoArgumentFormat, args);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(FirstArgument);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(SecondArgument);
            await Assert.That(target.Logs[^SecondNewestLog].LogLevel).IsEqualTo(LogLevel.Debug);
            await Assert.That(target.Logs[^1].Message).Contains(FirstArgument);
            await Assert.That(target.Logs[^1].Message).Contains(SecondArgument);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Debug);
        }
    }

    /// <summary>Verifies the strongly-typed format-provider argument overloads emit at debug level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugFormatProviderArgumentsEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Debug(CultureInfo.InvariantCulture, OneArgumentFormat, FirstArgument);
        logger.Debug(CultureInfo.InvariantCulture, TwoArgumentFormat, FirstArgument, SecondArgument);
        logger.Debug(CultureInfo.InvariantCulture, ThreeArgumentFormat, FirstArgument, SecondArgument, ThirdArgument);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^ThirdNewestLog].Message).Contains(FirstArgument);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(SecondArgument);
            await Assert.That(target.Logs[^1].Message).Contains(ThirdArgument);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Debug);
        }
    }

    /// <summary>Verifies the obsolete debug-exception message overload emits for both a supplied and a null message.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionMessageEmitsOverload()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var exception = new InvalidOperationException(ExceptionMessage);

        logger.DebugException(PlainMessage, exception);
        logger.DebugException((string?)null, exception);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Debug);
        }
    }

    /// <summary>Verifies the obsolete debug-exception function overload emits when debug is enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionFuncEmitsWhenEnabledOverload()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.DebugException(
            () =>
            {
                invoked = true;
                return PlainMessage;
            },
            new InvalidOperationException(ExceptionMessage));

        using (Assert.Multiple())
        {
            await Assert.That(invoked).IsTrue();
            await Assert.That(target.Logs[^1].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Debug);
        }
    }

    /// <summary>Verifies the obsolete debug-exception function overload skips work when debug is disabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugExceptionFuncDoesNotEmitWhenDisabledOverload()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.DebugException(
            () =>
            {
                invoked = true;
                return PlainMessage;
            },
            new InvalidOperationException(ExceptionMessage));

        using (Assert.Multiple())
        {
            await Assert.That(invoked).IsFalse();
            await Assert.That(target.Logs).IsEmpty();
        }
    }

    /// <summary>Verifies the format-provider value overload emits at info level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoFormatProviderValueEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        object value = PlainMessage;

        logger.Info(CultureInfo.InvariantCulture, value);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^1].Message.Trim()).IsEqualTo(PlainMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Info);
        }
    }

    /// <summary>Verifies the exception-and-message overload emits for both a supplied and a null message.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionMessageEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var exception = new InvalidOperationException(ExceptionMessage);

        logger.Info(exception, PlainMessage);
        logger.Info(exception, (string?)null);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^SecondNewestLog].LogLevel).IsEqualTo(LogLevel.Info);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Info);
        }
    }

    /// <summary>Verifies the exception-and-function overload emits when info is enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionFuncEmitsWhenEnabled()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.Info(new InvalidOperationException(ExceptionMessage), () =>
        {
            invoked = true;
            return PlainMessage;
        });

        using (Assert.Multiple())
        {
            await Assert.That(invoked).IsTrue();
            await Assert.That(target.Logs[^1].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Info);
        }
    }

    /// <summary>Verifies the exception-and-function overload skips work when info is disabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionFuncDoesNotEmitWhenDisabled()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.Info(new InvalidOperationException(ExceptionMessage), () =>
        {
            invoked = true;
            return PlainMessage;
        });

        using (Assert.Multiple())
        {
            await Assert.That(invoked).IsFalse();
            await Assert.That(target.Logs).IsEmpty();
        }
    }

    /// <summary>Verifies the params-array message overloads emit at info level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoMessageArgsEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        object[] args = [FirstArgument, SecondArgument];

        // Invoke the invariant-culture params overload through a delegate so the call site does not require a format provider.
        Action<string, object[]> emit = logger.Info;
        emit(TwoArgumentFormat, args);
        logger.Info<NLogLoggerCoverageTests>(TwoArgumentFormat, args);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(FirstArgument);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(SecondArgument);
            await Assert.That(target.Logs[^SecondNewestLog].LogLevel).IsEqualTo(LogLevel.Info);
            await Assert.That(target.Logs[^1].Message).Contains(FirstArgument);
            await Assert.That(target.Logs[^1].Message).Contains(SecondArgument);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Info);
        }
    }

    /// <summary>Verifies the strongly-typed format-provider argument overloads emit at info level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoFormatProviderArgumentsEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Info(CultureInfo.InvariantCulture, OneArgumentFormat, FirstArgument);
        logger.Info(CultureInfo.InvariantCulture, TwoArgumentFormat, FirstArgument, SecondArgument);
        logger.Info(CultureInfo.InvariantCulture, ThreeArgumentFormat, FirstArgument, SecondArgument, ThirdArgument);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^ThirdNewestLog].Message).Contains(FirstArgument);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(SecondArgument);
            await Assert.That(target.Logs[^1].Message).Contains(ThirdArgument);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Info);
        }
    }

    /// <summary>Verifies the obsolete info-exception message overload emits for both a supplied and a null message.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionMessageEmitsOverload()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var exception = new InvalidOperationException(ExceptionMessage);

        logger.InfoException(PlainMessage, exception);
        logger.InfoException((string?)null, exception);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Info);
        }
    }

    /// <summary>Verifies the obsolete info-exception function overload emits when info is enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionFuncEmitsWhenEnabledOverload()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.InfoException(
            () =>
            {
                invoked = true;
                return PlainMessage;
            },
            new InvalidOperationException(ExceptionMessage));

        using (Assert.Multiple())
        {
            await Assert.That(invoked).IsTrue();
            await Assert.That(target.Logs[^1].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Info);
        }
    }

    /// <summary>Verifies the obsolete info-exception function overload skips work when info is disabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoExceptionFuncDoesNotEmitWhenDisabledOverload()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.InfoException(
            () =>
            {
                invoked = true;
                return PlainMessage;
            },
            new InvalidOperationException(ExceptionMessage));

        using (Assert.Multiple())
        {
            await Assert.That(invoked).IsFalse();
            await Assert.That(target.Logs).IsEmpty();
        }
    }

    /// <summary>Verifies the format-provider value overload emits at warn level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnFormatProviderValueEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        object value = PlainMessage;

        logger.Warn(CultureInfo.InvariantCulture, value);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^1].Message.Trim()).IsEqualTo(PlainMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Warn);
        }
    }

    /// <summary>Verifies the exception-and-message overload emits for both a supplied and a null message.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionMessageEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var exception = new InvalidOperationException(ExceptionMessage);

        logger.Warn(exception, PlainMessage);
        logger.Warn(exception, (string?)null);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^SecondNewestLog].LogLevel).IsEqualTo(LogLevel.Warn);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Warn);
        }
    }

    /// <summary>Verifies the exception-and-function overload emits when warn is enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionFuncEmitsWhenEnabled()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.Warn(new InvalidOperationException(ExceptionMessage), () =>
        {
            invoked = true;
            return PlainMessage;
        });

        using (Assert.Multiple())
        {
            await Assert.That(invoked).IsTrue();
            await Assert.That(target.Logs[^1].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Warn);
        }
    }

    /// <summary>Verifies the exception-and-function overload skips work when warn is disabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionFuncDoesNotEmitWhenDisabled()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.Warn(new InvalidOperationException(ExceptionMessage), () =>
        {
            invoked = true;
            return PlainMessage;
        });

        using (Assert.Multiple())
        {
            await Assert.That(invoked).IsFalse();
            await Assert.That(target.Logs).IsEmpty();
        }
    }

    /// <summary>Verifies the params-array message overloads emit at warn level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnMessageArgsEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        object[] args = [FirstArgument, SecondArgument];

        // Invoke the invariant-culture params overload through a delegate so the call site does not require a format provider.
        Action<string, object[]> emit = logger.Warn;
        emit(TwoArgumentFormat, args);
        logger.Warn<NLogLoggerCoverageTests>(TwoArgumentFormat, args);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(FirstArgument);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(SecondArgument);
            await Assert.That(target.Logs[^SecondNewestLog].LogLevel).IsEqualTo(LogLevel.Warn);
            await Assert.That(target.Logs[^1].Message).Contains(FirstArgument);
            await Assert.That(target.Logs[^1].Message).Contains(SecondArgument);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Warn);
        }
    }

    /// <summary>Verifies the strongly-typed format-provider argument overloads emit at warn level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnFormatProviderArgumentsEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Warn(CultureInfo.InvariantCulture, OneArgumentFormat, FirstArgument);
        logger.Warn(CultureInfo.InvariantCulture, TwoArgumentFormat, FirstArgument, SecondArgument);
        logger.Warn(CultureInfo.InvariantCulture, ThreeArgumentFormat, FirstArgument, SecondArgument, ThirdArgument);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^ThirdNewestLog].Message).Contains(FirstArgument);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(SecondArgument);
            await Assert.That(target.Logs[^1].Message).Contains(ThirdArgument);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Warn);
        }
    }

    /// <summary>Verifies the obsolete warn-exception message overload emits for both a supplied and a null message.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionMessageEmitsOverload()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var exception = new InvalidOperationException(ExceptionMessage);

        logger.WarnException(PlainMessage, exception);
        logger.WarnException((string?)null, exception);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Warn);
        }
    }

    /// <summary>Verifies the obsolete warn-exception function overload emits when warn is enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionFuncEmitsWhenEnabledOverload()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.WarnException(
            () =>
            {
                invoked = true;
                return PlainMessage;
            },
            new InvalidOperationException(ExceptionMessage));

        using (Assert.Multiple())
        {
            await Assert.That(invoked).IsTrue();
            await Assert.That(target.Logs[^1].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Warn);
        }
    }
}
