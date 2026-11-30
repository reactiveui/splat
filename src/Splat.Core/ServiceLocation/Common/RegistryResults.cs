// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Splat;

/// <summary>Turns the non-generic registry's results into the typed results the generic-first resolvers return.</summary>
internal static class RegistryResults
{
    /// <summary>Selects the registry results that are <typeparamref name="T"/> once unwrapped.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="results">Results returned by the non-generic registry.</param>
    /// <returns>The results that are <typeparamref name="T"/>, in registration order.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="results"/> is <see langword="null"/>.</exception>
    internal static T[] Select<T>(object[] results)
    {
        ArgumentExceptionHelper.ThrowIfNull(results);

        // Unwrap each result once: a NullServiceType runs its factory on every unwrap.
        var selected = new T[results.Length];
        var count = 0;
        for (var i = 0; i < results.Length; i++)
        {
            var value = results[i] is NullServiceType nullServiceType ? nullServiceType.Factory() : results[i];
            if (value is not T typed)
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
