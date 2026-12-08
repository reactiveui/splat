// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

using Splat.Common.Test;

namespace Splat.Tests.ServiceLocation;

/// <summary>Property-based tests for <see cref="FuncDependencyResolver"/>, backed by a dictionary-of-lists store.</summary>
[InheritsTests]
public sealed class FuncDependencyResolverPropertyTests : BaseDependencyResolverPropertyTests<FuncDependencyResolver>
{
    /// <inheritdoc/>
    protected override bool DisposesConstants => false;

    /// <summary>Verifies a callback on the default contract hears registrations made with a null contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegistrationCallbacksTreatANullContractAsTheDefaultOne()
    {
        using var resolver = GetDependencyResolver();
        var calls = 0;
        using var subscription = resolver.ServiceRegistrationCallback<string>(_ => calls++);

        resolver.Register(static () => "value", (string?)null);

        await Assert.That(calls).IsEqualTo(1);
    }

    /// <inheritdoc/>
    protected override FuncDependencyResolver GetDependencyResolver()
    {
        var services = new Dictionary<(Type Type, string Contract), List<Func<object?>>>();

        return new(
            getAllServices: (type, contract) => services.TryGetValue(Key(type, contract), out var list) && list.Count > 0
                ? [.. list.Select(static factory => factory()).OfType<object>()]
                : NullArgument.Of<IEnumerable<object>>(null),
            register: (factory, type, contract) => Add(services, Key(type, contract), factory),
            unregisterCurrent: (type, contract) => RemoveCurrent(services, Key(type, contract)),
            unregisterAll: (type, contract) => services.Remove(Key(type, contract)));
    }

    /// <summary>Normalizes a service type and contract into the store key.</summary>
    /// <param name="type">The service type.</param>
    /// <param name="contract">The contract, or null for the default contract.</param>
    /// <returns>The key.</returns>
    private static (Type Type, string Contract) Key(Type? type, string? contract) =>
        (type ?? NullServiceType.CachedType, contract ?? string.Empty);

    /// <summary>Appends a factory under a key.</summary>
    /// <param name="services">The store.</param>
    /// <param name="key">The key.</param>
    /// <param name="factory">The factory.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Add(Dictionary<(Type Type, string Contract), List<Func<object?>>> services, (Type Type, string Contract) key, Func<object?> factory) =>
        (CollectionsMarshal.GetValueRefOrAddDefault(services, key, out _) ??= []).Add(factory);

    /// <summary>Removes the newest factory under a key, dropping the key when it empties.</summary>
    /// <param name="services">The store.</param>
    /// <param name="key">The key.</param>
    private static void RemoveCurrent(Dictionary<(Type Type, string Contract), List<Func<object?>>> services, (Type Type, string Contract) key)
    {
        if (!services.TryGetValue(key, out var list))
        {
            return;
        }

        list.RemoveAt(list.Count - 1);
        if (list.Count == 0)
        {
            _ = services.Remove(key);
        }
    }
}
