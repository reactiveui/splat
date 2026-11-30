// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;

namespace Splat;

/// <summary>Reads services out of the registration snapshots the generic-first containers hold.</summary>
internal static class RegistrationSnapshot
{
    /// <summary>Resolves the most recent registration in <paramref name="registrations"/> (last registration wins).</summary>
    /// <typeparam name="T">The service type.</typeparam>
    /// <param name="registrations">The immutable snapshot to resolve from.</param>
    /// <param name="instance">Receives the resolved instance when available.</param>
    /// <returns><see langword="true"/> when a non-null instance is produced; otherwise <see langword="false"/>.</returns>
    internal static bool TryResolveLast<T>(Registration<T>[] registrations, [MaybeNullWhen(false)] out T instance)
    {
        // A container that saw items can still hand over an empty snapshot when a concurrent clear drained it first.
        if (registrations.Length == 0)
        {
            instance = default;
            return false;
        }

        var last = registrations[^1];
        if (last.TryGetFactory(out var factory))
        {
            instance = factory.Invoke()!;
            return instance is not null;
        }

        instance = last.GetInstance();
        return instance is not null;
    }
}
