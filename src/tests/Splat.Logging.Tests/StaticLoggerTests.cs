// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;

using Splat.Common.Test;
using Splat.Tests.Mocks;

namespace Splat.Tests.Logging;

/// <summary>Unit Tests for the Static Logging wrapper implementation.</summary>
[ExcludeFromCodeCoverage]
[SuppressMessage(
    "StyleSharp",
    "SST2307:A generic method's type parameter appears in no parameter, so no caller can infer it",
    Justification = "T is the caller-supplied log-source type bound at compile time to the generic logger.Debug<T> overload under test; it cannot become a parameter without changing the test.")]
public sealed class StaticLoggerTests
{
    /// <summary>Test that constructor throws ArgumentNullException when passed null logger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorWithNullLoggerThrowsArgumentNullException() =>
        await Assert.That(static () => new StaticFullLogger(NullArgument.Of<IFullLogger>(null))).Throws<ArgumentNullException>();

    /// <summary>Base tests for the static logger.</summary>
    public abstract class BaseStaticLoggerTests
    {
        /// <summary>The log message used across the tests.</summary>
        private const string TestMessage = "Message";

        /// <summary>The float value passed as the third argument in the tests.</summary>
        private const float ThirdArgumentFloatValue = 2.3F;

        /// <summary>Gets the new line characters for the current environment.</summary>
        private static char[] NewLine => Environment.NewLine.ToCharArray();

        /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [Test]
        public async Task MethodWithGenericTypeShouldWriteMessageAndType()
        {
            var textLogger = new TextLogger { Level = GetLogLevel() };
            var logger = GetLogger(textLogger);

            GetMethodWithGenericTypeShouldWriteMessageAndType<DummyObjectClass1>()(logger, "This is a test.");

            await Assert.That(textLogger.Logs.Last().Message.Trim(NewLine).Trim()).IsEqualTo($"This is a test. ({nameof(GetMethodWithGenericTypeShouldWriteMessageAndType)})");
        }

        /// <summary>Test to make sure the generic type parameter is passed to the logger.</summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [Test]
        public async Task MethodWithGenericTypeShouldWriteMessageAndTypeProvided()
        {
            var textLogger = new TextLogger { Level = GetLogLevel() };
            var logger = GetLogger(textLogger);

            GetMethodWithGenericTypeShouldWriteMessageAndType<DummyObjectClass2>()(logger, "This is a test.");

            await Assert.That(textLogger.Logs.Last().Message.Trim(NewLine).Trim()).IsEqualTo($"This is a test. ({nameof(GetMethodWithGenericTypeShouldWriteMessageAndType)})");
        }

        /// <summary>Test to ensure debug writes.</summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Test]
        public Task MethodWritesMessage() =>
            Test_Write_Message(logger => GetMethodToWriteMessage()(logger, TestMessage));

        /// <summary>Test to ensure invariant culture formatted string writes.</summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Test]
        public Task MethodWritesMessageInvariantCulture() =>
            Test_Write_Message(logger => GetMethodToWriteMessageWithInvariantCulture()(logger, CultureInfo.InvariantCulture, "{0}", TestMessage));

        /// <summary>Test to ensure invariant culture formatted string writes.</summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Test]
        public Task MethodWritesMessageInvariantCultureWithGenericTwoArgs() =>
            Test_Write_Message(logger => GetMethodToWriteMessageWithInvariantCultureWithTwoGenericArgs()(logger, CultureInfo.InvariantCulture, "{0}", TestMessage, 1));

        /// <summary>Test to ensure invariant culture formatted string writes.</summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        [Test]
        public Task MethodWritesMessageInvariantCultureWithGenericThreeArgs() =>
            Test_Write_Message(logger => GetMethodToWriteMessageWithInvariantCultureWithThreeGenericArgs()(logger, CultureInfo.InvariantCulture, "{0}", TestMessage, 1, ThirdArgumentFloatValue));

        /// <summary>Test to ensure debug writes.</summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [Test]
        public async Task MethodWritesExceptionAndMessage()
        {
            var staticLogger = GetLogger(GetLogLevel());
            GetMethodToWriteExceptionAndMessage()(staticLogger, new ArgumentException("TEST"), TestMessage);
            await Task.CompletedTask;
        }

