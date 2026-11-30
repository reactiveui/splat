// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace Splat;

/// <summary>Provides an implementation of <see cref="ILogManager"/> that retrieves loggers using a supplied delegate.</summary>
/// <param name="getLoggerFunc">A function that returns an <see cref="IFullLogger"/> instance for a given <see cref="Type"/>. Cannot be null.</param>
/// <remarks>Use this class to integrate custom logger retrieval logic, such as dependency injection or factory
/// patterns, by supplying an appropriate delegate.</remarks>
public class FuncLogManager(Func<Type, IFullLogger> getLoggerFunc) : ILogManager
{
    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IFullLogger GetLogger(Type type) => getLoggerFunc(type);
}
