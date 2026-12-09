// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace Splat.Common.Test;

/// <summary>
/// Supplies <see langword="null"/> to parameters whose nullable annotations rule it out, for tests that check how an
/// API handles a caller who ignores those annotations.
/// </summary>
/// <remarks>
/// Nullable annotations are not enforced at run time, so callers built without them, or that ignore their warnings,
/// can still pass <see langword="null"/>. This helper makes that deliberate in a test, where a typed
/// <see langword="null"/> is the value under test rather than a mistake.
/// </remarks>
public static class NullArgument
{
    /// <summary>Returns <paramref name="value"/>, which may be <see langword="null"/>, typed as non-nullable.</summary>
    /// <typeparam name="T">The parameter type that does not accept <see langword="null"/>.</typeparam>
    /// <param name="value">The value to pass on, usually <see langword="null"/>.</param>
    /// <returns><paramref name="value"/>.</returns>
    /// <remarks>
    /// <see cref="Unsafe.As{TFrom, TTo}(ref TFrom)"/> reinterprets the reference without a check; <c>T?</c> and
    /// <typeparamref name="T"/> are the same runtime type, so it only changes what the compiler believes.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Of<T>(T? value)
        where T : class =>
        Unsafe.As<T?, T>(ref value);
}
