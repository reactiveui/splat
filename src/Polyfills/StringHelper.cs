// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Splat.Internal;

/// <summary>
/// The <see cref="string"/> null-or-empty checks with the nullable annotations .NET Framework's reference
/// assemblies lack. On net10.0+ the <c>StringHelper</c> alias points at <see cref="string"/> itself.
/// </summary>
[ExcludeFromCodeCoverage]
internal static class StringHelper
{
    /// <summary>Indicates whether a string is <see langword="null"/>, empty or only white space.</summary>
    /// <param name="value">The string to test.</param>
    /// <returns><see langword="true"/> when <paramref name="value"/> is <see langword="null"/>, empty or only white space.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsNullOrWhiteSpace([NotNullWhen(false)] string? value) => string.IsNullOrWhiteSpace(value);

    /// <summary>Indicates whether a string is <see langword="null"/> or empty.</summary>
    /// <param name="value">The string to test.</param>
    /// <returns><see langword="true"/> when <paramref name="value"/> is <see langword="null"/> or empty.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IsNullOrEmpty([NotNullWhen(false)] string? value) => string.IsNullOrEmpty(value);
}
