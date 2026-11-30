// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using log4net;
using log4net.Appender;
using log4net.Core;
using log4net.Repository.Hierarchy;

using Log4NetLogger = Splat.Log4Net.Log4NetLogger;

namespace Splat.Tests.Logging;

/// <summary>Checks backend thresholds, message text and exception fidelity.</summary>
public sealed partial class Log4NetLoggerContractTests
{
    /// <summary>Verifies every write overload emits the same text and mapped severity when enabled.</summary>
    /// <returns>A task that completes after sampling log levels and text.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task OverloadsAgreeAtEachThreshold() =>
        Gen.Select(Gen.OneOf(Enum.GetValues<LogLevel>()), Gen.String).SampleAsync(
        static async sample =>
        {
            var (minimum, suffix) = sample;
            var hierarchy = (Hierarchy)LogManager.GetRepository(typeof(Log4NetLoggerContractTests).Assembly);
            var appender = new MemoryAppender();
            appender.ActivateOptions();
            hierarchy.Root.AddAppender(appender);
            Level[] levels = [Level.Debug, Level.Info, Level.Warn, Level.Error, Level.Fatal];
            hierarchy.Root.Level = levels[(int)minimum - (int)LogLevel.Debug];
            hierarchy.Configured = true;
            try
            {
                using var logger = new Log4NetLogger(LogManager.GetLogger(typeof(Log4NetLoggerContractTests)));
                var failure = new InvalidOperationException(suffix);
                var message = $"{{Name}} {suffix}";
                await Assert.That(logger.Level).IsEqualTo(minimum);
                foreach (var level in Enum.GetValues<LogLevel>())
                {
                    logger.Write(message, level);
                    logger.Write(failure, message, level);
                    logger.Write(message, typeof(Log4NetLoggerContractTests), level);
                    logger.Write(failure, message, typeof(Log4NetLoggerContractTests), level);
                    var expectedLevel = levels[(int)level - (int)LogLevel.Debug];
                    (Level?, string?, Exception?)[] expected = level < minimum
                        ? []
                        : [(expectedLevel, message, null), (expectedLevel, message, failure), (expectedLevel, message, null), (expectedLevel, message, failure)];
                    await Assert.That(appender.GetEvents().Select(static item => (item.Level, item.RenderedMessage, item.ExceptionObject)).SequenceEqual(expected)).IsTrue();
                    appender.Clear();
                }
            }
            finally
            {
                _ = hierarchy.Root.RemoveAppender(appender);
                appender.Close();
            }
        },
        threads: 1);
}
