// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

using Splat.Common.Test;

namespace Splat.Tests.Logging;

/// <summary>Property-based tests for <see cref="MemoizingMRUCache{TParam, TVal}"/>.</summary>
public partial class MemoizingMRUCacheTests
{
    /// <summary>The operation code for a Get call.</summary>
    private const int GetOperation = 0;

    /// <summary>The operation code for a TryGet call.</summary>
    private const int TryGetOperation = 1;

    /// <summary>The operation code for an Invalidate call.</summary>
    private const int InvalidateOperation = 2;

    /// <summary>The operation code for an InvalidateAll call.</summary>
    private const int InvalidateAllOperation = 3;

    /// <summary>The number of distinct keys, small enough that hits, misses and evictions all happen.</summary>
    private const int KeySpace = 8;

    /// <summary>The largest cache size generated.</summary>
    private const int LargestCacheSize = 6;

    /// <summary>The longest operation sequence generated.</summary>
    private const int LongestSequence = 80;

    /// <summary>The amount the calculation function adds to a key to produce its value.</summary>
    private const int ValueOffset = 100;

    /// <summary>The number of calculations expected after a cached key is invalidated and read again.</summary>
    private const int CalculationsAfterInvalidate = 2;

    /// <summary>Generates a cache size and a sequence of operations as (operation, key) pairs.</summary>
    private static readonly Gen<(int Size, (int Operation, int Key)[] Operations)> ScenarioGen = Gen.Select(
        Gen.Int[1, LargestCacheSize],
        Gen.Select(Gen.Int[GetOperation, InvalidateAllOperation], Gen.Int[0, KeySpace - 1]).Array[0, LongestSequence]);

    /// <summary>Verifies the cache matches a simple most-recently-used list model and releases exactly the dropped values.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task BehavesLikeASimpleMostRecentlyUsedListModel(CancellationToken cancellationToken) =>
        ScenarioGen.SampleAsync(async scenario =>
        {
            var (size, operations) = scenario;
            var released = new List<int>();
            var calculations = 0;
            var cache = new MemoizingMRUCache<int, int>(
                (key, _) =>
                {
                    calculations++;
                    return key + ValueOffset;
                },
                size,
                released.Add);
            var model = new RecencyModel(size);

            foreach (var (operation, key) in operations)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await ApplyAsync(cache, model, operation, key);
                await Assert.That(cache.CachedValues().Count()).IsEqualTo(model.Order.Count);
                await Assert.That(model.Order.Count).IsLessThanOrEqualTo(size);
            }

            await Assert.That(calculations).IsEqualTo(model.Calculations);
            await Assert.That(cache.CachedValues().Order().ToArray()).IsEquivalentTo(model.Order.Select(static key => key + ValueOffset).Order().ToArray());
            await Assert.That(released.Order().ToArray()).IsEquivalentTo(model.Released.Order().ToArray());
        });

    /// <summary>Verifies a second Get for the same key never recomputes while the entry is cached.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task GetMemoizesWhileTheEntryIsCached(CancellationToken cancellationToken) =>
        Gen.Int.SampleAsync(async key =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var calculations = 0;
            var cache = new MemoizingMRUCache<int, int>(
                (candidate, _) =>
                {
                    calculations++;
                    return candidate;
                },
                LargestCacheSize);

            await Assert.That(cache.Get(key)).IsEqualTo(key);
            await Assert.That(cache.Get(key)).IsEqualTo(key);
            await Assert.That(calculations).IsEqualTo(1);

            cache.Invalidate(key);
            await Assert.That(cache.Get(key)).IsEqualTo(key);
            await Assert.That(calculations).IsEqualTo(CalculationsAfterInvalidate);
        });

    /// <summary>Verifies aggregated InvalidateAll releases every value, empties the cache and reports each failure.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task InvalidateAllAggregatesEveryReleaseFailure(CancellationToken cancellationToken) =>
        Gen.Int[1, LargestCacheSize].SampleAsync(async count =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var releaseAttempts = 0;
            var cache = new MemoizingMRUCache<int, int>(
                static (key, _) => key,
                count,
                _ =>
                {
                    releaseAttempts++;
                    throw new InvalidOperationException("release failed");
                });

            for (var key = 0; key < count; key++)
            {
                _ = cache.Get(key);
            }

            var exception = await Assert.That(() => cache.InvalidateAll(aggregateReleaseExceptions: true)).Throws<AggregateException>();

            await Assert.That(RequiredValue.Of(exception).InnerExceptions.Count).IsEqualTo(count);
            await Assert.That(releaseAttempts).IsEqualTo(count);
            await Assert.That(cache.CachedValues()).IsEmpty();
        });

    /// <summary>Applies one operation to both the cache and the model, checking the cache result against the model.</summary>
    /// <param name="cache">The cache under test.</param>
    /// <param name="model">The simple model the cache must agree with.</param>
    /// <param name="operation">The operation code to run.</param>
    /// <param name="key">The key the operation uses.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    private static async Task ApplyAsync(MemoizingMRUCache<int, int> cache, RecencyModel model, int operation, int key)
    {
        if (operation == GetOperation)
        {
            model.Get(key);
            await Assert.That(cache.Get(key)).IsEqualTo(key + ValueOffset);
        }
        else if (operation == TryGetOperation)
        {
            var hit = model.TryGet(key);
            await Assert.That(cache.TryGet(key, out var value)).IsEqualTo(hit);
            await Assert.That(value).IsEqualTo(hit ? key + ValueOffset : 0);
        }
        else if (operation == InvalidateOperation)
        {
            model.Invalidate(key);
            cache.Invalidate(key);
        }
        else
        {
            model.InvalidateAll();
            cache.InvalidateAll();
        }
    }

    /// <summary>A plain list that tracks the most-recently-used order and the values the cache should have released.</summary>
    /// <param name="size">The maximum number of entries the model keeps.</param>
    private sealed class RecencyModel(int size)
    {
        /// <summary>Gets the keys in use order, most recent first.</summary>
        public List<int> Order { get; } = [];

        /// <summary>Gets the values the cache is expected to have released.</summary>
        public List<int> Released { get; } = [];

        /// <summary>Gets the number of calculations the cache is expected to have made.</summary>
        public int Calculations { get; private set; }

        /// <summary>Models a Get call, adding the key and evicting the least recent entry when over capacity.</summary>
        /// <param name="key">The key read.</param>
        public void Get(int key)
        {
            if (!Order.Remove(key))
            {
                Calculations++;
            }

            Order.Insert(0, key);

            if (Order.Count <= size)
            {
                return;
            }

            Released.Add(Order[^1] + ValueOffset);
            Order.RemoveAt(Order.Count - 1);
        }

        /// <summary>Models a TryGet call, which refreshes a present key but never adds one.</summary>
        /// <param name="key">The key read.</param>
        /// <returns><see langword="true"/> when the key was present.</returns>
        public bool TryGet(int key)
        {
            var hit = Order.Remove(key);
            if (hit)
            {
                Order.Insert(0, key);
            }

            return hit;
        }

        /// <summary>Models an Invalidate call, which drops a present key and releases its value.</summary>
        /// <param name="key">The key to drop.</param>
        public void Invalidate(int key)
        {
            if (Order.Remove(key))
            {
                Released.Add(key + ValueOffset);
            }
        }

        /// <summary>Models an InvalidateAll call, which drops and releases every entry.</summary>
        public void InvalidateAll()
        {
            Released.AddRange(Order.Select(static key => key + ValueOffset));
            Order.Clear();
        }
    }
}