        /// <summary>Test to ensure writes method works.</summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [Test]
        public async Task DirectWriteAtLevelMessage()
        {
            var staticLogger = GetLogger(GetLogLevel());
            staticLogger.Write(TestMessage, GetLogLevel());
            await Task.CompletedTask;
        }

        /// <summary>Test to ensure writes method works.</summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [Test]
        public async Task DirectWriteAtLevelMessageAndType()
        {
            var staticLogger = GetLogger(GetLogLevel());
            staticLogger.Write(TestMessage, typeof(DummyObjectClass1), GetLogLevel());
            await Task.CompletedTask;
        }

        /// <summary>Test to ensure writes method works.</summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [Test]
        public async Task DirectWriteAtLevelMessageAndException()
        {
            var staticLogger = GetLogger(GetLogLevel());
            var exception = new InvalidOperationException("bleh");
            staticLogger.Write(exception, TestMessage, GetLogLevel());
            await Task.CompletedTask;
        }

        /// <summary>Test to ensure writes method works.</summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [Test]
        public async Task DirectWriteAtLevelMessageExceptionAndType()
        {
            var staticLogger = GetLogger(GetLogLevel());
            var exception = new InvalidOperationException("bleh");
            staticLogger.Write(exception, TestMessage, typeof(DummyObjectClass1), GetLogLevel());
            await Task.CompletedTask;
        }

        /// <summary>Test to make sure the message writes.</summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        [Test]
        public async Task LoggerLevelAtBoundaryShouldBeCorrect()
        {
            var level = GetLogLevel();
            var logger = GetLogger(level);

            await Assert.That(logger.Level).IsEqualTo(level);
        }

        /// <summary>Gets the logger action for Write with a generic type.</summary>
        /// <typeparam name="T">The generic type to log.</typeparam>
        /// <returns>Action to call.</returns>
        protected abstract Action<StaticFullLogger, string> GetMethodWithGenericTypeShouldWriteMessageAndType<T>();

        /// <summary>Gets the logger action for Writing a string message.</summary>
        /// <returns>Action to call.</returns>
        protected abstract Action<StaticFullLogger, string> GetMethodToWriteMessage();

        /// <summary>Gets the logger action for Writing a string message.</summary>
        /// <returns>Action to call.</returns>
        protected abstract Action<StaticFullLogger, CultureInfo, string, string> GetMethodToWriteMessageWithInvariantCulture();

        /// <summary>Gets the logger action for Writing a string message.</summary>
        /// <returns>Action to call.</returns>
        protected abstract Action<StaticFullLogger, CultureInfo, string, string, int> GetMethodToWriteMessageWithInvariantCultureWithTwoGenericArgs();

        /// <summary>Gets the logger action for Writing a string message.</summary>
        /// <returns>Action to call.</returns>
        protected abstract Action<StaticFullLogger, CultureInfo, string, string, int, float> GetMethodToWriteMessageWithInvariantCultureWithThreeGenericArgs();

        /// <summary>Gets the logger action for Writing an exception and string message.</summary>
        /// <returns>Action to call.</returns>
        protected abstract Action<StaticFullLogger, Exception, string> GetMethodToWriteExceptionAndMessage();

        /// <summary>Gets the log level boundary for the test.</summary>
        /// <returns>Log Level.</returns>
        protected abstract LogLevel GetLogLevel();

        /// <summary>Creates a <see cref="StaticFullLogger"/> wrapping the supplied text logger.</summary>
        /// <param name="textLogger">The text logger to wrap.</param>
        /// <returns>A new static full logger.</returns>
        private static StaticFullLogger GetLogger(TextLogger textLogger) => new(new WrappingFullLogger(textLogger));

        /// <summary>Creates a <see cref="StaticFullLogger"/> configured with the supplied log level.</summary>
        /// <param name="logLevel">The minimum log level for the logger.</param>
        /// <returns>A new static full logger.</returns>
        private static StaticFullLogger GetLogger(LogLevel logLevel)
        {
            var textLogger = new TextLogger { Level = logLevel };

            var wrappingFullLogger = new WrappingFullLogger(textLogger);
            return new(wrappingFullLogger);
        }

