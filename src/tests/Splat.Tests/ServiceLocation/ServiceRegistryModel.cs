// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using CsCheck;

namespace Splat.Tests.ServiceLocation;

/// <summary>A dictionary-of-lists model that the service type registry property tests compare each registry against.</summary>
internal static class ServiceRegistryModel
{
    /// <summary>The operation code for registering a factory.</summary>
    private const int RegisterOperation = 0;

    /// <summary>The operation code for registering a factory and tracking it as a non-generic registration.</summary>
    private const int RegisterNonGenericOperation = 1;

    /// <summary>The operation code for removing the newest factory.</summary>
    private const int UnregisterCurrentOperation = 2;

    /// <summary>The operation code for removing every factory for a key.</summary>
    private const int UnregisterAllOperation = 3;

    /// <summary>The operation code for clearing the registry.</summary>
    private const int ClearOperation = 4;

    /// <summary>The value a factory uses to return null.</summary>
    private const int NullValue = -1;

    /// <summary>The largest value an operation carries.</summary>
    private const int LargestValue = 99;

    /// <summary>The longest operation sequence generated.</summary>
    private const int LongestSequence = 60;

    /// <summary>Gets the service types the operations use.</summary>
    internal static Type[] ServiceTypes { get; } = [typeof(ContainerPropertyService), typeof(ContractStoreAdapter), typeof(RegistryAdapter)];

    /// <summary>Gets the contract pool: null, empty, whitespace, unicode and a plain name.</summary>
    internal static string?[] Contracts { get; } = [null, string.Empty, " ", "café✓", "a"];

    /// <summary>Gets the generator of operation sequences as (operation, type index, contract index, value) tuples.</summary>
    internal static Gen<(int Operation, int TypeIndex, int ContractIndex, int Value)[]> Operations { get; } =
        Gen.Select(
            Gen.Int[RegisterOperation, ClearOperation],
            Gen.Int[0, ServiceTypes.Length - 1],
            Gen.Int[0, Contracts.Length - 1],
            Gen.Int[NullValue, LargestValue]).Array[0, LongestSequence];

    /// <summary>Applies the operations to the registry and the model, checking they agree after every step.</summary>
    /// <param name="registry">The registry under test.</param>
    /// <param name="normalize">Maps a contract to the key the registry stores it under.</param>
    /// <param name="operations">The operations to apply.</param>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    internal static async Task VerifyAsync(
        RegistryAdapter registry,
        Func<string?, string?> normalize,
        (int Operation, int TypeIndex, int ContractIndex, int Value)[] operations,
        CancellationToken cancellationToken)
    {
        var lists = new Dictionary<(Type ServiceType, string? Contract), List<int>>();
        var tracked = new HashSet<(Type ServiceType, string? Contract)>();
        registry.Clear();

        foreach (var (operation, typeIndex, contractIndex, value) in operations)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var type = ServiceTypes[typeIndex];
            var contract = Contracts[contractIndex];
            Apply(registry, lists, tracked, operation, (type, contract), (type, normalize(contract)), value);
            await AssertMatchesAsync(registry, normalize, lists, tracked);
        }

        registry.Clear();
    }

    /// <summary>Applies one operation to the registry and the model.</summary>
    /// <param name="registry">The registry under test.</param>
    /// <param name="lists">The model's factory values per key.</param>
    /// <param name="tracked">The model's tracked non-generic keys.</param>
    /// <param name="operation">The operation code.</param>
    /// <param name="target">The service type and contract as given to the registry.</param>
    /// <param name="key">The service type and contract as the registry stores them.</param>
    /// <param name="value">The value a registered factory returns.</param>
    private static void Apply(
        RegistryAdapter registry,
        Dictionary<(Type ServiceType, string? Contract), List<int>> lists,
        HashSet<(Type ServiceType, string? Contract)> tracked,
        int operation,
        (Type ServiceType, string? Contract) target,
        (Type ServiceType, string? Contract) key,
        int value)
    {
        if (operation is RegisterOperation or RegisterNonGenericOperation)
        {
            if (operation == RegisterNonGenericOperation)
            {
                registry.Track(target.ServiceType, target.Contract);
                _ = tracked.Add(key);
            }

            registry.Register(target.ServiceType, () => value == NullValue ? null : value, target.Contract);
            CollectionsMarshal.GetValueRefOrAddDefault(lists, key, out _) ??= [];
            lists[key].Add(value);
        }
        else if (operation == UnregisterCurrentOperation)
        {
            registry.UnregisterCurrent(target.ServiceType, target.Contract);
            if (lists.TryGetValue(key, out var list))
            {
                list.RemoveAt(list.Count - 1);
                if (list.Count == 0)
                {
                    _ = lists.Remove(key);
                    _ = tracked.Remove(key);
                }
            }
        }
        else if (operation == UnregisterAllOperation)
        {
            registry.UnregisterAll(target.ServiceType, target.Contract);
            if (lists.Remove(key))
            {
                _ = tracked.Remove(key);
            }
        }
        else
        {
            registry.Clear();
            lists.Clear();
            tracked.Clear();
        }
    }

    /// <summary>Asserts the registry reports what the model expects for every type and contract.</summary>
    /// <param name="registry">The registry under test.</param>
    /// <param name="normalize">Maps a contract to the key the registry stores it under.</param>
    /// <param name="lists">The model's factory values per key.</param>
    /// <param name="tracked">The model's tracked non-generic keys.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    private static async Task AssertMatchesAsync(
        RegistryAdapter registry,
        Func<string?, string?> normalize,
        Dictionary<(Type ServiceType, string? Contract), List<int>> lists,
        HashSet<(Type ServiceType, string? Contract)> tracked)
    {
        foreach (var type in ServiceTypes)
        {
            foreach (var contract in Contracts)
            {
                var key = (type, normalize(contract));
                var expected = lists.TryGetValue(key, out var list) ? list : [];
                var expectedNewest = expected.Count == 0 || expected[^1] == NullValue ? null : (object)expected[^1];

                await Assert.That(registry.GetService(type, contract)).IsEqualTo(expectedNewest);
                await Assert.That(registry.GetServices(type, contract).Cast<int>().SequenceEqual(expected.Where(static item => item != NullValue))).IsTrue();
                await Assert.That(registry.GetCount(type, contract)).IsEqualTo(expected.Count);
                await Assert.That(registry.HasRegistration(type, contract)).IsEqualTo(expected.Count > 0);
                await Assert.That(registry.HasNonGenericRegistrations(type, contract)).IsEqualTo(tracked.Contains(key));
            }
        }

        var expectedFactoryResults = lists.Values.SelectMany(static items => items).Order().ToArray();
        var actualFactoryResults = registry.GetAllFactoriesForDisposal()
            .Select(static factory => factory() is int number ? number : NullValue)
            .Order()
            .ToArray();
        await Assert.That(actualFactoryResults.SequenceEqual(expectedFactoryResults)).IsTrue();
    }
}
