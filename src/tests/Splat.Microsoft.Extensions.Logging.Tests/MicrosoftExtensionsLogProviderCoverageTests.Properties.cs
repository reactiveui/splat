// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Splat.Common.Test;
using Splat.Microsoft.Extensions.Logging;

using MsLogLevel = Microsoft.Extensions.Logging.LogLevel;

namespace Splat.Tests.Logging;

/// <summary>Checks the Microsoft-to-Splat mapping for every supported level.</summary>
public partial class MicrosoftExtensionsLogProviderCoverageTests
{
    /// <summary>Checks that Trace maps to Debug and every enabled level accepts arbitrary formatter text.</summary>
    /// <returns>A task that completes after sampling messages and exceptions.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task AllEnabledLevelsForwardTheFormatterOutput() =>
        Gen.Select(Gen.String, Gen.String, Gen.Bool, Gen.Int).SampleAsync(
        static async sample =>
        {
            var (category, message, hasException, state) = sample;
            using var locator = new AppLocatorScope();
            var capture = RegisterCapturingLogManager();
            using var provider = new MicrosoftExtensionsLogProvider();
            var logger = provider.CreateLogger(category);
            var exception = hasException ? new InvalidOperationException(message) : null;
            (MsLogLevel MicrosoftLevel, LogLevel SplatLevel)[] levels =
            [
                (MsLogLevel.Trace, LogLevel.Debug), (MsLogLevel.Debug, LogLevel.Debug), (MsLogLevel.Information, LogLevel.Info),
                (MsLogLevel.Warning, LogLevel.Warn), (MsLogLevel.Error, LogLevel.Error), (MsLogLevel.Critical, LogLevel.Fatal),
            ];

            foreach (var (microsoftLevel, splatLevel) in levels)
            {
                await Assert.That(logger.IsEnabled(microsoftLevel)).IsTrue();
                logger.Log(microsoftLevel, new(state), (state, message), exception, static (value, _) => $"{value.state}: {value.message}");
                await Assert.That(capture.Logs[^1]).IsEqualTo((splatLevel, $"{state}: {message} (Log)"));
            }

            logger.Log(MsLogLevel.None, new(state), state, null, NullIntegerFormatter);
            await Assert.That(capture.Logs.Count).IsEqualTo(levels.Length);
        },
        threads: 1);
}
