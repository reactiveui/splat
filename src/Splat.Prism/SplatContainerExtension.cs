// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Splat.Prism;

/// <summary>
/// Provides an implementation of the Prism container extension using the Splat dependency resolver. Enables
/// registration and resolution of services and types for dependency injection within Prism applications.
/// </summary>
/// <remarks>This extension integrates the Splat dependency resolver with the Prism container abstraction,
/// allowing Prism-based applications to use Splat for service registration and resolution. Most scoped and advanced
/// registration features are not supported and will throw exceptions if used. The container is primarily intended for
/// simple singleton and transient registrations. Thread safety is provided for registration mappings. Disposing the
/// extension resets the global Splat locator to its default state.</remarks>
[System.Diagnostics.DebuggerDisplay("SplatContainerExtension: {Instance}")]
public class SplatContainerExtension : IContainerExtension<IDependencyResolver>, IDisposable
{
    /// <summary>Message thrown when a scoped-container operation is requested.</summary>
    private const string ScopedNotSupportedMessage = "Scoped containers are not supported by Prism.";

    /// <summary>Message thrown when a requested type cannot be created.</summary>
    private const string CouldNotCreateTypeMessage = "Could not create type";

    /// <summary>Message thrown when a supplied value is not valid.</summary>
    private const string MustBeValidValueMessage = "Must be a valid value";

    /// <summary>Maps a (type, contract) key to the concrete type registered for it.</summary>
    private readonly ConcurrentDictionary<(Type Type, string? Contract), Type> _types = new();

    /// <summary>Action run on disposal to reset the global Splat locator; <see langword="null"/> once invoked.</summary>
    private Action? _disposeAction;

    /// <summary>Initializes a new instance of the <see cref="SplatContainerExtension"/> class.</summary>
    public SplatContainerExtension()
    {
        AppLocator.SetLocator(Instance);
        _disposeAction = static () => AppLocator.SetLocator(new InstanceGenericFirstDependencyResolver());
    }

    /// <summary>Gets the dependency resolver.</summary>
    public IDependencyResolver Instance { get; } = new InstanceGenericFirstDependencyResolver();

    /// <inheritdoc/>
    public IScopedProvider CurrentScope =>
        throw new NotSupportedException(ScopedNotSupportedMessage);

    /// <inheritdoc/>
    public IScopedProvider CreateScope() =>
        throw new NotSupportedException(ScopedNotSupportedMessage);

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc/>
    public IContainerRegistry RegisterScoped(Type type, Func<IContainerProvider, object> factoryMethod) =>
        throw new NotSupportedException(ScopedNotSupportedMessage);

    /// <inheritdoc/>
    public IContainerRegistry RegisterScoped(Type from, Type to) =>
        throw new NotSupportedException(ScopedNotSupportedMessage);

    /// <inheritdoc/>
    public IContainerRegistry RegisterScoped(Type type, Func<object> factoryMethod) =>
        throw new NotSupportedException(ScopedNotSupportedMessage);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsRegistered(Type type) =>
        Instance.HasRegistration(type);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsRegistered(Type type, string name) =>
        Instance.HasRegistration(type, name);

    /// <inheritdoc/>
    public IContainerRegistry RegisterManySingleton(Type type, params Type[] serviceTypes) =>
        throw new NotSupportedException("Many registration is not supported by Prism.");

    /// <inheritdoc/>
    public IContainerRegistry Register(Type from, Type to)
    {
        _types[(from, null)] = to;
        Instance.Register(CreateInstanceFactory(to), from);
        return this;
    }

    /// <summary>Registers an object with the default registration func.</summary>
    /// <param name="from">The type to transform from.</param>
    /// <param name="to">The type to transform to.</param>
    /// <param name="defaultCreationFunc">A creation func for generating the type.</param>
    /// <returns>The container registry for builder operations.</returns>
    public IContainerRegistry Register(Type from, Type to, Func<object> defaultCreationFunc)
    {
        _types[(from, null)] = to;
        Instance.Register(defaultCreationFunc, from);
        return this;
    }

    /// <inheritdoc/>
    public IContainerRegistry Register(Type from, Type to, string name)
    {
        _types[(from, name)] = to;
        Instance.Register(CreateInstanceFactory(to), from, name);
        return this;
    }

    /// <inheritdoc/>
    public IContainerRegistry Register(Type type, Func<object> factoryMethod)
    {
        Instance.Register(factoryMethod, type);
        return this;
    }

    /// <inheritdoc/>
    public IContainerRegistry Register(Type type, Func<IContainerProvider, object> factoryMethod)
    {
        Instance.Register(() => factoryMethod(this), type);
        return this;
    }

    /// <summary>Registers an object with the default registration func.</summary>
    /// <param name="from">The type to transform from.</param>
    /// <param name="to">The type to transform to.</param>
    /// <param name="name">The contract name.</param>
    /// <param name="defaultCreationFunc">A creation func for generating the type.</param>
    /// <returns>The container registry for builder operations.</returns>
    public IContainerRegistry Register(Type from, Type to, string name, Func<object> defaultCreationFunc)
    {
        _types[(from, name)] = to;
        Instance.Register(defaultCreationFunc, from, name);
        return this;
    }

    /// <inheritdoc/>
    public IContainerRegistry RegisterMany(Type type, params Type[] serviceTypes)
    {
        if (serviceTypes is null)
        {
            return this;
        }

        foreach (var serviceType in serviceTypes)
        {
            Instance.Register(() => Activator.CreateInstance(type) ?? throw new InvalidOperationException(CouldNotCreateTypeMessage), serviceType);
        }

        return this;
    }

