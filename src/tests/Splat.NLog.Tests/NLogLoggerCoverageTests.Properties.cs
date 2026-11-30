// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using NLog;
using NLog.Config;

namespace Splat.Tests.Logging;

/// <summary>Checks that live NLog adapters track their backend configuration.</summary>
public partial class NLogLoggerCoverageTests
{
    /// <summary>Verifies severity, literal messages and enablement after changing the underlying threshold.</summary>
    /// <returns>A task that completes after sampling threshold changes.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReconfigurationUpdatesThresholdAndPayload() =>
        Gen.Select(Gen.OneOf(Enum.GetValues<LogLevel>()).Array[1, 5], Gen.String).SampleAsync(
        static async sample =>
        {
            var (thresholds, suffix) = sample;
            var oldConfiguration = LogManager.Configuration;
            var (logger, _) = GetLogger(LogLevel.Debug);
            using var ownedLogger = logger;
            try
            {
                var message = $"{{0}} {{Name}} \u2603 {suffix} end";
                foreach (var threshold in thresholds)
                {
                    var target = new MemoryTargetWrapper { Layout = "${message}" };
                    var configuration = new LoggingConfiguration();
                    configuration.AddRule(MapSplat2NLog(threshold), global::NLog.LogLevel.Fatal, target);
                    LogManager.Configuration = configuration;
                    await Assert.That(logger.Level).IsEqualTo(threshold);
                    await Assert.That((logger.IsDebugEnabled, logger.IsInfoEnabled, logger.IsWarnEnabled, logger.IsErrorEnabled, logger.IsFatalEnabled))
                        .IsEqualTo((threshold <= LogLevel.Debug, threshold <= LogLevel.Info, threshold <= LogLevel.Warn, threshold <= LogLevel.Error, true));

                    var levels = Enum.GetValues<LogLevel>();
                    foreach (var level in levels)
                    {
                        logger.Write(message, level);
                        logger.Write(message, typeof(NLogLoggerCoverageTests), level);
                    }

                    var expected = levels.Where(level => level >= threshold).SelectMany(level => new[] { (level, message), (level, message) });
                    await Assert.That(target.Logs.SequenceEqual(expected)).IsTrue();
                }

                await Assert.That(() => logger.Write(message, (LogLevel)int.MaxValue)).Throws<ArgumentOutOfRangeException>();
            }
            finally
            {
                LogManager.Configuration = oldConfiguration;
            }
        },
        threads: 1);
}
