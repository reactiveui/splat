// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace Splat;

/// <summary>Turns the non-generic registry's results into the results the generic-first resolvers return.</summary>
internal static class RegistryResults
{
    /// <summary>Unwraps a <see cref="NullServiceType"/> marker by invoking its factory; otherwise returns the value unchanged.</summary>
    /// <param name="value">The resolved value, possibly a <see cref="NullServiceType"/> marker.</param>
    /// <returns>The unwrapped value.</returns>
#if NET8_0_OR_GREATER
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
#else
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
#endif
    internal static object? Unwrap(object? value) =>
        value is NullServiceType nullServiceType ? nullServiceType.Factory() : value;

    /// <summary>Counts the results that are not <see langword="null"/> once unwrapped.</summary>
    /// <param name="results">Results returned by the non-generic registry.</param>
    /// <returns>The number of non-null unwrapped results.</returns>
    internal static int CountUnwrapped(object?[] results)
    {
        var count = 0;
        for (var i = 0; i < results.Length; i++)
        {
            if (Unwrap(results[i]) is not null)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>Selects the registry results that are <typeparamref name="T"/> once unwrapped.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="results">Results returned by the non-generic registry.</param>
    /// <returns>The results that are <typeparamref name="T"/>, in registration order.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="results"/> is <see langword="null"/>.</exception>
    internal static T[] Select<T>(object?[] results)
    {
        ArgumentExceptionHelper.ThrowIfNull(results);

        // Unwrap each result once: a NullServiceType runs its factory on every unwrap.
        var selected = new T[results.Length];
        var count = 0;
        for (var i = 0; i < results.Length; i++)
        {
            if (Unwrap(results[i]) is not T typed)
            {
                continue;
            }

            selected[count] = typed;
            count++;
        }

        if (count == selected.Length)
        {
            return selected;
        }

        Array.Resize(ref selected, count);
        return selected;
    }
}
