// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

// Inspired by ReactiveMarbles.Locator.DefaultServiceLocator
// https://github.com/reactivemarbles/Locator
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using ReactiveUI.Primitives.Disposables;

namespace Splat;

/// <summary>Global, generic-first implementation of <see cref="IDependencyResolver"/> optimized for AOT compilation.</summary>
/// <remarks>
/// <para>
/// This resolver uses static generic containers for type-safe, reflection-free service resolution:
/// <list type="bullet">
///   <item><description><see cref="GetService{T}()"/> and <see cref="GetServices{T}()"/> are the preferred fast paths.</description></item>
///   <item><description>Non-generic APIs (<see cref="GetService(Type)"/> / <see cref="GetServices(Type)"/>) are supported via an internal type registry.</description></item>
///   <item><description>Contracts allow named variants of the same service type.</description></item>
/// </list>
/// </para>
/// <para>
/// Registration semantics:
/// <list type="bullet">
///   <item><description><see cref="GetService{T}()"/> returns the most recently registered instance for service type (last registration wins).</description></item>
///   <item><description><see cref="GetServices{T}()"/> returns all registrations for registrations of that type.</description></item>
/// </list>
/// </para>
/// <para>
/// Thread-safety:
/// <list type="bullet">
///   <item><description>Resolution is lock-free within this type (uses published snapshots and static container concurrency).</description></item>
///   <item><description>Callback and disposal bookkeeping is thread-safe (protected by internal gates).</description></item>
/// </list>
/// </para>
/// <para>
/// Disposal:
/// <list type="bullet">
///   <item><description>Constants and lazy singletons that implement <see cref="IDisposable"/> are disposed when this resolver instance is disposed.</description></item>
///   <item><description>Callback and disposal exceptions are suppressed during <see cref="Dispose()"/>.</description></item>
///   <item><description>
///     Disposing clears the process-wide registrations, as <see cref="Clear()"/> does, and later reads on the
///     disposed instance throw <see cref="ObjectDisposedException"/>.
///   </description></item>
/// </list>
/// </para>
/// <para>
/// <see cref="Clear()"/> clears global registrations and static containers for the entire process.
/// </para>
/// </remarks>
[System.Diagnostics.DebuggerDisplay("GlobalGenericFirstDependencyResolver: {_callbackGate}")]
[SuppressMessage(
    "StyleSharp",
    "SST2307:A generic method's type parameter appears in no parameter, so no caller can infer it",
    Justification = "Generic service-location API; the service type is supplied explicitly by callers, so type inference cannot apply by design.")]
public sealed class GlobalGenericFirstDependencyResolver : IDependencyResolver
{
    /// <summary>Global clear actions registered by static generic containers.</summary>
    /// <remarks>
    /// Containers register their own clear action on first access. <see cref="Clear()"/> invokes all actions.
    /// </remarks>
    private static readonly ConcurrentBag<Action> _clearActions = [];

    /// <summary>Tracks whether the global resolver has ever had any registrations.</summary>
    /// <remarks>
    /// 0 = never registered; 1 = has registrations. Stored as <see cref="int"/> for atomic operations.
    /// </remarks>
    private static int _hasAnyRegistrations;

    /// <summary>Gate protecting <see cref="_callbackChanged"/> and publication of <see cref="_callbackSnapshot"/>.</summary>
    private readonly Lock _callbackGate = new();

    /// <summary>Registration-change callbacks. Mutated under <see cref="_callbackGate"/>.</summary>
    private readonly List<CallbackSubscription> _callbackChanged = [];

    /// <summary>Actions run on <see cref="Dispose()"/> to dispose constants and lazy singletons.</summary>
    private readonly DisposalList _disposals = new();

    /// <summary>Published snapshot of callbacks for lock-free invocation.</summary>
    /// <remarks>
    /// Written under <see cref="_callbackGate"/>, read via a Volatile Read.
    /// </remarks>
    private CallbackSubscription[] _callbackSnapshot = [];

    /// <summary>Disposal flag for this resolver instance: 0 = not disposed, 1 = disposed.</summary>
    private int _disposed;

