// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.Extensions.Logging;
using Splat.Microsoft.Extensions.Logging;

using MsLogLevel = Microsoft.Extensions.Logging.LogLevel;

namespace Splat.Tests.Logging;

/// <summary>Tests log-level order and the fidelity of text sent to Microsoft logging.</summary>
public partial class MicrosoftExtensionsLoggingLoggerTests
{
    /// <summary>Verifies all Splat levels map in order and all write overloads preserve literal text.</summary>
    /// <returns>A task that completes after sampling messages and minimum levels.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task AllWriteOverloadsPreserveMessageAndLevel() =>
        Gen.Select(Gen.String, Gen.OneOf(Enum.GetValues<MsLogLevel>())).SampleAsync(static async sample =>
        {
            var (suffix, minimum) = sample;
            var message = $"{{0}} {{Name}} }} \u2603 {suffix}";
            var receiver = new MessageReceiver(minimum);
            var logger = new MicrosoftExtensionsLoggingLogger(receiver);
            var failure = new InvalidOperationException(suffix);
            var levels = Enum.GetValues<LogLevel>();
            var expectedLevel = levels.FirstOrDefault(level => MapSplat2MSLog(level) >= minimum, LogLevel.Fatal);

            await Assert.That(logger.Level).IsEqualTo(expectedLevel);
            foreach (var level in levels)
            {
                var mapped = MapSplat2MSLog(level);
                logger.Write(message, level);
                logger.Write(failure, message, level);
                logger.Write(message, typeof(MessageReceiver), level);
                logger.Write(failure, message, typeof(MessageReceiver), level);

                await Assert.That(receiver.Entries.SequenceEqual(
                    [(mapped, message, null), (mapped, message, failure), (mapped, message, null), (mapped, message, failure)])).IsTrue();
                receiver.Entries.Clear();
            }

            await Assert.That(() => logger.Write(message, (LogLevel)int.MaxValue)).Throws<KeyNotFoundException>();
        });

    /// <summary>Records formatted messages received through the Microsoft logging API.</summary>
    /// <param name="minimum">The lowest enabled level.</param>
    private sealed class MessageReceiver(MsLogLevel minimum) : global::Microsoft.Extensions.Logging.ILogger
    {
        /// <summary>Gets the received entries in order.</summary>
        public List<(MsLogLevel Level, string Message, Exception? Failure)> Entries { get; } = [];

        /// <inheritdoc/>
        public bool IsEnabled(MsLogLevel logLevel) => logLevel >= minimum && logLevel < MsLogLevel.None;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Log<TState>(MsLogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Entries.Add((logLevel, formatter(state, exception), exception));
    }
}
