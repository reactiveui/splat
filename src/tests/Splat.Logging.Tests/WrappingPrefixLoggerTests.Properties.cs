// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

using Splat.Common.Test;

namespace Splat.Tests.Logging;

/// <summary>Checks how the type, level and caller decorations compose.</summary>
public partial class WrappingPrefixLoggerTests
{
    /// <summary>Checks the decorated text and verifies that level, type and exception are passed through intact.</summary>
    /// <returns>A task that completes after sampling messages and callers.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task DecorationsPreserveContextAndExceptionIdentity() =>
        Gen.Select(Gen.String.Null(), Gen.String.Null(), Gen.OneOf(Enum.GetValues<LogLevel>())).SampleAsync(static async sample =>
        {
            var (message, caller, level) = sample;
            var expectedFailure = new InvalidOperationException(message);
            var logs = new List<(Exception Failure, string Message, Type Type, LogLevel Level)>();
            var sink = new ActionLogger(
                NullArgument.Of<Action<string, LogLevel>>(null),
                NullArgument.Of<Action<string, Type, LogLevel>>(null),
                NullArgument.Of<Action<Exception, string, LogLevel>>(null),
                (failure, text, type, priority) => logs.Add((failure, text, type, priority)));
            var logger = new StaticFullLogger(new WrappingFullLogger(new WrappingPrefixLogger(new WrappingLogLevelLogger(sink), typeof(object))));
            logger.Write(expectedFailure, message, typeof(string), level, caller);
            sink.Write(message ?? string.Empty, level);

            await Assert.That(logs.Single()).IsEqualTo((expectedFailure, $"{level}: String: {message} ({caller})", typeof(string), level));
        });
}