        /// <summary>Verifies that the supplied write action emits a single message containing a caller member suffix.</summary>
        /// <param name="testMethodFunc">The action that writes the log message.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        private static async Task Test_Write_Message(Action<StaticFullLogger> testMethodFunc)
        {
            var textLogger = new TextLogger();
            var staticLogger = GetLogger(textLogger);

            using (Assert.Multiple())
            {
                await Assert.That(textLogger.Logs).Count().IsEqualTo(0);
            }

            testMethodFunc(staticLogger);

            using (Assert.Multiple())
            {
                await Assert.That(textLogger.Logs).Count().IsEqualTo(1);

                var line = textLogger.Logs.First();

#if NET8_0_OR_GREATER
                var startOfCallerMemberSuffix = line.Message.IndexOf('(', StringComparison.Ordinal);
#else
                var startOfCallerMemberSuffix = line.message.IndexOf('(');
#endif
                await Assert.That(startOfCallerMemberSuffix).IsGreaterThan(0);

                var endOfCallerMemberSuffix = line.Message.IndexOf(")", startOfCallerMemberSuffix, StringComparison.Ordinal);
                await Assert.That(endOfCallerMemberSuffix).IsGreaterThan(startOfCallerMemberSuffix + 1);
            }
        }
    }

    /// <summary>Static logger tests for the <see cref="LogLevel.Debug"/> level.</summary>
    [InheritsTests]
    public sealed class DebugStaticLoggerTests : BaseStaticLoggerTests
    {
        /// <inheritdoc/>
        protected override LogLevel GetLogLevel() => LogLevel.Debug;

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, string> GetMethodWithGenericTypeShouldWriteMessageAndType<T>() =>
            static (logger, message) => logger.Debug<T>(message);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, string> GetMethodToWriteMessage() =>
            static (logger, s) => logger.Debug(s);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, CultureInfo, string, string> GetMethodToWriteMessageWithInvariantCulture() =>
            static (logger, formatProvider, message, arg1) => logger.Debug(formatProvider, message, arg1);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, Exception, string> GetMethodToWriteExceptionAndMessage() =>
            static (logger, exception, message) => logger.Debug(exception, message);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, CultureInfo, string, string, int> GetMethodToWriteMessageWithInvariantCultureWithTwoGenericArgs() =>
            static (logger, formatProvider, message, arg1, arg2) => logger.Debug(formatProvider, message, arg1, arg2);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, CultureInfo, string, string, int, float> GetMethodToWriteMessageWithInvariantCultureWithThreeGenericArgs() =>
            static (logger, formatProvider, message, arg1, arg2, arg3) => logger.Debug(formatProvider, message, arg1, arg2, arg3);
    }

    /// <summary>Static logger tests for the <see cref="LogLevel.Info"/> level.</summary>
    [InheritsTests]
    public sealed class InfoStaticLoggerTests : BaseStaticLoggerTests
    {
        /// <inheritdoc/>
        protected override LogLevel GetLogLevel() => LogLevel.Info;

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, string> GetMethodWithGenericTypeShouldWriteMessageAndType<T>() =>
            static (logger, message) => logger.Info<T>(message);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, string> GetMethodToWriteMessage() =>
            static (logger, s) => logger.Info(s);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, CultureInfo, string, string> GetMethodToWriteMessageWithInvariantCulture() =>
            static (logger, formatProvider, message, arg1) => logger.Info(formatProvider, message, arg1);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, Exception, string> GetMethodToWriteExceptionAndMessage() =>
            static (logger, exception, message) => logger.Info(exception, message);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, CultureInfo, string, string, int> GetMethodToWriteMessageWithInvariantCultureWithTwoGenericArgs() =>
            static (logger, formatProvider, message, arg1, arg2) => logger.Info(formatProvider, message, arg1, arg2);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, CultureInfo, string, string, int, float> GetMethodToWriteMessageWithInvariantCultureWithThreeGenericArgs() =>
            static (logger, formatProvider, message, arg1, arg2, arg3) => logger.Info(formatProvider, message, arg1, arg2, arg3);
    }

