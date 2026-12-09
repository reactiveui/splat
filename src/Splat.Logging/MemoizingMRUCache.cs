// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;

#if NET8_0_OR_GREATER
using System.Runtime.InteropServices;
#endif

namespace Splat;

/// <summary>Represents a memoizing Most-Recently-Used (MRU) cache.</summary>
/// <typeparam name="TParam">The key type.</typeparam>
/// <typeparam name="TVal">The cached value type.</typeparam>
/// <remarks>
/// <para>
/// This cache memoizes a calculation function: given the same key, it returns the cached value without recomputing.
/// Because the cache assumes memoization, the calculation function should be a "pure" function in the mathematical sense:
/// the same key must always map to the same value for the cache to be correct.
/// </para>
/// <para>
/// Thread-safety: all structural mutations of the dictionary and MRU list are synchronized via a single gate.
/// The cache intentionally does not attempt to be lock-free because dictionary and MRU list updates must be coordinated.
/// </para>
/// </remarks>
[System.Diagnostics.DebuggerDisplay("MemoizingMRUCache: {_gate}")]
public sealed class MemoizingMRUCache<TParam, TVal>
    where TParam : notnull
{
    /// <summary>Synchronization gate for all mutations of the MRU list and cache dictionary.</summary>
    private readonly Lock _gate = new();

    /// <summary>The calculation function used to produce values for missing keys.</summary>
    private readonly Func<TParam, object?, TVal> _calculationFunction;

    /// <summary>Optional callback invoked when an entry is evicted or explicitly invalidated.</summary>
    private readonly Action<TVal>? _releaseFunction;

    /// <summary>Maximum number of entries retained in the cache.</summary>
    private readonly int _maxCacheSize;

    /// <summary>Equality comparer for keys.</summary>
    private readonly IEqualityComparer<TParam> _comparer;

    /// <summary>MRU list of keys. Head is most-recently-used; tail is least-recently-used.</summary>
    private LinkedList<TParam> _mruList;

    /// <summary>Dictionary from key to its MRU node and cached value.</summary>
    private Dictionary<TParam, (LinkedListNode<TParam> Node, TVal Value)> _entries;

    /// <summary>Initializes a new instance of the <see cref="MemoizingMRUCache{TParam, TVal}"/> class.</summary>
    /// <param name="calculationFunc">The calculation function used to produce values for missing keys.</param>
    /// <param name="maxSize">The maximum number of entries retained in the cache. Must be &gt; 0.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="calculationFunc"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="maxSize"/> is less than or equal to zero.</exception>
    public MemoizingMRUCache(Func<TParam, object?, TVal> calculationFunc, int maxSize)
        : this(calculationFunc, maxSize, onRelease: null, EqualityComparer<TParam>.Default)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="MemoizingMRUCache{TParam, TVal}"/> class.</summary>
    /// <param name="calculationFunc">The calculation function used to produce values for missing keys.</param>
    /// <param name="maxSize">The maximum number of entries retained in the cache. Must be &gt; 0.</param>
    /// <param name="onRelease">Callback invoked when an entry is evicted or invalidated.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="calculationFunc"/> or <paramref name="onRelease"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="maxSize"/> is less than or equal to zero.</exception>
    public MemoizingMRUCache(Func<TParam, object?, TVal> calculationFunc, int maxSize, Action<TVal> onRelease)
        : this(calculationFunc, maxSize, onRelease, EqualityComparer<TParam>.Default)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="MemoizingMRUCache{TParam, TVal}"/> class.</summary>
    /// <param name="calculationFunc">The calculation function used to produce values for missing keys.</param>
    /// <param name="maxSize">The maximum number of entries retained in the cache. Must be &gt; 0.</param>
    /// <param name="paramComparer">Equality comparer for keys.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="calculationFunc"/> or <paramref name="paramComparer"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="maxSize"/> is less than or equal to zero.</exception>
    public MemoizingMRUCache(Func<TParam, object?, TVal> calculationFunc, int maxSize, IEqualityComparer<TParam> paramComparer)
        : this(calculationFunc, maxSize, onRelease: null, paramComparer)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="MemoizingMRUCache{TParam, TVal}"/> class.</summary>
    /// <param name="calculationFunc">The calculation function used to produce values for missing keys.</param>
    /// <param name="maxSize">The maximum number of entries retained in the cache. Must be &gt; 0.</param>
    /// <param name="onRelease">Optional callback invoked when an entry is evicted or invalidated.</param>
    /// <param name="paramComparer">Equality comparer for keys.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="calculationFunc"/> or <paramref name="paramComparer"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="maxSize"/> is less than or equal to zero.</exception>
    public MemoizingMRUCache(
        Func<TParam, object?, TVal> calculationFunc,
        int maxSize,
        Action<TVal>? onRelease,
        IEqualityComparer<TParam> paramComparer)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfLessThanOrEqual(maxSize, 0);
        ArgumentExceptionHelper.ThrowIfNull(calculationFunc);
        ArgumentExceptionHelper.ThrowIfNull(paramComparer);

        _calculationFunction = calculationFunc;
        _releaseFunction = onRelease;
        _maxCacheSize = maxSize;
        _comparer = paramComparer;

        _mruList = [];
        _entries = [with(_comparer)];
    }

    /// <summary>Gets the cached value for <paramref name="key"/>, computing and caching it if necessary.</summary>
    /// <param name="key">The cache key.</param>
    /// <returns>The cached or computed value.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="key"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TVal Get(TParam key) => Get(key, context: null);

    /// <summary>Gets the cached value for <paramref name="key"/>, computing and caching it if necessary.</summary>
    /// <param name="key">The cache key.</param>
    /// <param name="context">Optional context passed to the calculation function.</param>
    /// <returns>The cached or computed value.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="key"/> is <see langword="null"/>.</exception>
    public TVal Get(TParam key, object? context)
    {
        ArgumentExceptionHelper.ThrowIfNull(key);

        // First, try to hit in-cache under the gate.
        lock (_gate)
        {
            if (_entries.TryGetValue(key, out var found))
            {
                Refresh_NoThrow(found.Node);
                return found.Value;
            }
        }

        // Miss: compute outside lock.
        var computed = _calculationFunction(key, context);

        // Insert under the gate (double-check in case another thread filled it).
        var evicted = default(EvictedValue);

        lock (_gate)
        {
            if (_entries.TryGetValue(key, out var found))
            {
                Refresh_NoThrow(found.Node);
                return found.Value;
            }

            var node = new LinkedListNode<TParam>(key);
            _mruList.AddFirst(node);
            _entries[key] = (node, computed);

            // Maintain size under lock, but do not invoke release under lock. The dictionary and the MRU list always
            // hold the same keys, so a cache over its size has a tail.
            if (_entries.Count > _maxCacheSize && _mruList.Last is { } tail)
            {
                Evict_NoThrow(tail, ref evicted);
            }
        }

        // Invoke release callbacks outside the lock.
        if (_releaseFunction is not null)
        {
            evicted.Release(_releaseFunction);
        }

        return computed;
    }

    /// <summary>Attempts to get the cached value without computing it.</summary>
    /// <param name="key">The cache key.</param>
    /// <param name="result">Receives the cached value when available; otherwise the default value.</param>
    /// <returns><see langword="true"/> if the key was cached; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="key"/> is <see langword="null"/>.</exception>
    public bool TryGet(TParam key, [MaybeNullWhen(false)] out TVal result)
    {
        ArgumentExceptionHelper.ThrowIfNull(key);

        lock (_gate)
        {
            if (_entries.TryGetValue(key, out var found))
            {
                Refresh_NoThrow(found.Node);
                result = found.Value;
                return true;
            }
        }

        result = default;
        return false;
    }

    /// <summary>Ensures that the next time this key is queried, the calculation function will be called.</summary>
    /// <param name="key">The key to invalidate.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="key"/> is <see langword="null"/>.</exception>
    public void Invalidate(TParam key)
    {
        ArgumentExceptionHelper.ThrowIfNull(key);

        (LinkedListNode<TParam> Node, TVal Value) found;

        lock (_gate)
        {
            if (!_entries.TryGetValue(key, out found))
            {
                return;
            }

            _mruList.Remove(found.Node);
            _ = _entries.Remove(key);
        }

        // Release outside lock.
        _releaseFunction?.Invoke(found.Value);
    }

    /// <summary>Invalidates all items in the cache.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void InvalidateAll() => InvalidateAll(aggregateReleaseExceptions: false);

    /// <summary>Invalidates all items in the cache.</summary>
    /// <param name="aggregateReleaseExceptions">
    /// When <see langword="true"/>, release exceptions are collected and rethrown as an <see cref="AggregateException"/>
    /// after all entries have been processed.
    /// </param>
    /// <exception cref="AggregateException">Thrown when <paramref name="aggregateReleaseExceptions"/> is <see langword="true"/> and a release callback failed.</exception>
    public void InvalidateAll(bool aggregateReleaseExceptions)
    {
        Dictionary<TParam, (LinkedListNode<TParam> Node, TVal Value)> oldEntries;

        lock (_gate)
        {
            if (_entries.Count == 0)
            {
                return;
            }

            // Swap caches quickly under lock.
            oldEntries = _entries;
            _mruList = [];
            _entries = [with(_comparer)];
        }

        if (_releaseFunction is null)
        {
            return;
        }

        if (!aggregateReleaseExceptions)
        {
            foreach (var item in oldEntries)
            {
                _releaseFunction(item.Value.Value);
            }

            return;
        }

        List<Exception>? exceptions = null;

        foreach (var item in oldEntries)
        {
            try
            {
                _releaseFunction(item.Value.Value);
            }
            catch (Exception e)
            {
                (exceptions ??= []).Add(e);
            }
        }

        if (exceptions is null || exceptions.Count == 0)
        {
            return;
        }

        throw new AggregateException("Exceptions thrown during MRU Cache InvalidateAll item release.", exceptions);
    }

    /// <summary>Returns a snapshot of all values currently in the cache.</summary>
    /// <returns>An immutable snapshot of cached values.</returns>
    public IEnumerable<TVal> CachedValues()
    {
        lock (_gate)
        {
            if (_entries.Count == 0)
            {
                return [];
            }

            var result = new TVal[_entries.Count];
            var i = 0;

            foreach (var entry in _entries)
            {
                result[i] = entry.Value.Value;
                i++;
            }

            return result;
        }
    }

    /// <summary>Moves a node to the front of the MRU list.</summary>
    /// <param name="node">The node to refresh.</param>
