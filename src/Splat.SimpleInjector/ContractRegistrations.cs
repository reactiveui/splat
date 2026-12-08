// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace Splat.SimpleInjector;

/// <summary>Holds the service factories that were registered against a contract, keyed by service type and contract.</summary>
/// <remarks>
/// Simple Injector deliberately offers no named or keyed registrations, so a contract cannot be expressed inside the
/// container itself. Contract registrations are therefore held in this table beside the container and resolved from
/// it. Keeping them out of the container is what stops two implementations registered under different contracts from
/// silently overwriting one another, and what keeps a contract registration invisible to a contract-less lookup.
/// </remarks>
internal sealed class ContractRegistrations
{
    /// <summary>Serializes access to <see cref="_factories"/>.</summary>
    private readonly Lock _lockObject = new();

    /// <summary>The registered factories, keyed by service type and contract, held in registration order.</summary>
    private readonly Dictionary<(Type ServiceType, string Contract), List<Func<object?>>> _factories = [];

    /// <summary>Releases the constants and created lazy singletons registered here, in registration order.</summary>
    private readonly List<Action> _disposals = [];

    /// <summary>Whether <see cref="Detach"/> has run. Guarded by <see cref="_lockObject"/>.</summary>
    private bool _detached;

    /// <summary>Records a factory against the supplied service type and contract.</summary>
    /// <param name="serviceType">The service type the factory produces.</param>
    /// <param name="contract">The contract the registration is keyed by.</param>
    /// <param name="factory">The factory that produces the service.</param>
    /// <exception cref="ObjectDisposedException">Thrown when the table has been detached.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Add(Type serviceType, string contract, Func<object?> factory) => Add(serviceType, contract, factory, null);

    /// <summary>Records a factory, and the action that releases what it produces, against the supplied service type and contract.</summary>
    /// <param name="serviceType">The service type the factory produces.</param>
    /// <param name="contract">The contract the registration is keyed by.</param>
    /// <param name="factory">The factory that produces the service.</param>
    /// <param name="disposal">Releases what the factory produced when the table is detached, or <see langword="null"/> when nothing is owned.</param>
    /// <exception cref="ObjectDisposedException">Thrown when the table has been detached.</exception>
    internal void Add(Type serviceType, string contract, Func<object?> factory, Action? disposal)
    {
        lock (_lockObject)
        {
            ObjectDisposedExceptionHelper.ThrowIf(_detached, this);

            if (disposal is not null)
            {
                _disposals.Add(disposal);
            }

#if NET6_0_OR_GREATER
            ref var registered = ref System.Runtime.InteropServices.CollectionsMarshal.GetValueRefOrAddDefault(_factories, (serviceType, contract), out _);
            registered ??= [];
#else
            if (!_factories.TryGetValue((serviceType, contract), out var registered))
            {
                registered = [];
                _factories.Add((serviceType, contract), registered);
            }
#endif

            registered.Add(factory);
        }
    }

    /// <summary>Records a factory for <typeparamref name="T"/> against the supplied contract.</summary>
    /// <typeparam name="T">The service type the factory produces.</typeparam>
    /// <param name="contract">The contract the registration is keyed by.</param>
    /// <param name="factory">The factory that produces the service.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="factory"/> is <see langword="null"/>.</exception>
    internal void AddFactory<T>(string contract, Func<T?> factory)
    {
        ArgumentExceptionHelper.ThrowIfNull(factory);

        Add(typeof(T), contract, () => factory());
    }

    /// <summary>Records a factory that creates a new <typeparamref name="TImplementation"/> for <typeparamref name="TService"/> against the supplied contract.</summary>
    /// <typeparam name="TService">The service type the registration is keyed by.</typeparam>
    /// <typeparam name="TImplementation">The type each resolution creates.</typeparam>
    /// <param name="contract">The contract the registration is keyed by.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void AddImplementation<TService, TImplementation>(string contract)
        where TService : class
        where TImplementation : class, TService, new() =>
        Add(typeof(TService), contract, static () => new TImplementation());

    /// <summary>Records a constant value for <typeparamref name="T"/> against the supplied contract.</summary>
    /// <typeparam name="T">The service type the value is registered as.</typeparam>
    /// <param name="contract">The contract the registration is keyed by.</param>
    /// <param name="value">The value every resolution returns.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
    internal void AddConstant<T>(string contract, T? value)
        where T : class
    {
        ArgumentExceptionHelper.ThrowIfNull(value);

        Add(typeof(T), contract, () => value, value is IDisposable disposable ? disposable.Dispose : null);
    }

    /// <summary>Records a lazily created singleton for <typeparamref name="T"/> against the supplied contract.</summary>
    /// <typeparam name="T">The service type the singleton is registered as.</typeparam>
    /// <param name="contract">The contract the registration is keyed by.</param>
    /// <param name="valueFactory">Creates the singleton on its first resolution.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="valueFactory"/> is <see langword="null"/>.</exception>
    internal void AddLazySingleton<T>(string contract, Func<T?> valueFactory)
        where T : class
    {
        ArgumentExceptionHelper.ThrowIfNull(valueFactory);

        var lazy = new Lazy<T?>(valueFactory, LazyThreadSafetyMode.ExecutionAndPublication);
        var released = 0;

        void Release()
        {
            // An unresolved singleton is never created just to be disposed, and a created one is disposed once.
            if (lazy.IsValueCreated && Interlocked.Exchange(ref released, 1) == 0)
            {
                (lazy.Value as IDisposable)?.Dispose();
            }
        }

        Add(
            typeof(T),
            contract,
            () =>
            {
                var value = lazy.Value;

                // A resolution that raced with Detach may have created the value after the disposals ran, so it is
                // released here instead of being handed out.
                if (Volatile.Read(ref _detached))
                {
                    Release();
                    ObjectDisposedExceptionHelper.ThrowIf(true, this);
                }

                return value;
            },
            Release);
    }