    /// <summary>Static logger tests for the <see cref="LogLevel.Warn"/> level.</summary>
    [InheritsTests]
    public sealed class WarningStaticLoggerTests : BaseStaticLoggerTests
    {
        /// <inheritdoc/>
        protected override LogLevel GetLogLevel() => LogLevel.Warn;

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, string> GetMethodWithGenericTypeShouldWriteMessageAndType<T>() =>
            static (logger, message) => logger.Warn<T>(message);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, string> GetMethodToWriteMessage() =>
            static (logger, s) => logger.Warn(s);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, CultureInfo, string, string> GetMethodToWriteMessageWithInvariantCulture() =>
            static (logger, formatProvider, message, arg1) => logger.Warn(formatProvider, message, arg1);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, Exception, string> GetMethodToWriteExceptionAndMessage() =>
            static (logger, exception, message) => logger.Warn(exception, message);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, CultureInfo, string, string, int> GetMethodToWriteMessageWithInvariantCultureWithTwoGenericArgs() =>
            static (logger, formatProvider, message, arg1, arg2) => logger.Warn(formatProvider, message, arg1, arg2);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, CultureInfo, string, string, int, float> GetMethodToWriteMessageWithInvariantCultureWithThreeGenericArgs() =>
            static (logger, formatProvider, message, arg1, arg2, arg3) => logger.Warn(formatProvider, message, arg1, arg2, arg3);
    }

    /// <summary>Static logger tests for the <see cref="LogLevel.Error"/> level.</summary>
    [InheritsTests]
    public sealed class ErrorStaticLoggerTests : BaseStaticLoggerTests
    {
        /// <inheritdoc/>
        protected override LogLevel GetLogLevel() => LogLevel.Error;

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, string> GetMethodWithGenericTypeShouldWriteMessageAndType<T>() =>
            static (logger, message) => logger.Error<T>(message);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, string> GetMethodToWriteMessage() =>
            static (logger, s) => logger.Error(s);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, CultureInfo, string, string> GetMethodToWriteMessageWithInvariantCulture() =>
            static (logger, formatProvider, message, arg1) => logger.Error(formatProvider, message, arg1);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, Exception, string> GetMethodToWriteExceptionAndMessage() =>
            static (logger, exception, message) => logger.Error(exception, message);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, CultureInfo, string, string, int> GetMethodToWriteMessageWithInvariantCultureWithTwoGenericArgs() =>
            static (logger, formatProvider, message, arg1, arg2) => logger.Error(formatProvider, message, arg1, arg2);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, CultureInfo, string, string, int, float> GetMethodToWriteMessageWithInvariantCultureWithThreeGenericArgs() =>
            static (logger, formatProvider, message, arg1, arg2, arg3) => logger.Error(formatProvider, message, arg1, arg2, arg3);
    }

    /// <summary>Static logger tests for the <see cref="LogLevel.Fatal"/> level.</summary>
    [InheritsTests]
    public sealed class FatalStaticLoggerTests : BaseStaticLoggerTests
    {
        /// <inheritdoc/>
        protected override LogLevel GetLogLevel() => LogLevel.Fatal;

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, string> GetMethodWithGenericTypeShouldWriteMessageAndType<T>() =>
            static (logger, message) => logger.Fatal<T>(message);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, string> GetMethodToWriteMessage() =>
            static (logger, s) => logger.Fatal(s);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, CultureInfo, string, string> GetMethodToWriteMessageWithInvariantCulture() =>
            static (logger, formatProvider, message, arg1) => logger.Fatal(formatProvider, message, arg1);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, Exception, string> GetMethodToWriteExceptionAndMessage() =>
            static (logger, exception, message) => logger.Fatal(exception, message);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, CultureInfo, string, string, int> GetMethodToWriteMessageWithInvariantCultureWithTwoGenericArgs() =>
            static (logger, formatProvider, message, arg1, arg2) => logger.Fatal(formatProvider, message, arg1, arg2);

        /// <inheritdoc/>
        protected override Action<StaticFullLogger, CultureInfo, string, string, int, float> GetMethodToWriteMessageWithInvariantCultureWithThreeGenericArgs() =>
            static (logger, formatProvider, message, arg1, arg2, arg3) => logger.Fatal(formatProvider, message, arg1, arg2, arg3);
    }
}
