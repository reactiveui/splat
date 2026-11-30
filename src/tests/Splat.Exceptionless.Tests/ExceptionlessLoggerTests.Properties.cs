// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests.Logging.WrappingFullLoggers;

/// <summary>Checks the Exceptionless mapping and emitted text against captured log events.</summary>
public partial class ExceptionlessLoggerTests
{
    /// <summary>Checks all defined levels and verifies that invalid levels are handled consistently.</summary>
    /// <returns>A task that completes after sampling thresholds and log text.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task EmissionMatchesTheConfiguredThreshold() =>
        Gen.Select(Gen.OneOf(Enum.GetValues<LogLevel>()), Gen.String).SampleAsync(async sample =>
        {
            var (minimum, suffix) = sample;
            var (logger, target) = GetLogger(minimum);
            var message = $"log {{Name}} {suffix}";
            var levels = Enum.GetValues<LogLevel>();
            foreach (var level in levels)
            {
                logger.Write(message, level);
            }

            logger.Write(message, (LogLevel)int.MinValue);
            await Assert.That(target.Logs.SequenceEqual(levels.Where(level => level >= minimum).Select(level => (level, message)))).IsTrue();
            await Assert.That(logger.Level).IsEqualTo(minimum);
            await Assert.That(() => logger.Write(message, (LogLevel)int.MaxValue)).Throws<KeyNotFoundException>();
        });
}