    /// <summary>Determines whether anything is registered for the supplied service type and contract.</summary>
    /// <param name="serviceType">The service type to look for.</param>
    /// <param name="contract">The contract to look for.</param>
    /// <returns><see langword="true"/> when at least one factory is registered; otherwise <see langword="false"/>.</returns>
    internal bool Contains(Type serviceType, string contract)
    {
        lock (_lockObject)
        {
            return _factories.TryGetValue((serviceType, contract), out var registered) && registered.Count > 0;
        }
    }

    /// <summary>Resolves the most recently registered factory for the supplied service type and contract.</summary>
    /// <param name="serviceType">The service type to resolve.</param>
    /// <param name="contract">The contract to resolve under.</param>
    /// <returns>The produced service, or <see langword="null"/> when nothing is registered under that contract.</returns>
    internal object? ResolveLast(Type serviceType, string contract)
    {
        var factories = Snapshot(serviceType, contract);

        return factories.Length == 0 ? null : factories[^1]();
    }

    /// <summary>Resolves the most recently registered <typeparamref name="T"/> for the supplied contract.</summary>
    /// <typeparam name="T">The service type to resolve.</typeparam>
    /// <param name="contract">The contract to resolve under.</param>
    /// <returns>The produced service, or <see langword="default"/> when nothing is registered under that contract.</returns>
    internal T? ResolveLast<T>(string contract) =>
        ResolveLast(typeof(T), contract) is { } service ? (T?)service : default;

    /// <summary>Resolves every factory registered for the supplied service type and contract, in registration order.</summary>
    /// <param name="serviceType">The service type to resolve.</param>
    /// <param name="contract">The contract to resolve under.</param>
    /// <returns>The produced services; empty when nothing is registered under that contract.</returns>
    internal IEnumerable<object> ResolveAll(Type serviceType, string contract)
    {
        var factories = Snapshot(serviceType, contract);
        if (factories.Length == 0)
        {
            return [];
        }

        var services = new List<object>(factories.Length);
        foreach (var factory in factories)
        {
            var service = factory();
            if (service is not null)
            {
                services.Add(service);
            }
        }

        return services;
    }

    /// <summary>Removes every factory registered for the supplied service type and contract.</summary>
    /// <param name="serviceType">The service type to remove registrations for.</param>
    /// <param name="contract">The contract to remove registrations for.</param>
    internal void RemoveAll(Type serviceType, string contract)
    {
        lock (_lockObject)
        {
            _ = _factories.Remove((serviceType, contract));
        }
    }

    /// <summary>Copies every registration held here into <paramref name="destination"/>, preserving registration order.</summary>
    /// <param name="destination">The table the registrations are copied into.</param>
    /// <remarks>The release actions are copied too, so the destination disposes the constants and created lazy singletons it now hands out.</remarks>
    internal void CopyTo(ContractRegistrations destination)
    {
        List<(Type ServiceType, string Contract, Func<object?> Factory)> snapshot;
        Action[] disposals;

        lock (_lockObject)
        {
            snapshot = [with(_factories.Count)];
            foreach (var entry in _factories)
            {
                foreach (var factory in entry.Value)
                {
                    snapshot.Add((entry.Key.ServiceType, entry.Key.Contract, factory));
                }
            }

            disposals = [.. _disposals];
        }

        foreach (var (serviceType, contract, factory) in snapshot)
        {
            destination.Add(serviceType, contract, factory);
        }

        lock (destination._lockObject)
        {
            ObjectDisposedExceptionHelper.ThrowIf(destination._detached, destination);
            destination._disposals.AddRange(disposals);
        }
    }

    /// <summary>Empties the table, stops further registrations and releases the constants and created lazy singletons it held.</summary>
    /// <remarks>
    /// Runs its release actions once: the first call empties the list, so later calls find nothing to release. Exceptions
    /// thrown while releasing are suppressed so every action runs.
    /// </remarks>
    internal void Detach()
    {
        Action[] disposals;

        lock (_lockObject)
        {
            Volatile.Write(ref _detached, true);
            _factories.Clear();
            disposals = [.. _disposals];
            _disposals.Clear();
        }

        foreach (var disposal in disposals)
        {
            try
            {
                disposal();
            }
            catch (Exception ex)
            {
                // One failing Dispose implementation must not stop the remaining services from being released.
                System.Diagnostics.Debug.WriteLine(ex);
            }
        }
    }

    /// <summary>Takes a point-in-time copy of the factories for a key so they can be invoked outside the lock.</summary>
    /// <param name="serviceType">The service type to snapshot.</param>
    /// <param name="contract">The contract to snapshot.</param>
    /// <returns>The registered factories, or an empty array when the key is unknown.</returns>
    private Func<object?>[] Snapshot(Type serviceType, string contract)
    {
        lock (_lockObject)
        {
            return _factories.TryGetValue((serviceType, contract), out var registered) ? [.. registered] : [];
        }
    }
}
