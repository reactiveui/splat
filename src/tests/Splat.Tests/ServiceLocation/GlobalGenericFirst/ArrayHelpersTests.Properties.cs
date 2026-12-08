// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

using Splat.Common.Test;

namespace Splat.Tests.ServiceLocation.GenericFirst;

/// <summary>Property-based tests for <see cref="ArrayHelpers"/> and <see cref="ArrayHelpers.Entry{TValue}"/>.</summary>
public partial class ArrayHelpersTests
{
    /// <summary>The operation code for an Add call.</summary>
    private const int AddOperation = 0;

    /// <summary>The operation code for a RemoveCurrent call.</summary>
    private const int RemoveCurrentOperation = 1;

    /// <summary>The operation code for a Remove call.</summary>
    private const int RemoveOperation = 2;

    /// <summary>The operation code for a Clear call.</summary>
    private const int ClearOperation = 3;

    /// <summary>The number of distinct values, small enough that Remove often finds a match and duplicates occur.</summary>
    private const int ValueSpace = 5;

    /// <summary>The longest operation sequence generated.</summary>
    private const int LongestSequence = 60;

    /// <summary>The largest number of entries generated for the copy tests.</summary>
    private const int LargestEntryCount = 6;

    /// <summary>The longest item list generated for one entry.</summary>
    private const int LongestItemList = 8;

    /// <summary>The value used by the instance registrations in the materialization test.</summary>
    private const string InstanceValue = "instance";

    /// <summary>The value produced by the factory registrations in the materialization test.</summary>
    private const string FactoryValue = "factory";

    /// <summary>The registration kind for an instance that is null.</summary>
    private const int NullInstanceKind = 0;

    /// <summary>The registration kind for an instance that has a value.</summary>
    private const int ValueInstanceKind = 1;

    /// <summary>The registration kind for a factory that returns null.</summary>
    private const int NullFactoryKind = 2;

    /// <summary>The registration kind for a factory that returns a value.</summary>
    private const int ValueFactoryKind = 3;

    /// <summary>The longest registration list generated.</summary>
    private const int LongestRegistrationList = 12;

    /// <summary>Generates operation sequences as (operation, value) pairs.</summary>
    private static readonly Gen<(int Operation, int Value)[]> EntryOperationsGen =
        Gen.Select(Gen.Int[AddOperation, ClearOperation], Gen.Int[0, ValueSpace - 1]).Array[0, LongestSequence];

    /// <summary>Generates lists of items for one entry.</summary>
    private static readonly Gen<int[]> ItemsGen = Gen.Int[0, ValueSpace - 1].Array[0, LongestItemList];