#if NET8_0_OR_GREATER
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
#endif
    private void Refresh_NoThrow(LinkedListNode<TParam> node)
    {
        // Avoid list juggling when there is only one entry.
        if (_entries.Count <= 1)
        {
            return;
        }

        _mruList.Remove(node);
        _mruList.AddFirst(node);
    }

    /// <summary>Evicts the least-recently-used entry.</summary>
    /// <param name="tail">The last node of the MRU list, which holds the least-recently-used key.</param>
    /// <param name="evicted">Receives the evicted value.</param>
    /// <remarks>
    /// Caller must hold <c>lock(_gate)</c>. This method does not invoke the release callback. A Get inserts one entry
    /// at a time, so the cache is never more than one entry over its size and one eviction restores it.
    /// </remarks>
#if NET8_0_OR_GREATER
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
#endif
    private void Evict_NoThrow(LinkedListNode<TParam> tail, ref EvictedValue evicted)
    {
        var key = tail.Value;

#if NET8_0_OR_GREATER
        ref var entry = ref CollectionsMarshal.GetValueRefOrNullRef(_entries, key);
        if (!Unsafe.IsNullRef(ref entry))
        {
            evicted.Set(entry.Value);
        }
#else
        evicted.Set(_entries[key].Value);
#endif

        _ = _entries.Remove(key);
        _mruList.RemoveLast();
    }

    /// <summary>Ensures cache invariants are maintained.</summary>
    /// <remarks>
    /// This method is invoked only by the Code Contracts rewriter, which is not enabled for this build, so it never runs
    /// at runtime and is excluded from coverage.
    /// </remarks>
    [ContractInvariantMethod]
    [ExcludeFromCodeCoverage]
    private void Invariants()
    {
        Contract.Invariant(_entries.Count == _mruList.Count);
        Contract.Invariant(_entries.Count <= _maxCacheSize);
    }

    /// <summary>The value one call evicts, to release once the gate is released.</summary>
    private struct EvictedValue
    {
        /// <summary>The evicted value; read only when <see cref="_hasValue"/> is set.</summary>
        private TVal _value;

        /// <summary>Whether <see cref="_value"/> holds a value.</summary>
        private bool _hasValue;

        /// <summary>Records the evicted value.</summary>
        /// <param name="value">The evicted value.</param>
        internal void Set(TVal value)
        {
            _value = value;
            _hasValue = true;
        }

        /// <summary>Passes the recorded value, if any, to <paramref name="release"/>.</summary>
        /// <param name="release">The release callback.</param>
        internal readonly void Release(Action<TVal> release)
        {
            if (_hasValue)
            {
                release(_value);
            }
        }
    }
}
