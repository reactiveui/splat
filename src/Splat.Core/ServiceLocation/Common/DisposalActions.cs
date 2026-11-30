// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;

namespace Splat;

/// <summary>Builds the actions the generic-first resolvers run when they are disposed.</summary>
internal static class DisposalActions
{
    /// <summary>Builds the action that disposes a lazy singleton's value, when it was created and is disposable.</summary>
    /// <typeparam name="T">The singleton's type.</typeparam>
    /// <param name="lazy">The lazy wrapper around the singleton.</param>
    /// <returns>An action that disposes the value and swallows any exception the disposal throws.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="lazy"/> is <see langword="null"/>.</exception>
    internal static Action ForLazy<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(Lazy<T?> lazy)
        where T : class
    {
        ArgumentExceptionHelper.ThrowIfNull(lazy);

        return () => ResolverExceptionHelpers.RunSwallowingExceptions(() =>
        {
            // A value that was never created has nothing to dispose, and reading it here would create it.
            if (!lazy.IsValueCreated || lazy.Value is not IDisposable disposable)
            {
                return;
            }

            disposable.Dispose();
        });
    }
}
