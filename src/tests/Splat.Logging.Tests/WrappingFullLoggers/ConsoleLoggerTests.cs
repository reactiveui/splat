// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;

using Splat.Tests.Mocks;

namespace Splat.Tests.Logging;

/// <summary>Tests that verify the <see cref="ConsoleLoggerTests"/> class.</summary>
[InheritsTests]
[NotInParallel]
internal sealed class ConsoleLoggerTests : FullLoggerTestBase
{
    /// <summary>Checks that both default constructors use the current console writer.</summary>
    /// <param name="passNull">Whether to pass an explicit null writer.</param>
    /// <returns>A task that completes after checking the captured output.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    internal async Task NoWriterUsesConsoleOut(bool passNull)
    {
        var logger = passNull ? new ConsoleLogger(null) : new ConsoleLogger();
        var marker = Guid.NewGuid().ToString();
        logger.Write(marker, LogLevel.Info);

        await Assert.That(TestContext.Current?.GetStandardOutput()).Contains(marker);
    }

    /// <inheritdoc/>
    protected override (IFullLogger Logger, IMockLogTarget MockTarget) GetLogger(LogLevel minimumLogLevel)
    {
        var outputWriter = new ConsoleWriter();
        return (new WrappingFullLogger(new WrappingLogLevelLogger(new ConsoleLogger(outputWriter) { Level = minimumLogLevel, ExceptionMessageFormat = "{0} {1}" })), outputWriter);
    }

    /// <summary>A <see cref="TextWriter"/> that captures console log output for assertions.</summary>
    private sealed class ConsoleWriter : TextWriter, IMockLogTarget
    {
        /// <summary>The captured log entries with their log level and message.</summary>
        private readonly List<(LogLevel LogLevel, string Message)> _logs = [];

        /// <inheritdoc/>
        public override Encoding Encoding => Encoding.UTF8;

        /// <inheritdoc/>
        public ICollection<(LogLevel LogLevel, string Message)> Logs => _logs;

        public override void WriteLine(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return;
            }

            try
            {
#if NET8_0_OR_GREATER
                var colonIndex = value.IndexOf(':', StringComparison.InvariantCulture);
                if (colonIndex == -1)
                {
                    // No colon found - not a properly formatted log message
                    return;
                }

                var level = Enum.Parse<LogLevel>(value.AsSpan(0, colonIndex));
#else
                var colonIndex = value.IndexOf(':');
                if (colonIndex == -1)
                {
                    // No colon found - not a properly formatted log message
                    return;
                }

                var level = (LogLevel)Enum.Parse(typeof(LogLevel), value.Substring(0, colonIndex));
#endif
                var message = value.Substring(colonIndex + 1).Trim();
                _logs.Add((level, message));
            }
            catch (Exception ex)
            {
                // Ignore improperly formatted lines
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }
    }
}
