// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

using NLog;
using NLog.Config;
using NLog.Targets;

using Splat.NLog;

namespace Splat.Tests.Logging;

/// <summary>Further tests that cover the <see cref="NLogLogger"/> Write overloads and level mapping.</summary>
public partial class NLogLoggerCoverageTests
{
    /// <summary>Verifies the obsolete warn-exception function overload skips work when warn is disabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnExceptionFuncDoesNotEmitWhenDisabledOverload()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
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
            await Assert.That(invoked).IsFalse();
            await Assert.That(target.Logs).IsEmpty();
        }
    }

    /// <summary>Verifies the format-provider value overload emits at error level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorFormatProviderValueEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        object value = PlainMessage;

        logger.Error(CultureInfo.InvariantCulture, value);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^1].Message.Trim()).IsEqualTo(PlainMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Error);
        }
    }

    /// <summary>Verifies the exception-and-message overload emits for both a supplied and a null message.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionMessageEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var exception = new InvalidOperationException(ExceptionMessage);

        logger.Error(exception, PlainMessage);
        logger.Error(exception, (string?)null);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^SecondNewestLog].LogLevel).IsEqualTo(LogLevel.Error);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Error);
        }
    }

    /// <summary>Verifies the exception-and-function overload emits when error is enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionFuncEmitsWhenEnabled()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.Error(new InvalidOperationException(ExceptionMessage), () =>
        {
            invoked = true;
            return PlainMessage;
        });

        using (Assert.Multiple())
        {
            await Assert.That(invoked).IsTrue();
            await Assert.That(target.Logs[^1].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Error);
        }
    }

    /// <summary>Verifies the exception-and-function overload skips work when error is disabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionFuncDoesNotEmitWhenDisabled()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.Error(new InvalidOperationException(ExceptionMessage), () =>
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

    /// <summary>Verifies the params-array message overloads emit at error level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorMessageArgsEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        object[] args = [FirstArgument, SecondArgument];

        // Invoke the invariant-culture params overload through a delegate so the call site does not require a format provider.
        Action<string, object[]> emit = logger.Error;
        emit(TwoArgumentFormat, args);
        logger.Error<NLogLoggerCoverageTests>(TwoArgumentFormat, args);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(FirstArgument);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(SecondArgument);
            await Assert.That(target.Logs[^SecondNewestLog].LogLevel).IsEqualTo(LogLevel.Error);
            await Assert.That(target.Logs[^1].Message).Contains(FirstArgument);
            await Assert.That(target.Logs[^1].Message).Contains(SecondArgument);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Error);
        }
    }

    /// <summary>Verifies the strongly-typed format-provider argument overloads emit at error level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorFormatProviderArgumentsEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Error(CultureInfo.InvariantCulture, OneArgumentFormat, FirstArgument);
        logger.Error(CultureInfo.InvariantCulture, TwoArgumentFormat, FirstArgument, SecondArgument);
        logger.Error(CultureInfo.InvariantCulture, ThreeArgumentFormat, FirstArgument, SecondArgument, ThirdArgument);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^ThirdNewestLog].Message).Contains(FirstArgument);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(SecondArgument);
            await Assert.That(target.Logs[^1].Message).Contains(ThirdArgument);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Error);
        }
    }

    /// <summary>Verifies the obsolete error-exception message overload emits for both a supplied and a null message.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionMessageEmitsOverload()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var exception = new InvalidOperationException(ExceptionMessage);

        logger.ErrorException(PlainMessage, exception);
        logger.ErrorException((string?)null, exception);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Error);
        }
    }

    /// <summary>Verifies the obsolete error-exception function overload emits when error is enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionFuncEmitsWhenEnabledOverload()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.ErrorException(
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
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Error);
        }
    }

    /// <summary>Verifies the obsolete error-exception function overload skips work when error is disabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorExceptionFuncDoesNotEmitWhenDisabledOverload()
    {
        var (logger, target) = GetLogger(LogLevel.Fatal);
        var invoked = false;

        logger.ErrorException(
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

    /// <summary>Verifies the format-provider value overload emits at fatal level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalFormatProviderValueEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        object value = PlainMessage;

        logger.Fatal(CultureInfo.InvariantCulture, value);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^1].Message.Trim()).IsEqualTo(PlainMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Fatal);
        }
    }

    /// <summary>Verifies the exception-and-message overload emits for both a supplied and a null message.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionMessageEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var exception = new InvalidOperationException(ExceptionMessage);

        logger.Fatal(exception, PlainMessage);
        logger.Fatal(exception, (string?)null);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^SecondNewestLog].LogLevel).IsEqualTo(LogLevel.Fatal);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Fatal);
        }
    }

    /// <summary>Verifies the exception-and-function overload emits when fatal is enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionFuncEmitsWhenEnabled()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.Fatal(new InvalidOperationException(ExceptionMessage), () =>
        {
            invoked = true;
            return PlainMessage;
        });

        using (Assert.Multiple())
        {
            await Assert.That(invoked).IsTrue();
            await Assert.That(target.Logs[^1].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Fatal);
        }
    }

    /// <summary>Verifies the exception-and-function overload skips work when fatal is disabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionFuncDoesNotEmitWhenDisabled()
    {
        var (logger, target) = GetLoggerWithFatalDisabled();
        var invoked = false;

        logger.Fatal(new InvalidOperationException(ExceptionMessage), () =>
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

    /// <summary>Verifies the plain-function overload skips work when fatal is disabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalFuncDoesNotEmitWhenDisabled()
    {
        var (logger, target) = GetLoggerWithFatalDisabled();
        var invoked = false;

        logger.Fatal(() =>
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

    /// <summary>Verifies the typed plain-function overload skips work when fatal is disabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalGenericFuncDoesNotEmitWhenDisabled()
    {
        var (logger, target) = GetLoggerWithFatalDisabled();
        var invoked = false;

        logger.Fatal<NLogLoggerCoverageTests>(() =>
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

    /// <summary>Verifies the params-array message overloads emit at fatal level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalMessageArgsEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        object[] args = [FirstArgument, SecondArgument];

        // Invoke the invariant-culture params overload through a delegate so the call site does not require a format provider.
        Action<string, object[]> emit = logger.Fatal;
        emit(TwoArgumentFormat, args);
        logger.Fatal<NLogLoggerCoverageTests>(TwoArgumentFormat, args);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(FirstArgument);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(SecondArgument);
            await Assert.That(target.Logs[^SecondNewestLog].LogLevel).IsEqualTo(LogLevel.Fatal);
            await Assert.That(target.Logs[^1].Message).Contains(FirstArgument);
            await Assert.That(target.Logs[^1].Message).Contains(SecondArgument);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Fatal);
        }
    }

    /// <summary>Verifies the strongly-typed format-provider argument overloads emit at fatal level.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalFormatProviderArgumentsEmit()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Fatal(CultureInfo.InvariantCulture, OneArgumentFormat, FirstArgument);
        logger.Fatal(CultureInfo.InvariantCulture, TwoArgumentFormat, FirstArgument, SecondArgument);
        logger.Fatal(CultureInfo.InvariantCulture, ThreeArgumentFormat, FirstArgument, SecondArgument, ThirdArgument);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^ThirdNewestLog].Message).Contains(FirstArgument);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(SecondArgument);
            await Assert.That(target.Logs[^1].Message).Contains(ThirdArgument);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Fatal);
        }
    }

    /// <summary>Verifies the obsolete fatal-exception message overload emits for both a supplied and a null message.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionMessageEmitsOverload()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var exception = new InvalidOperationException(ExceptionMessage);

        logger.FatalException(PlainMessage, exception);
        logger.FatalException((string?)null, exception);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(PlainMessage);
            await Assert.That(target.Logs[^SecondNewestLog].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].Message).Contains(ExceptionMessage);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Fatal);
        }
    }

    /// <summary>Verifies the obsolete fatal-exception function overload emits when fatal is enabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionFuncEmitsWhenEnabledOverload()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);
        var invoked = false;

        logger.FatalException(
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
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Fatal);
        }
    }

    /// <summary>Verifies the obsolete fatal-exception function overload skips work when fatal is disabled.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalExceptionFuncDoesNotEmitWhenDisabledOverload()
    {
        var (logger, target) = GetLoggerWithFatalDisabled();
        var invoked = false;

        logger.FatalException(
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

    /// <summary>Verifies the debug message overloads emit an empty string when given a null message.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DebugNullMessageEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Debug((string?)null);
        logger.Debug<NLogLoggerCoverageTests>((string?)null);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message.Trim()).IsEqualTo(string.Empty);
            await Assert.That(target.Logs[^SecondNewestLog].LogLevel).IsEqualTo(LogLevel.Debug);
            await Assert.That(target.Logs[^1].Message.Trim()).IsEqualTo(string.Empty);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Debug);
        }
    }

    /// <summary>Verifies the info message overloads emit an empty string when given a null message.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InfoNullMessageEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Info((string?)null);
        logger.Info<NLogLoggerCoverageTests>((string?)null);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message.Trim()).IsEqualTo(string.Empty);
            await Assert.That(target.Logs[^SecondNewestLog].LogLevel).IsEqualTo(LogLevel.Info);
            await Assert.That(target.Logs[^1].Message.Trim()).IsEqualTo(string.Empty);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Info);
        }
    }

    /// <summary>Verifies the warn message overloads emit an empty string when given a null message.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task WarnNullMessageEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Warn((string?)null);
        logger.Warn<NLogLoggerCoverageTests>((string?)null);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message.Trim()).IsEqualTo(string.Empty);
            await Assert.That(target.Logs[^SecondNewestLog].LogLevel).IsEqualTo(LogLevel.Warn);
            await Assert.That(target.Logs[^1].Message.Trim()).IsEqualTo(string.Empty);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Warn);
        }
    }

    /// <summary>Verifies the error message overloads emit an empty string when given a null message.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ErrorNullMessageEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Error((string?)null);
        logger.Error<NLogLoggerCoverageTests>((string?)null);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message.Trim()).IsEqualTo(string.Empty);
            await Assert.That(target.Logs[^SecondNewestLog].LogLevel).IsEqualTo(LogLevel.Error);
            await Assert.That(target.Logs[^1].Message.Trim()).IsEqualTo(string.Empty);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Error);
        }
    }

    /// <summary>Verifies the fatal message overloads emit an empty string when given a null message.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task FatalNullMessageEmits()
    {
        var (logger, target) = GetLogger(LogLevel.Debug);

        logger.Fatal((string?)null);
        logger.Fatal<NLogLoggerCoverageTests>((string?)null);

        using (Assert.Multiple())
        {
            await Assert.That(target.Logs[^SecondNewestLog].Message.Trim()).IsEqualTo(string.Empty);
            await Assert.That(target.Logs[^SecondNewestLog].LogLevel).IsEqualTo(LogLevel.Fatal);
            await Assert.That(target.Logs[^1].Message.Trim()).IsEqualTo(string.Empty);
            await Assert.That(target.Logs[^1].LogLevel).IsEqualTo(LogLevel.Fatal);
        }
    }

    /// <summary>Creates an <see cref="NLogLogger"/> backed by a capturing in-memory target.</summary>
    /// <param name="minimumLogLevel">The minimum Splat log level to configure.</param>
    /// <returns>The configured logger and its capture target.</returns>
    private static (NLogLogger Logger, MemoryTargetWrapper Target) GetLogger(LogLevel minimumLogLevel)
    {
        var configuration = new LoggingConfiguration();

        var errorTarget = new MemoryTargetWrapper { Layout = "${message} ${exception:format=tostring}", };

        configuration.AddTarget(errorTarget);
        var errorLoggingRule = new LoggingRule("*", MapSplat2NLog(minimumLogLevel), errorTarget);
        configuration.LoggingRules.Add(errorLoggingRule);

        LogManager.Configuration = configuration;

        return (new NLogLogger(LogManager.GetCurrentClassLogger()), errorTarget);
    }

    /// <summary>Creates an <see cref="NLogLogger"/> whose configuration enables every level except fatal.</summary>
    /// <returns>The configured logger and its capture target.</returns>
    private static (NLogLogger Logger, MemoryTargetWrapper Target) GetLoggerWithFatalDisabled()
    {
        var configuration = new LoggingConfiguration();

        var errorTarget = new MemoryTargetWrapper { Layout = "${message} ${exception:format=tostring}", };

        configuration.AddTarget(errorTarget);
        var loggingRule = new LoggingRule("*", global::NLog.LogLevel.Debug, global::NLog.LogLevel.Error, errorTarget);
        configuration.LoggingRules.Add(loggingRule);

        LogManager.Configuration = configuration;

        return (new NLogLogger(LogManager.GetCurrentClassLogger()), errorTarget);
    }

    /// <summary>Mappings of Splat log levels to equivalent NLog log levels.</summary>
    /// <param name="key">The key to map.</param>
    /// <returns>The mapped value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the key has no mapping.</exception>
    private static global::NLog.LogLevel MapSplat2NLog(LogLevel key)
    {
        if (key == LogLevel.Debug)
        {
            return global::NLog.LogLevel.Debug;
        }

        if (key == LogLevel.Error)
        {
            return global::NLog.LogLevel.Error;
        }

        if (key == LogLevel.Warn)
        {
            return global::NLog.LogLevel.Warn;
        }

        if (key == LogLevel.Fatal)
        {
            return global::NLog.LogLevel.Fatal;
        }

        if (key == LogLevel.Info)
        {
            return global::NLog.LogLevel.Info;
        }

        throw new ArgumentOutOfRangeException(nameof(key));
    }

    /// <summary>An NLog target that captures rendered log events for assertions.</summary>
    private sealed class MemoryTargetWrapper : TargetWithLayout
    {
        /// <summary>The captured log entries.</summary>
        private readonly List<(LogLevel LogLevel, string Message)> _logs = [];

        /// <summary>Initializes a new instance of the <see cref="MemoryTargetWrapper"/> class.</summary>
        public MemoryTargetWrapper() => Name = "coverage wrapper";

        /// <summary>Gets the captured log entries.</summary>
        public IReadOnlyList<(LogLevel LogLevel, string Message)> Logs => _logs;

        /// <summary>Renders the logging event message and records it.</summary>
        /// <param name="logEvent">The logging event.</param>
        protected override void Write(LogEventInfo logEvent) => _logs.Add((MapNlog2Splat(logEvent.Level), RenderLogEvent(Layout, logEvent)));

        /// <summary>Mappings of NLog log levels to equivalent Splat log levels.</summary>
        /// <param name="key">The key to map.</param>
        /// <returns>The mapped value.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the key has no mapping.</exception>
        private static LogLevel MapNlog2Splat(global::NLog.LogLevel key)
        {
            if (Equals(key, global::NLog.LogLevel.Debug))
            {
                return LogLevel.Debug;
            }

            if (Equals(key, global::NLog.LogLevel.Error))
            {
                return LogLevel.Error;
            }

            if (Equals(key, global::NLog.LogLevel.Warn))
            {
                return LogLevel.Warn;
            }

            if (Equals(key, global::NLog.LogLevel.Fatal))
            {
                return LogLevel.Fatal;
            }

            if (Equals(key, global::NLog.LogLevel.Info))
            {
                return LogLevel.Info;
            }

            throw new ArgumentOutOfRangeException(nameof(key));
        }
    }
}
