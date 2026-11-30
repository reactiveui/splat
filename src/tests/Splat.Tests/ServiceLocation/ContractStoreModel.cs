// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CsCheck;

namespace Splat.Tests.ServiceLocation;

/// <summary>A dictionary-of-lists model that the contract container property tests compare each container against.</summary>
internal static class ContractStoreModel
{
    /// <summary>The operation code for adding a constant instance.</summary>
    private const int AddInstanceOperation = 0;

    /// <summary>The operation code for adding a factory that returns a value.</summary>
    private const int AddFactoryOperation = 1;

    /// <summary>The operation code for adding a factory that returns null.</summary>
    private const int AddNullFactoryOperation = 2;

    /// <summary>The operation code for removing the newest registration.</summary>
    private const int RemoveCurrentOperation = 3;

    /// <summary>The operation code for clearing one contract.</summary>
    private const int ClearOperation = 4;

    /// <summary>The operation code for clearing every contract.</summary>
    private const int ClearAllOperation = 5;

    /// <summary>The largest value an operation carries.</summary>
    private const int LargestValue = 99;

    /// <summary>The longest operation sequence generated.</summary>
    private const int LongestSequence = 60;

    /// <summary>Gets the contract pool for containers that accept null: null, empty, whitespace, unicode and plain names.</summary>
    internal static string?[] NullableContracts { get; } = [null, string.Empty, " ", "café✓", "a"];

    /// <summary>Gets the contract pool for containers that reject null.</summary>
    internal static string?[] NonNullContracts { get; } = [string.Empty, " ", "café✓", "a"];

    /// <summary>Gets the contract pool for containers that have no contracts.</summary>
    internal static string?[] SingleContract { get; } = [string.Empty];

    /// <summary>Creates a generator of operation sequences as (operation, contract index, value) triples.</summary>
    /// <param name="contractCount">The number of contracts in the pool being used.</param>
    /// <returns>The generator.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Gen<(int Operation, int ContractIndex, int Value)[]> Operations(int contractCount) =>
        Gen.Select(
            Gen.Int[AddInstanceOperation, ClearAllOperation],
            Gen.Int[0, contractCount - 1],
            Gen.Int[0, LargestValue]).Array[0, LongestSequence];

    /// <summary>Applies the operations to the container and the model, checking they agree after every step.</summary>
    /// <param name="store">The container under test.</param>
    /// <param name="contracts">The contract pool the operations index into.</param>
    /// <param name="operations">The operations to apply.</param>
    /// <param name="cancellationToken">A token that cancels the run.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    internal static async Task VerifyAsync(
        ContractStoreAdapter store,
        string?[] contracts,
        (int Operation, int ContractIndex, int Value)[] operations,
        CancellationToken cancellationToken)
    {
        var model = new Dictionary<string, List<int?>>(StringComparer.Ordinal);
        store.ClearAll();

        foreach (var (operation, contractIndex, value) in operations)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Apply(store, model, operation, contracts[contractIndex], value);

            foreach (var poolContract in contracts)
            {
                await AssertMatchesAsync(store, model, poolContract ?? string.Empty);
            }
        }

        store.ClearAll();
    }

    /// <summary>Applies one operation to the container and the model.</summary>
    /// <param name="store">The container under test.</param>
    /// <param name="model">The model.</param>
    /// <param name="operation">The operation code.</param>
    /// <param name="contract">The contract the operation targets.</param>
    /// <param name="value">The value an added registration carries.</param>
    private static void Apply(ContractStoreAdapter store, Dictionary<string, List<int?>> model, int operation, string? contract, int value)
    {
        var key = contract ?? string.Empty;
        if (operation == AddInstanceOperation)
        {
            store.AddInstance(contract, new(value));
            GetList(model, key).Add(value);
        }
        else if (operation == AddFactoryOperation)
        {
            store.AddFactory(contract, () => new(value));
            GetList(model, key).Add(value);
        }
        else if (operation == AddNullFactoryOperation)
        {
            store.AddFactory(contract, static () => null);
            GetList(model, key).Add(null);
        }
        else if (operation == RemoveCurrentOperation)
        {
            store.RemoveCurrent(key);
            if (model.TryGetValue(key, out var list) && list.Count > 0)
            {
                list.RemoveAt(list.Count - 1);
            }
        }
        else if (operation == ClearOperation)
        {
            store.Clear(key);
            _ = model.Remove(key);
        }
        else
        {
            store.ClearAll();
            model.Clear();
        }
    }

    /// <summary>Gets or creates the model list for a contract.</summary>
    /// <param name="model">The model.</param>
    /// <param name="key">The normalized contract.</param>
    /// <returns>The list of values, with null standing for a factory that returns null.</returns>
    private static List<int?> GetList(Dictionary<string, List<int?>> model, string key) =>
        CollectionsMarshal.GetValueRefOrAddDefault(model, key, out _) ??= [];

    /// <summary>Asserts the container reports what the model expects for one contract.</summary>
    /// <param name="store">The container under test.</param>
    /// <param name="model">The model.</param>
    /// <param name="key">The normalized contract.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    private static async Task AssertMatchesAsync(ContractStoreAdapter store, Dictionary<string, List<int?>> model, string key)
    {
        var expected = model.TryGetValue(key, out var list) ? list : [];
        var expectedNewest = expected.Count == 0 ? null : expected[^1];

        await Assert.That(store.HasRegistrations(key)).IsEqualTo(expected.Count > 0);
        await Assert.That(store.TryGet(key)?.Value).IsEqualTo(expectedNewest);
        await Assert.That(store.GetAll(key).Select(static service => service.Value).SequenceEqual(expected.OfType<int>())).IsTrue();
    }
}