    /// <summary>Initializes a new instance of the <see cref="GlobalGenericFirstDependencyResolver"/> class.</summary>
    public GlobalGenericFirstDependencyResolver()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="GlobalGenericFirstDependencyResolver"/> class with bulk registration support.</summary>
    /// <param name="configure">
    /// Optional delegate that performs registrations against this instance. Intended for startup-time bulk registration.
    /// </param>
    /// <example>
    /// <code>
    /// var resolver = new GlobalGenericFirstDependencyResolver(r =>
    /// {
    ///     r.Register&lt;IService&gt;(() => new ServiceA());
    ///     r.Register&lt;ILogger&gt;(() => new ConsoleLogger());
    ///     r.RegisterConstant(configuration);
    /// });
    /// </code>
    /// </example>
    public GlobalGenericFirstDependencyResolver(Action<IMutableDependencyResolver>? configure) => ApplyConfiguration(configure);

    /// <summary>Clears all global registrations and tracked container instances for the entire process.</summary>
    /// <remarks>
    /// This affects all <see cref="GlobalGenericFirstDependencyResolver"/> instances because registrations are global/static.
    /// </remarks>
    public static void Clear()
    {
        ServiceTypeRegistry.Clear();

        foreach (var clearAction in _clearActions)
        {
            clearAction();
        }

        _ = Interlocked.Exchange(ref _hasAnyRegistrations, 0);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T? GetService<T>()
    {
        ThrowIfDisposed();

        if (HasNeverRegistered())
        {
            return default;
        }

        if (Container<T>.TryGet(out var service))
        {
            return service;
        }

        return !ServiceTypeRegistry.HasNonGenericRegistrations(TypeCache<T>.Type) ? default : TryCastAndUnwrap<T>(ServiceTypeRegistry.GetService(TypeCache<T>.Type));
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T? GetService<T>(string? contract)
    {
        if (contract is null)
        {
            return GetService<T>();
        }

        ThrowIfDisposed();

        if (HasNeverRegistered())
        {
            return default;
        }

        if (ContractContainer<T>.TryGet(contract, out var contractService))
        {
            return contractService;
        }

        return !ServiceTypeRegistry.HasNonGenericRegistrations(TypeCache<T>.Type, contract) ? default : TryCastAndUnwrap<T>(ServiceTypeRegistry.GetService(TypeCache<T>.Type, contract));
    }

    /// <inheritdoc />
    public object? GetService(Type? serviceType)
    {
        ThrowIfDisposed();

        if (HasNeverRegistered())
        {
            return null;
        }

        serviceType ??= NullServiceType.CachedType;
        return RegistryResults.Unwrap(ServiceTypeRegistry.GetService(serviceType));
    }

    /// <inheritdoc />
    public object? GetService(Type? serviceType, string? contract)
    {
        ThrowIfDisposed();

        if (HasNeverRegistered())
        {
            return null;
        }

        serviceType ??= NullServiceType.CachedType;
        return RegistryResults.Unwrap(ServiceTypeRegistry.GetService(serviceType, contract));
    }

    /// <inheritdoc />
    public IEnumerable<T> GetServices<T>()
    {
        ThrowIfDisposed();

        if (HasNeverRegistered())
        {
            return [];
        }

        // Every generic registration is also added to the registry, so once a non-generic registration exists
        // the registry alone holds the full set in registration order.
        return ServiceTypeRegistry.HasNonGenericRegistrations(TypeCache<T>.Type)
            ? RegistryResults.Select<T>(ServiceTypeRegistry.GetServices(TypeCache<T>.Type))
            : Container<T>.GetAll();
    }

    /// <inheritdoc />
    public IEnumerable<T> GetServices<T>(string? contract)
    {
        if (contract is null)
        {
            return GetServices<T>();
        }

        ThrowIfDisposed();

        if (HasNeverRegistered())
        {
            return [];
        }

        // Every generic registration is also added to the registry, so once a non-generic registration exists
        // the registry alone holds the full set in registration order.
        return ServiceTypeRegistry.HasNonGenericRegistrations(TypeCache<T>.Type, contract)
            ? RegistryResults.Select<T>(ServiceTypeRegistry.GetServices(TypeCache<T>.Type, contract))
            : ContractContainer<T>.GetAll(contract);
    }

    /// <inheritdoc />
    public IEnumerable<object> GetServices(Type? serviceType)
    {
        ThrowIfDisposed();

        if (HasNeverRegistered())
        {
            return [];
        }

        serviceType ??= NullServiceType.CachedType;
        return UnwrapResults(ServiceTypeRegistry.GetServices(serviceType));
    }

    /// <inheritdoc />
    public IEnumerable<object> GetServices(Type? serviceType, string? contract)
    {
        if (contract is null)
        {
            return GetServices(serviceType);
        }

        ThrowIfDisposed();

        if (HasNeverRegistered())
        {
            return [];
        }

        serviceType ??= NullServiceType.CachedType;
        return UnwrapResults(ServiceTypeRegistry.GetServices(serviceType, contract));
    }

    /// <inheritdoc />
    public bool HasRegistration<T>() => !IsDisposedOrNeverRegistered() && (Container<T>.HasRegistrations || ServiceTypeRegistry.HasRegistration(TypeCache<T>.Type));

    /// <inheritdoc />
    public bool HasRegistration<T>(string? contract) =>
        contract is null
            ? HasRegistration<T>()
            : !IsDisposedOrNeverRegistered() && (ContractContainer<T>.HasRegistrations(contract) || ServiceTypeRegistry.HasRegistration(TypeCache<T>.Type, contract));

    /// <inheritdoc />
    public bool HasRegistration(Type? serviceType)
    {
        if (IsDisposedOrNeverRegistered())
        {
            return false;
        }

        serviceType ??= NullServiceType.CachedType;
        return ServiceTypeRegistry.HasRegistration(serviceType);
    }

    /// <inheritdoc />
    public bool HasRegistration(Type? serviceType, string? contract)
    {
        if (contract is null)
        {
            return HasRegistration(serviceType);
        }

        if (IsDisposedOrNeverRegistered())
        {
            return false;
        }

        serviceType ??= NullServiceType.CachedType;
        return ServiceTypeRegistry.HasRegistration(serviceType, contract);
    }

    /// <inheritdoc />
    public void Register<T>(Func<T?> factory)
    {
        ArgumentExceptionHelper.ThrowIfNull(factory);
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

        MarkRegistered();

        Container<T>.Add(factory);
        ServiceTypeRegistry.Register(TypeCache<T>.Type, () => factory());

        NotifyCallbackChanged(TypeCache<T>.Type, null);
    }

    /// <inheritdoc />
    public void Register<T>(Func<T?> factory, string? contract)
    {
        if (contract is null)
        {
            Register(factory);
            return;
        }

        ArgumentExceptionHelper.ThrowIfNull(factory);
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

        MarkRegistered();

        ContractContainer<T>.Add(factory, contract);
        ServiceTypeRegistry.Register(TypeCache<T>.Type, () => factory(), contract);

        NotifyCallbackChanged(TypeCache<T>.Type, contract);
    }

    /// <inheritdoc />
    public void Register(Func<object?> factory, Type? serviceType)
    {
        ArgumentExceptionHelper.ThrowIfNull(factory);
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

        serviceType ??= NullServiceType.CachedType;

        MarkRegistered();

        ServiceTypeRegistry.Register(serviceType, factory);
        ServiceTypeRegistry.TrackNonGenericRegistration(serviceType);

        NotifyCallbackChanged(serviceType, null);
    }

    /// <inheritdoc />
    public void Register(Func<object?> factory, Type? serviceType, string? contract)
    {
        if (contract is null)
        {
            Register(factory, serviceType);
            return;
        }

        ArgumentExceptionHelper.ThrowIfNull(factory);
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

        serviceType ??= NullServiceType.CachedType;

        MarkRegistered();

        ServiceTypeRegistry.Register(serviceType, factory, contract);
        ServiceTypeRegistry.TrackNonGenericRegistration(serviceType, contract);

        NotifyCallbackChanged(serviceType, contract);
    }

    /// <inheritdoc />
    public void Register<TService, TImplementation>()
        where TService : class
        where TImplementation : class, TService, new()
    {
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        MarkRegistered();

        Container<TService>.Add(static () => new TImplementation());
        ServiceTypeRegistry.Register(TypeCache<TService>.Type, static () => new TImplementation());

        NotifyCallbackChanged(TypeCache<TService>.Type, null);
    }

    /// <inheritdoc />
    public void Register<TService, TImplementation>(string? contract)
        where TService : class
        where TImplementation : class, TService, new()
    {
        if (contract is null)
        {
            Register<TService, TImplementation>();
            return;
        }

        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        MarkRegistered();

        ContractContainer<TService>.Add(static () => new TImplementation(), contract);
        ServiceTypeRegistry.Register(TypeCache<TService>.Type, static () => new TImplementation(), contract);

        NotifyCallbackChanged(TypeCache<TService>.Type, contract);
    }

    /// <inheritdoc />
    public void RegisterConstant<T>(T? value)
        where T : class
    {
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        MarkRegistered();

        _disposals.AddIfDisposable(value);

        Container<T>.Add(value);
        ServiceTypeRegistry.Register(TypeCache<T>.Type, () => value);

        NotifyCallbackChanged(TypeCache<T>.Type, null);
    }

    /// <inheritdoc />
    public void RegisterConstant<T>(T? value, string? contract)
        where T : class
    {
        if (contract is null)
        {
            RegisterConstant(value);
            return;
        }

        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        MarkRegistered();

        _disposals.AddIfDisposable(value);

        ContractContainer<T>.Add(value, contract);
        ServiceTypeRegistry.Register(TypeCache<T>.Type, () => value, contract);

        NotifyCallbackChanged(TypeCache<T>.Type, contract);
    }

    /// <inheritdoc />
    public void RegisterLazySingleton<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(Func<T?> valueFactory)
        where T : class
    {
        ArgumentExceptionHelper.ThrowIfNull(valueFactory);
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        MarkRegistered();

        var lazy = new Lazy<T?>(valueFactory, LazyThreadSafetyMode.ExecutionAndPublication);

        // Wrap lazy value access to dispose and throw if resolver was disposed during construction.
        Container<T>.Add(() =>
        {
            var value = lazy.Value;
            if (Volatile.Read(ref _disposed) != 0)
            {
                (value as IDisposable)?.Dispose();
                ObjectDisposedExceptionHelper.ThrowIf(true, this);
            }

            return value;
        });
        _disposals.AddLazy(lazy);

        ServiceTypeRegistry.Register(TypeCache<T>.Type, () =>
        {
            var value = lazy.Value;
            if (Volatile.Read(ref _disposed) != 0)
            {
                (value as IDisposable)?.Dispose();
                ObjectDisposedExceptionHelper.ThrowIf(true, this);
            }

            return value;
        });

        NotifyCallbackChanged(TypeCache<T>.Type, null);
    }

    /// <inheritdoc />
    public void RegisterLazySingleton<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(Func<T?> valueFactory, string? contract)
        where T : class
    {
        if (contract is null)
        {
            RegisterLazySingleton(valueFactory);
            return;
        }

        ArgumentExceptionHelper.ThrowIfNull(valueFactory);
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);
        MarkRegistered();

        var lazy = new Lazy<T?>(valueFactory, LazyThreadSafetyMode.ExecutionAndPublication);

        // Wrap lazy value access to dispose and throw if resolver was disposed during construction.
        ContractContainer<T>.Add(
            () =>
            {
                var value = lazy.Value;
                if (Volatile.Read(ref _disposed) != 0)
                {
                    (value as IDisposable)?.Dispose();
                    ObjectDisposedExceptionHelper.ThrowIf(true, this);
                }

                return value;
            },
            contract);
        _disposals.AddLazy(lazy);

        ServiceTypeRegistry.Register(
            TypeCache<T>.Type,
            () =>
            {
                var value = lazy.Value;
                if (Volatile.Read(ref _disposed) != 0)
                {
                    (value as IDisposable)?.Dispose();
                    ObjectDisposedExceptionHelper.ThrowIf(true, this);
                }

                return value;
            },
            contract);

        NotifyCallbackChanged(TypeCache<T>.Type, contract);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void UnregisterCurrent<T>() =>
        Unregister<T>(RegistrationRemoval.Current, null);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void UnregisterCurrent<T>(string? contract) =>
        Unregister<T>(RegistrationRemoval.Current, contract);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void UnregisterCurrent(Type? serviceType) =>
        Unregister(RegistrationRemoval.Current, serviceType, null);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void UnregisterCurrent(Type? serviceType, string? contract) =>
        Unregister(RegistrationRemoval.Current, serviceType, contract);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void UnregisterAll<T>() =>
        Unregister<T>(RegistrationRemoval.All, null);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void UnregisterAll<T>(string? contract) =>
        Unregister<T>(RegistrationRemoval.All, contract);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void UnregisterAll(Type? serviceType) =>
        Unregister(RegistrationRemoval.All, serviceType, null);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void UnregisterAll(Type? serviceType, string? contract) =>
        Unregister(RegistrationRemoval.All, serviceType, contract);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IDisposable ServiceRegistrationCallback<T>(Action<IDisposable> callback) =>
        ServiceRegistrationCallback<T>(null, callback);

    /// <inheritdoc />
    public IDisposable ServiceRegistrationCallback<T>(string? contract, Action<IDisposable> callback)
    {
        ArgumentExceptionHelper.ThrowIfNull(callback);
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

        var subscription = new CallbackSubscription(TypeCache<T>.Type, contract, () => callback(EmptyDisposable.Instance));

        AddCallback(subscription);
        PublishCallbackSnapshot();

        var disp = new ActionDisposable(() =>
        {
            RemoveCallback(subscription);
            PublishCallbackSnapshot();
        });

        // Invoke once per existing registration (without invoking factories). The registry also holds a copy of
        // every generic registration, so its count alone covers both kinds.
        var count = ServiceTypeRegistry.GetCount(TypeCache<T>.Type, contract);

        return RegistrationCallbacks.ReplayExisting(count, callback, disp);
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IDisposable ServiceRegistrationCallback(Type serviceType, Action<IDisposable> callback) =>
        ServiceRegistrationCallback(serviceType, null, callback);

    /// <inheritdoc />
    public IDisposable ServiceRegistrationCallback(Type serviceType, string? contract, Action<IDisposable> callback)
    {
        ArgumentExceptionHelper.ThrowIfNull(serviceType);
        ArgumentExceptionHelper.ThrowIfNull(callback);
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

        var subscription = new CallbackSubscription(serviceType, contract, () => callback(EmptyDisposable.Instance));

        AddCallback(subscription);
        PublishCallbackSnapshot();

        var disp = new ActionDisposable(() =>
        {
            RemoveCallback(subscription);
            PublishCallbackSnapshot();
        });

        // Invoke once per existing registration (without invoking factories).
        var count = ServiceTypeRegistry.GetCount(serviceType, contract);
        return RegistrationCallbacks.ReplayExisting(count, callback, disp);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (Interlocked.CompareExchange(ref _disposed, 1, 0) != 0)
        {
            return;
        }

        // Snapshot callbacks for lock-free invocation; clear lists under locks.
        var callbacks = Volatile.Read(ref _callbackSnapshot);

        var disposals = _disposals.TakeAll();

        lock (_callbackGate)
        {
            _callbackChanged.Clear();
            Volatile.Write(ref _callbackSnapshot, []);
        }

        // Invoke callbacks (exceptions suppressed).
        for (var i = 0; i < callbacks.Length; i++)
        {
            ResolverExceptionHelpers.RunSwallowingExceptions(callbacks[i].Callback);
        }

        // Run disposal actions (exceptions suppressed).
        if (disposals is not null)
        {
            for (var i = 0; i < disposals.Length; i++)
            {
                ResolverExceptionHelpers.RunSwallowingExceptions(disposals[i]);
            }
        }

        // Registrations live in process-wide static containers, so they are cleared here as well. Otherwise another
        // resolver instance could still hand out the constants and singletons that were just disposed above.
        Clear();
    }

    /// <summary>Registers a clear action for a static generic container.</summary>
    /// <param name="clearAction">Action that clears the container's registrations.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="clearAction"/> is <see langword="null"/>.</exception>
    internal static void RegisterClearAction(Action clearAction)
    {
        ArgumentExceptionHelper.ThrowIfNull(clearAction);
        _clearActions.Add(clearAction);
    }

    /// <summary>Returns <see langword="true"/> if the process has never observed a registration.</summary>
    /// <returns><see langword="true"/> if no registrations have occurred; otherwise <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool HasNeverRegistered() => Volatile.Read(ref _hasAnyRegistrations) == 0;

    /// <summary>Unwraps registry results by evaluating <see cref="NullServiceType"/> wrappers and filtering out nulls.</summary>
    /// <param name="results">Raw array returned by the type registry.</param>
    /// <returns>An array of unwrapped, non-null objects.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="results"/> is <see langword="null"/>.</exception>
    private static object[] UnwrapResults(object[] results)
    {
        ArgumentExceptionHelper.ThrowIfNull(results);
        return UnwrapArray(results);
    }

    /// <summary>Unwraps and null-filters an array result, reusing the source array when nothing changes.</summary>
    /// <param name="arr">The raw array returned by the type registry.</param>
    /// <returns>An array of unwrapped, non-null objects.</returns>
    private static object[] UnwrapArray(object[] arr)
    {
        var count = RegistryResults.CountUnwrapped(arr);
        if (count == 0)
        {
            return [];
        }

        // Fast path reuse: only when nothing is filtered and there are no wrappers to unwrap.
        if (count == arr.Length && !ContainsWrapper(arr))
        {
            return arr;
        }

        var output = new object[count];
        var idx = 0;
        for (var i = 0; i < arr.Length; i++)
        {
            var v = RegistryResults.Unwrap(arr[i]);
            if (v is null)
            {
                continue;
            }

            output[idx] = v;
            idx++;
        }

        return output;
    }

    /// <summary>Determines whether <paramref name="arr"/> contains any <see cref="NullServiceType"/> wrapper.</summary>
    /// <param name="arr">The raw array returned by the type registry.</param>
    /// <returns><see langword="true"/> if a wrapper is present; otherwise <see langword="false"/>.</returns>
    private static bool ContainsWrapper(object[] arr)
    {
        for (var i = 0; i < arr.Length; i++)
        {
            if (arr[i] is NullServiceType)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Unwraps a possible <see cref="NullServiceType"/> marker and casts the result to <typeparamref name="T"/>.</summary>
    /// <typeparam name="T">The expected service type.</typeparam>
    /// <param name="value">The resolved value to unwrap and cast.</param>
    /// <returns>The value cast to <typeparamref name="T"/>, or <see langword="default"/> when it is not compatible.</returns>
#if NET8_0_OR_GREATER
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
#else
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
#endif
    private static T? TryCastAndUnwrap<T>(object? value)
    {
        var unwrapped = RegistryResults.Unwrap(value);
        return unwrapped is T typed ? typed : default;
    }

    /// <summary>Marks the global resolver as having at least one registration.</summary>
    /// <remarks>
    /// This enables a fast resolve path that avoids unnecessary container/registry lookups when no registrations exist.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void MarkRegistered()
    {
        if (Volatile.Read(ref _hasAnyRegistrations) != 0)
        {
            return;
        }

        _ = Interlocked.CompareExchange(ref _hasAnyRegistrations, 1, 0);
    }

    /// <summary>Throws when this resolver has been disposed.</summary>
    /// <exception cref="ObjectDisposedException">Thrown when the resolver has been disposed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ThrowIfDisposed() => ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

    /// <summary>Returns <see langword="true"/> when this resolver is disposed or the process has never observed a registration.</summary>
    /// <returns><see langword="true"/> when no registration can be reported; otherwise <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool IsDisposedOrNeverRegistered() => Volatile.Read(ref _disposed) != 0 || HasNeverRegistered();

    /// <summary>Removes the current or every generic registration of <typeparamref name="T"/>, and its registry copy.</summary>
    /// <typeparam name="T">The service type.</typeparam>
    /// <param name="removal">Whether the most recent registration or every registration is removed.</param>
    /// <param name="contract">The contract, or <see langword="null"/> for the default registrations.</param>
    /// <exception cref="ObjectDisposedException">Thrown when the resolver has been disposed.</exception>
    private void Unregister<T>(RegistrationRemoval removal, string? contract)
    {
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

        switch (removal, contract)
        {
            case (RegistrationRemoval.Current, null):
                {
                    Container<T>.RemoveCurrent();
                    break;
                }

            case (RegistrationRemoval.Current, { } named):
                {
                    ContractContainer<T>.RemoveCurrent(named);
                    break;
                }

            case (_, null):
                {
                    Container<T>.Clear();
                    break;
                }

            case (_, { } named):
                {
                    ContractContainer<T>.Clear(named);
                    break;
                }
        }

        RemoveFromRegistry(removal, TypeCache<T>.Type, contract);
    }

    /// <summary>Removes the current or every registration of <paramref name="serviceType"/> from the non-generic registry.</summary>
    /// <param name="removal">Whether the most recent registration or every registration is removed.</param>
    /// <param name="serviceType">The service type, or <see langword="null"/> for the null service type.</param>
    /// <param name="contract">The contract, or <see langword="null"/> for the default registrations.</param>
    /// <exception cref="ObjectDisposedException">Thrown when the resolver has been disposed.</exception>
    private void Unregister(RegistrationRemoval removal, Type? serviceType, string? contract)
    {
        ObjectDisposedExceptionHelper.ThrowIf(Volatile.Read(ref _disposed) != 0, this);

        RemoveFromRegistry(removal, serviceType ?? NullServiceType.CachedType, contract);
    }

    /// <summary>Removes registrations from the non-generic registry and tells the registration callbacks.</summary>
    /// <param name="removal">Whether the most recent registration or every registration is removed.</param>
    /// <param name="serviceType">The service type.</param>
    /// <param name="contract">The contract, or <see langword="null"/> for the default registrations.</param>
    private void RemoveFromRegistry(RegistrationRemoval removal, Type serviceType, string? contract)
    {
        if (removal == RegistrationRemoval.Current)
        {
            ServiceTypeRegistry.UnregisterCurrent(serviceType, contract);
        }
        else
        {
            ServiceTypeRegistry.UnregisterAll(serviceType, contract);
        }

        NotifyCallbackChanged(serviceType, contract);
    }

    /// <summary>Adds a registration-change callback.</summary>
    /// <param name="subscription">The callback, with the service type and contract it listens to.</param>
    private void AddCallback(CallbackSubscription subscription)
    {
        lock (_callbackGate)
        {
            _callbackChanged.Add(subscription);
        }
    }

    /// <summary>Removes a registration-change callback.</summary>
    /// <param name="subscription">The callback to remove.</param>
    private void RemoveCallback(CallbackSubscription subscription)
    {
        lock (_callbackGate)
        {
            _ = _callbackChanged.Remove(subscription);
        }
    }

    /// <summary>Publishes a fresh snapshot of callbacks for lock-free invocation.</summary>
    /// <remarks>
    /// Allocates an array containing the current callbacks and publishes it via <see cref="Volatile.Write{T}(ref T, T)"/>.
    /// </remarks>
    private void PublishCallbackSnapshot()
    {
        lock (_callbackGate)
        {
            Volatile.Write(ref _callbackSnapshot, [.. _callbackChanged]);
        }
    }

    /// <summary>Applies constructor-supplied bulk registrations against this fully-constructed instance.</summary>
    /// <param name="configure">Optional delegate that performs registrations against this resolver.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ApplyConfiguration(Action<IMutableDependencyResolver>? configure) => configure?.Invoke(this);

    /// <summary>Notifies the callbacks listening to one service type and contract that its registrations changed.</summary>
    /// <param name="serviceType">The service type whose registrations changed.</param>
    /// <param name="contract">The contract whose registrations changed, if any.</param>
    /// <remarks>
    /// Uses a published snapshot and suppresses exceptions thrown by callback implementations.
    /// </remarks>
    [ExcludeFromCodeCoverage] // Defensive: disposed guard only fires under a concurrent Dispose; the notify body stays covered in InvokeRegistrationCallbacks.
    private void NotifyCallbackChanged(Type serviceType, string? contract)
    {
        if (Volatile.Read(ref _disposed) != 0)
        {
            return;
        }

        InvokeRegistrationCallbacks(serviceType, contract);
    }

    /// <summary>Invokes the published callbacks listening to one service type and contract, suppressing exceptions thrown by callback implementations.</summary>
    /// <param name="serviceType">The service type whose registrations changed.</param>
    /// <param name="contract">The contract whose registrations changed, if any.</param>
    private void InvokeRegistrationCallbacks(Type serviceType, string? contract)
    {
        var callbacks = Volatile.Read(ref _callbackSnapshot);
        for (var i = 0; i < callbacks.Length; i++)
        {
            // A callback only hears about the service type and contract it subscribed to.
            if (callbacks[i].ServiceType == serviceType && string.Equals(callbacks[i].Contract, contract, StringComparison.Ordinal))
            {
                ResolverExceptionHelpers.RunSwallowingExceptions(callbacks[i].Callback);
            }
        }
    }

    /// <summary>A registration callback with the service type and contract it listens to.</summary>
    /// <param name="ServiceType">The service type the callback listens to.</param>
    /// <param name="Contract">The contract the callback listens to, or <see langword="null"/> for the default registrations.</param>
    /// <param name="Callback">The action that runs when a matching registration changes.</param>
    private readonly record struct CallbackSubscription(Type ServiceType, string? Contract, Action Callback);
}
