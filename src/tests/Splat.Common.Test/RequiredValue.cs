// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Splat.Common.Test;

/// <summary>Unwraps values a test expects to be present, failing the test with the expression's text when one is missing.</summary>
/// <remarks>After a call returns, the compiler treats the variable passed in as non-null, so later uses need no check.</remarks>
public static class RequiredValue
{
    /// <summary>Returns <paramref name="value"/>, failing the test when it is <see langword="null"/>.</summary>
    /// <typeparam name="T">The value's type.</typeparam>
    /// <param name="value">The value the test expects to be present.</param>
    /// <param name="expression">The caller's expression for <paramref name="value"/>, filled in by the compiler.</param>
    /// <returns><paramref name="value"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
    public static T Of<T>([NotNull] T? value, [CallerArgumentExpression(nameof(value))] string? expression = null)
        where T : class =>
        value ?? throw Missing(expression);

    /// <summary>Returns the value of <paramref name="value"/>, failing the test when it has none.</summary>
    /// <typeparam name="T">The value's type.</typeparam>
    /// <param name="value">The value the test expects to be present.</param>
    /// <param name="expression">The caller's expression for <paramref name="value"/>, filled in by the compiler.</param>
    /// <returns>The value of <paramref name="value"/>.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <paramref name="value"/> has no value.</exception>
    public static T Of<T>([NotNull] T? value, [CallerArgumentExpression(nameof(value))] string? expression = null)
        where T : struct =>
        value.HasValue ? value.GetValueOrDefault() : throw Missing(expression);

    /// <summary>Creates the exception that reports a missing value.</summary>
    /// <param name="expression">The caller's expression for the missing value.</param>
    /// <returns>The exception to throw.</returns>
    private static InvalidOperationException Missing(string? expression) =>
        new($"Expected '{expression}' to have a value.");
}