    /// <inheritdoc/>
    public IContainerRegistry RegisterInstance(Type type, object instance)
    {
        Instance.RegisterConstant(instance, type);
        return this;
    }

    /// <inheritdoc/>
    public IContainerRegistry RegisterInstance(Type type, object instance, string name)
    {
        Instance.RegisterConstant(instance, type, name);
        return this;
    }

    /// <inheritdoc/>
    public IContainerRegistry RegisterSingleton(Type from, Type to)
    {
        _types[(from, null)] = to;
        Instance.RegisterLazySingleton(CreateInstanceFactory(to), from);
        return this;
    }

    /// <summary>Registers an object with the default registration func.</summary>
    /// <param name="from">The type to transform from.</param>
    /// <param name="to">The type to transform to.</param>
    /// <param name="defaultCreationFunc">A creation func for generating the type.</param>
    /// <returns>The container registry for builder operations.</returns>
    public IContainerRegistry RegisterSingleton(Type from, Type to, Func<object> defaultCreationFunc)
    {
        _types[(from, null)] = to;
        Instance.RegisterLazySingleton(defaultCreationFunc, from);
        return this;
    }

    /// <summary>Registers an object with the default registration func.</summary>
    /// <param name="from">The type to transform from.</param>
    /// <param name="to">The type to transform to.</param>
    /// <param name="name">The contract name.</param>
    /// <param name="defaultCreationFunc">A creation func for generating the type.</param>
    /// <returns>The container registry for builder operations.</returns>
    public IContainerRegistry RegisterSingleton(Type from, Type to, string name, Func<object> defaultCreationFunc)
    {
        _types[(from, name)] = to;
        Instance.RegisterLazySingleton(defaultCreationFunc, from, name);
        return this;
    }

    /// <inheritdoc/>
    public IContainerRegistry RegisterSingleton(Type from, Type to, string name)
    {
        _types[(from, name)] = to;
        Instance.RegisterLazySingleton(CreateInstanceFactory(to), from, name);
        return this;
    }

    /// <inheritdoc/>
    public IContainerRegistry RegisterSingleton(Type type, Func<object> factoryMethod) =>
        throw new NotSupportedException("Singleton registration is not supported by Prism.");

    /// <inheritdoc/>
    public IContainerRegistry RegisterSingleton(Type type, Func<IContainerProvider, object> factoryMethod) =>
        throw new NotSupportedException("Singleton registration is not supported by Prism.");

    /// <inheritdoc/>
    public object Resolve(Type type) => Instance.GetService(type) ?? throw new InvalidOperationException(MustBeValidValueMessage);

    /// <inheritdoc/>
    [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1316:Tuple element names should use correct casing", Justification = "Existing API")]
    public object Resolve(Type type, params (Type Type, object Instance)[] parameters) =>
        (_types.TryGetValue((type, null), out var resolvedType)
            ? Activate(resolvedType, ToActivationArguments(parameters))
            : null) ?? throw new InvalidOperationException(MustBeValidValueMessage);

    /// <inheritdoc/>
    public object Resolve(Type type, string name) =>
        Instance.GetService(type, name) ?? throw new InvalidOperationException(MustBeValidValueMessage);

    /// <inheritdoc/>
    [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1316:Tuple element names should use correct casing", Justification = "Existing API")]
    public object Resolve(Type type, string name, params (Type Type, object Instance)[] parameters) =>
        (_types.TryGetValue((type, name), out var resolvedType)
            ? Activate(resolvedType, ToActivationArguments(parameters))
            : null) ?? throw new InvalidOperationException(MustBeValidValueMessage);

    /// <summary>Disposes data associated with the extension.</summary>
    /// <param name="isDisposing">If we are getting called by the Dispose() method rather than a finalizer.</param>
    protected virtual void Dispose(bool isDisposing)
    {
        if (!isDisposing)
        {
            return;
        }

        Interlocked.Exchange(ref _disposeAction, null)?.Invoke();
        _types.Clear();
    }

    /// <summary>Creates the registered implementation with the supplied constructor arguments.</summary>
    /// <param name="type">The registered implementation.</param>
    /// <param name="arguments">The constructor arguments.</param>
    /// <returns>The activated instance.</returns>
    /// <exception cref="InvalidOperationException">No compatible constructor can create an instance.</exception>
    private static object Activate(Type type, object[] arguments)
    {
        try
        {
            return Activator.CreateInstance(type, arguments) ?? throw new InvalidOperationException(CouldNotCreateTypeMessage);
        }
        catch (MissingMethodException exception)
        {
            // A registration without a compatible constructor cannot satisfy this resolve request.
            throw new InvalidOperationException(CouldNotCreateTypeMessage, exception);
        }
    }

    /// <summary>Packs the supplied instances into the single activation argument the constructor receives.</summary>
    /// <param name="parameters">The parameter pairs supplied by the caller.</param>
    /// <returns>One argument: the instances, in the order the caller supplied them.</returns>
    [SuppressMessage("StyleCop.CSharp.NamingRules", "SA1316:Tuple element names should use correct casing", Justification = "Existing API")]
    private static object[] ToActivationArguments((Type Type, object Instance)[] parameters)
    {
        var instances = new object[parameters.Length];
        for (var i = 0; i < parameters.Length; i++)
        {
            instances[i] = parameters[i].Instance;
        }

        return [instances];
    }

    /// <summary>Builds the factory that creates a new <paramref name="type"/> through its parameterless constructor.</summary>
    /// <param name="type">The type each call creates.</param>
    /// <returns>A factory that creates the type, or throws when it cannot.</returns>
    private static Func<object> CreateInstanceFactory(Type type) =>
        () => Activator.CreateInstance(type) ?? throw new InvalidOperationException(CouldNotCreateTypeMessage);
}