    /// <summary>Verifies an entry matches a list model for Count, HasItems, snapshots and the Remove results.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task EntryMatchesAListModel(CancellationToken cancellationToken) =>
        EntryOperationsGen.SampleAsync(async operations =>
        {
            var entry = new ArrayHelpers.Entry<int>();
            var model = new List<int>();

            foreach (var (operation, value) in operations)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (operation == AddOperation)
                {
                    entry.Add(value);
                    model.Add(value);
                }
                else if (operation == RemoveCurrentOperation)
                {
                    var drained = model.Count == 1;
                    if (model.Count > 0)
                    {
                        model.RemoveAt(model.Count - 1);
                    }

                    await Assert.That(entry.RemoveCurrent()).IsEqualTo(drained);
                }
                else if (operation == RemoveOperation)
                {
                    await Assert.That(entry.Remove(value)).IsEqualTo(model.Remove(value));
                }
                else
                {
                    entry.Clear();
                    model.Clear();
                }

                await Assert.That(entry.Count).IsEqualTo(model.Count);
                await Assert.That(entry.HasItems).IsEqualTo(model.Count > 0);
                await Assert.That(entry.GetSnapshot().SequenceEqual(model)).IsTrue();
            }
        });

    /// <summary>Verifies a snapshot never changes after later mutations and that repeated reads share one array.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task SnapshotsAreIsolatedFromLaterMutations(CancellationToken cancellationToken) =>
        Gen.Select(ItemsGen, EntryOperationsGen).SampleAsync(async pair =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (seed, operations) = pair;
            var entry = new ArrayHelpers.Entry<int>();
            foreach (var item in seed)
            {
                entry.Add(item);
            }

            var snapshot = entry.GetSnapshot();
            await Assert.That(entry.GetSnapshot()).IsSameReferenceAs(snapshot);

            foreach (var (operation, value) in operations)
            {
                if (operation == AddOperation)
                {
                    entry.Add(value);
                }
                else if (operation == RemoveCurrentOperation)
                {
                    _ = entry.RemoveCurrent();
                }
                else if (operation == RemoveOperation)
                {
                    _ = entry.Remove(value);
                }
                else
                {
                    entry.Clear();
                }
            }

            await Assert.That(snapshot.SequenceEqual(seed)).IsTrue();
            await Assert.That(entry.GetSnapshot()).IsSameReferenceAs(entry.GetSnapshot());
        });

    /// <summary>Verifies CopyItemsTo appends in order and CopyAllItems concatenates every entry in snapshot order.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CopyItemsToAndCopyAllItemsConcatenateInOrder(CancellationToken cancellationToken) =>
        Gen.Select(ItemsGen, ItemsGen.Array[0, LargestEntryCount]).SampleAsync(async pair =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (prefix, itemLists) = pair;

            var entries = new KeyValuePair<int, ArrayHelpers.Entry<int>>[itemLists.Length];
            for (var i = 0; i < itemLists.Length; i++)
            {
                var entry = new ArrayHelpers.Entry<int>();
                foreach (var item in itemLists[i])
                {
                    entry.Add(item);
                }

                var destination = new List<int>(prefix);
                entry.CopyItemsTo(destination);
                await Assert.That(destination.SequenceEqual(prefix.Concat(itemLists[i]))).IsTrue();
                entries[i] = new(i, entry);
            }

            await Assert.That(ArrayHelpers.CopyAllItems(entries).SequenceEqual(itemLists.SelectMany(static items => items))).IsTrue();
        });

    /// <summary>Verifies CopyItemsTo rejects a null destination.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CopyItemsToRejectsANullDestination() =>
        await Assert.That(static () => new ArrayHelpers.Entry<int>().CopyItemsTo(NullArgument.Of<List<int>>(null))).Throws<ArgumentNullException>();

    /// <summary>Verifies AppendNullable and RemoveLast match their array models and never change the input.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task AppendNullableAndRemoveLastMatchTheArrayModel(CancellationToken cancellationToken) =>
        Gen.Select(ItemsGen, Gen.Int[0, ValueSpace - 1]).SampleAsync(async pair =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (items, extra) = pair;
            var registrations = items.Select(Registration<int>.FromInstance).ToArray();
            var original = registrations.ToArray();
            var appended = ArrayHelpers.AppendNullable(registrations, Registration<int>.FromInstance(extra));

            await Assert.That(ArrayHelpers.AppendNullable(null, Registration<int>.FromInstance(extra)).Length).IsEqualTo(1);
            await Assert.That(appended.Select(static r => r.GetInstance()).SequenceEqual(items.Append(extra))).IsTrue();
            await Assert.That(registrations.SequenceEqual(original)).IsTrue();

            var trimmed = ArrayHelpers.RemoveLast(items);
            await Assert.That(trimmed.SequenceEqual(items.Length >= 2 ? items[..^1] : [])).IsTrue();
            await Assert.That(ArrayHelpers.RemoveLast<int>(null)).IsEmpty();
        });

    /// <summary>Verifies MaterializeRegistrations evaluates each registration once, in order, dropping nulls.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task MaterializeRegistrationsEvaluatesEachFactoryOnceAndDropsNulls(CancellationToken cancellationToken) =>
        Gen.Int[NullInstanceKind, ValueFactoryKind].Array[0, LongestRegistrationList].SampleAsync(async kinds =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var invocations = new int[kinds.Length];
            var registrations = new Registration<string>[kinds.Length];
            for (var i = 0; i < kinds.Length; i++)
            {
                var index = i;
                registrations[i] = kinds[i] switch
                {
                    NullInstanceKind => Registration<string>.FromInstance(null),
                    ValueInstanceKind => Registration<string>.FromInstance($"{InstanceValue}{index}"),
                    NullFactoryKind => Registration<string>.FromFactory(() =>
                    {
                        invocations[index]++;
                        return null;
                    }),
                    _ => Registration<string>.FromFactory(() =>
                    {
                        invocations[index]++;
                        return $"{FactoryValue}{index}";
                    }),
                };
            }

            var expected = new List<string>();
            for (var i = 0; i < kinds.Length; i++)
            {
                if (kinds[i] == ValueInstanceKind)
                {
                    expected.Add($"{InstanceValue}{i}");
                }
                else if (kinds[i] == ValueFactoryKind)
                {
                    expected.Add($"{FactoryValue}{i}");
                }
            }

            await Assert.That(ArrayHelpers.MaterializeRegistrations(registrations).SequenceEqual(expected)).IsTrue();
            for (var i = 0; i < kinds.Length; i++)
            {
                var isFactory = kinds[i] >= NullFactoryKind;
                await Assert.That(invocations[i]).IsEqualTo(isFactory ? 1 : 0);
            }
        });

    /// <summary>Verifies MaterializeRegistrations rejects a null array.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task MaterializeRegistrationsRejectsANullArray() =>
        await Assert.That(static () => ArrayHelpers.MaterializeRegistrations(NullArgument.Of<Registration<string>[]>(null))).Throws<ArgumentNullException>();
}
