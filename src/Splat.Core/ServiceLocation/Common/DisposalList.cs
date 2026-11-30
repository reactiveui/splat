// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;

namespace Splat;

/// <summary>The disposal actions a resolver runs when it is disposed, for disposable constants and lazy singletons.</summary>
/// <remarks>
/// Adding is thread safe. <see cref="TakeAll"/> hands back a snapshot and clears the list, so the resolver runs the
/// actions outside the lock and never holds it while user code runs.
/// </remarks>
internal sealed class DisposalList
{
    /// <summary>Gate protecting <see cref="_actions"/>.</summary>
    private readonly Lock _gate = new();

    /// <summary>The actions to run on dispose. Mutated under <see cref="_gate"/>.</summary>
    private readonly List<Action> _actions = [];

    /// <summary>Adds a disposal action for a constant registration if it implements <see cref="IDisposable"/>.</summary>
    /// <typeparam name="T">The registered service type.</typeparam>
    /// <param name="value">The constant value; may be <see langword="null"/>.</param>
    internal void AddIfDisposable<T>(T? value)
        where T : class
    {
        if (value is not IDisposable disposable)
        {
            return;
        }

        lock (_gate)
        {
            _actions.Add(() => ResolverExceptionHelpers.RunSwallowingExceptions(disposable.Dispose));
        }
    }

    /// <summary>Adds a disposal action for a lazy singleton so the created value is disposed if applicable.</summary>
    /// <typeparam name="T">The lazy singleton value type.</typeparam>
    /// <param name="lazy">The lazy wrapper.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="lazy"/> is <see langword="null"/>.</exception>
    internal void AddLazy<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(Lazy<T?> lazy)
        where T : class
    {
        var disposal = DisposalActions.ForLazy(lazy);

        lock (_gate)
        {
            _actions.Add(disposal);
        }
    }

    /// <summary>Takes every recorded action and clears the list.</summary>
    /// <returns>The recorded actions, or <see langword="null"/> when there are none.</returns>
    internal Action[]? TakeAll()
    {
        lock (_gate)
        {
            Action[]? actions = _actions.Count == 0 ? null : [.. _actions];
            _actions.Clear();
            return actions;
        }
    }
}
