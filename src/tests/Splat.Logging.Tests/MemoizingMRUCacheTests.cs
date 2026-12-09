// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Common.Test;
using Splat.Tests.Mocks;

namespace Splat.Tests.Logging;

/// <summary>Tests for the <see cref="MemoizingMRUCache{TParam, TVal}"/> class.</summary>
public partial class MemoizingMRUCacheTests
{
    /// <summary>A sample cache key used by the tests.</summary>
    private const string SampleKey = "Test1";

    /// <summary>A second sample cache key used to verify distinct keys yield distinct values.</summary>
    private const string SecondSampleKey = "Test2";

    /// <summary>The default maximum cache size used when constructing test instances.</summary>
    private const int DefaultMaxCacheSize = 256;

    /// <summary>A maximum cache size large enough that the handful of items a test adds are never evicted.</summary>
    private const int MaxCacheSize = 10;

    /// <summary>A maximum cache size small enough that adding a third item evicts the first.</summary>
    private const int EvictionCacheSize = 2;

    /// <summary>The number of parallel iterations used by the thread-safety tests.</summary>
    private const int ParallelIterationCount = 100;

    /// <summary>The divisor used to alternate between Get and TryGet on even and odd iterations.</summary>
    private const int AlternatingCallDivisor = 2;

    /// <summary>The expected count when two items have been cached.</summary>
    private const int TwoCachedItems = 2;

    /// <summary>Checks to ensure an Argument Null Exception is thrown.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ThrowsArgumentNullException()
    {
        var instance = GetTestInstance();
        await Assert.That(() => instance.Get(NullArgument.Of<string>(null))).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies Get returns the value another caller cached while this call was computing.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetReturnsValueCachedDuringCalculation()
    {
        MemoizingMRUCache<string, DummyObjectClass1>? cache = null;
        DummyObjectClass1? innerValue = null;
        var depth = 0;
        cache = new(
            (key, _) =>
            {
                // The outer call computes outside the cache lock, so a nested Get for the same key
                // fills the entry first, as a concurrent caller would.
                depth++;
                if (depth == 1)
                {
                    innerValue = RequiredValue.Of(cache).Get(key);
                }

                return new();
            },
            MaxCacheSize);

        var outerValue = cache.Get(SampleKey);

        await Assert.That(outerValue).IsSameReferenceAs(innerValue);
    }

    /// <summary>Test that constructor throws ArgumentException for invalid max size.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorThrowsArgumentExceptionForInvalidMaxSize()
    {
        using (Assert.Multiple())
        {
            await Assert.That(static () =>
                new MemoizingMRUCache<string, DummyObjectClass1>(static (_, _) => new(), 0)).Throws<ArgumentOutOfRangeException>();

            await Assert.That(static () =>
                new MemoizingMRUCache<string, DummyObjectClass1>(static (_, _) => new(), -1)).Throws<ArgumentOutOfRangeException>();
        }
    }

    /// <summary>Test that constructor throws ArgumentNullException for null calculation function.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorThrowsArgumentNullExceptionForNullCalculationFunction() =>
        await Assert.That(static () => new MemoizingMRUCache<string, DummyObjectClass1>(NullArgument.Of<Func<string, object?, DummyObjectClass1>>(null), MaxCacheSize))
            .Throws<ArgumentNullException>();

    /// <summary>Test that TryGet throws ArgumentNullException for null key.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TryGetThrowsArgumentNullExceptionForNullKey()
    {
        var instance = GetTestInstance();
        await Assert.That(() => instance.TryGet(NullArgument.Of<string>(null), out _)).Throws<ArgumentNullException>();
    }

    /// <summary>Test that Invalidate throws ArgumentNullException for null key.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InvalidateThrowsArgumentNullExceptionForNullKey()
    {
        var instance = GetTestInstance();
        await Assert.That(() => instance.Invalidate(NullArgument.Of<string>(null))).Throws<ArgumentNullException>();
    }

    /// <summary>Test that cache evicts old items when max size is reached.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CacheEvictsOldItemsWhenMaxSizeReached()
    {
        var releaseCount = 0;
        var instance = new MemoizingMRUCache<string, DummyObjectClass1>(
            static (_, _) => new(),
            EvictionCacheSize,
            _ => releaseCount++);

        _ = instance.Get("key1");
        _ = instance.Get("key2");
        _ = instance.Get("key3"); // evicts key1

        using (Assert.Multiple())
        {
            await Assert.That(releaseCount).IsEqualTo(1);
            await Assert.That(instance.TryGet("key1", out _)).IsFalse();
            await Assert.That(instance.TryGet("key2", out _)).IsTrue();
            await Assert.That(instance.TryGet("key3", out _)).IsTrue();
        }
    }

    /// <summary>Test that cache eviction releases default values.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CacheEvictsDefaultValuesWhenMaxSizeReached()
    {
        List<int> released = [];
        var instance = new MemoizingMRUCache<string, int>(
            static (_, _) => 0,
            1,
            released.Add);

        _ = instance.Get("key1");
        _ = instance.Get("key2");

        using (Assert.Multiple())
        {
            await Assert.That(released).Count().IsEqualTo(1);
            await Assert.That(released[0]).IsEqualTo(0);
        }
    }

    /// <summary>Test that InvalidateAll with aggregateReleaseExceptions handles exceptions.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InvalidateAllWithAggregateExceptionsHandlesExceptions()
    {
        var instance = new MemoizingMRUCache<string, DummyObjectClass1>(
            static (_, _) => new(),
            MaxCacheSize,
            static _ => throw new InvalidOperationException("Release error"));

        _ = instance.Get("key1");
        _ = instance.Get("key2");

        var exception = await Assert.That(() => instance.InvalidateAll(true)).Throws<AggregateException>();
        await Assert.That(exception).IsNotNull();
        await Assert.That(RequiredValue.Of(exception).InnerExceptions).Count().IsEqualTo(TwoCachedItems);
    }

    /// <summary>Test that InvalidateAll without aggregating exceptions throws on first error.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InvalidateAllWithoutAggregateExceptionsThrowsOnFirstError()
    {
        var instance = new MemoizingMRUCache<string, DummyObjectClass1>(
            static (_, _) => new(),
            MaxCacheSize,
            static _ => throw new InvalidOperationException("Release error"));

        _ = instance.Get("key1");

        await Assert.That(() => instance.InvalidateAll(false)).Throws<InvalidOperationException>();
    }

    /// <summary>Test that CachedValues returns current cache contents.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CachedValuesReturnsCurrentCacheContents()
    {
        var instance = GetTestInstance();
        var value1 = instance.Get("key1");
        var value2 = instance.Get("key2");

        var cachedValues = instance.CachedValues().ToList();

        using (Assert.Multiple())
        {
            await Assert.That(cachedValues).Count().IsEqualTo(TwoCachedItems);
            await Assert.That(cachedValues).Contains(value1);
            await Assert.That(cachedValues).Contains(value2);
        }
    }

    /// <summary>Test with custom comparer.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorWithCustomComparerUsesComparer()
    {
        var instance = new MemoizingMRUCache<string, DummyObjectClass1>(
            static (_, _) => new(),
            MaxCacheSize,
            StringComparer.OrdinalIgnoreCase);

        var value1 = instance.Get("KEY");
        var value2 = instance.Get("key");

        await Assert.That(value1).IsSameReferenceAs(value2);
    }

    /// <summary>Test with custom comparer and release function.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorWithCustomComparerAndReleaseFunctionWorks()
    {
        var releaseCount = 0;
        var instance = new MemoizingMRUCache<string, DummyObjectClass1>(
            static (_, _) => new(),
            MaxCacheSize,
            _ => releaseCount++,
            StringComparer.OrdinalIgnoreCase);

        _ = instance.Get("key1");
        instance.Invalidate("key1");

        await Assert.That(releaseCount).IsEqualTo(1);
    }

    /// <summary>Test that Get with context parameter works.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetWithContextPassesContextToFactory()
    {
        object? receivedContext = null;
        var instance = new MemoizingMRUCache<string, DummyObjectClass1>(
            (_, context) =>
            {
                receivedContext = context;
                return new();
            },
            MaxCacheSize);

        var testContext = new object();

        _ = instance.Get("key1", testContext);

        await Assert.That(receivedContext).IsSameReferenceAs(testContext);
    }

    /// <summary>Test that Invalidate removes non-existent key gracefully.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InvalidateNonExistentKeyDoesNotThrow()
    {
        var instance = GetTestInstance();
        await Assert.That(() => instance.Invalidate("nonexistent")).ThrowsNothing();
    }

    /// <summary>Test that InvalidateAll with empty cache works.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InvalidateAllEmptyCacheDoesNotThrow()
    {
        var instance = GetTestInstance();
        await Assert.That(() => instance.InvalidateAll()).ThrowsNothing();
    }

    /// <summary>Test that InvalidateAll releases every cached item through a non-throwing release function.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InvalidateAllWithReleaseFunctionReleasesEveryItem()
    {
        var releaseCount = 0;
        var instance = new MemoizingMRUCache<string, DummyObjectClass1>(
            static (_, _) => new(),
            MaxCacheSize,
            _ => releaseCount++);

        _ = instance.Get("key1");
        _ = instance.Get("key2");

        instance.InvalidateAll();

        using (Assert.Multiple())
        {
            await Assert.That(releaseCount).IsEqualTo(TwoCachedItems);
            await Assert.That(instance.CachedValues()).IsEmpty();
        }
    }

    /// <summary>
    /// Test that InvalidateAll with exception aggregation still releases every cached item when the release function
    /// does not throw.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InvalidateAllWithAggregateExceptionsReleasesEveryItemWhenReleaseSucceeds()
    {
        var releaseCount = 0;
        var instance = new MemoizingMRUCache<string, DummyObjectClass1>(
            static (_, _) => new(),
            MaxCacheSize,
            _ => releaseCount++);

        _ = instance.Get("key1");
        _ = instance.Get("key2");

        await Assert.That(() => instance.InvalidateAll(true)).ThrowsNothing();
        using (Assert.Multiple())
        {
            await Assert.That(releaseCount).IsEqualTo(TwoCachedItems);
            await Assert.That(instance.CachedValues()).IsEmpty();
        }
    }

    /// <summary>Test that InvalidateAll with null release function works.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task InvalidateAllNullReleaseFunctionWorks()
    {
        var instance = new MemoizingMRUCache<string, DummyObjectClass1>(static (_, _) => new(), MaxCacheSize);
        _ = instance.Get("key1");

        await Assert.That(() => instance.InvalidateAll()).ThrowsNothing();
    }

    /// <summary>Test that TryGet returns false for non-existent key.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TryGetNonExistentKeyReturnsFalse()
    {
        var instance = GetTestInstance();

        var result = instance.TryGet("nonexistent", out var value);

        using (Assert.Multiple())
        {
            await Assert.That(result).IsFalse();
            await Assert.That(value).IsNull();
        }
    }

    /// <summary>Checks to ensure a value is returned.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ReturnsValue()
    {
        var instance = GetTestInstance();
        var result = instance.Get(SampleKey);
        await Assert.That(result).IsNotNull();
    }

    /// <summary>Checks to ensure a value is returned for 2 duplicate calls.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetReturnsSameValue()
    {
        var instance = GetTestInstance();
        var result1 = instance.Get(SampleKey);
        var result2 = instance.Get(SampleKey);

        using (Assert.Multiple())
        {
            await Assert.That(result1).IsNotNull();
            await Assert.That(result2).IsNotNull();
            await Assert.That(result1).IsSameReferenceAs(result2);
        }
    }

    /// <summary>Checks to ensure 2 different values are returned for 2 different calls.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetReturnsDifferentValues()
    {
        var instance = GetTestInstance();
        var result1 = instance.Get(SampleKey);
        var result2 = instance.Get(SecondSampleKey);

        using (Assert.Multiple())
        {
            await Assert.That(result1).IsNotNull();
            await Assert.That(result2).IsNotNull();
            await Assert.That(result1).IsNotSameReferenceAs(result2);
        }
    }

    /// <summary>Checks to ensure a value is returned for 2 duplicate calls.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TryGetReturnsSameValue()
    {
        var instance = GetTestInstance();
        var result1 = instance.Get(SampleKey);
        _ = instance.TryGet(SampleKey, out var result2);

        using (Assert.Multiple())
        {
            await Assert.That(result1).IsNotNull();
            await Assert.That(result2).IsNotNull();
            await Assert.That(result1).IsSameReferenceAs(result2);
        }
    }

    /// <summary>Checks to ensure 2 different values are returned for 2 different calls.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TryGetReturnsDifferentValues()
    {
        var instance = GetTestInstance();
        var p1 = instance.Get(SampleKey);
        var p2 = instance.Get(SecondSampleKey);

        var result1 = instance.Get(SampleKey);
        var result2 = instance.Get(SecondSampleKey);

        using (Assert.Multiple())
        {
            await Assert.That(result1).IsNotNull();
            await Assert.That(result2).IsNotNull();
            await Assert.That(result1).IsNotSameReferenceAs(result2);
            await Assert.That(result1).IsSameReferenceAs(p1);
            await Assert.That(result2).IsSameReferenceAs(p2);
        }
    }

    /// <summary>Crude test for checking thread safety when using Get.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ThreadSafeRetrievalTest()
    {
        var instance = GetTestInstance();
        var tests = Enumerable.Range(0, ParallelIterationCount);

        var results = tests.AsParallel().Select(_ => instance.Get(SampleKey)).ToList();
        var first = results[0];

        foreach (var item in results)
        {
            await Assert.That(item).IsSameReferenceAs(first);
        }
    }

    /// <summary>Crude test for checking thread safety when using Get and TryGet.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ThreadSafeRetrievalTestWithGetAndTryGet()
    {
        var instance = GetTestInstance();
        var tests = Enumerable.Range(0, ParallelIterationCount);

        var results = tests.AsParallel().Select(i =>
        {
            if (i % AlternatingCallDivisor == 0)
            {
                return instance.Get(SampleKey);
            }

            _ = instance.TryGet(SampleKey, out var result);
            return result;
        }).ToList();

        var first = results.First(static x => x is not null);

        foreach (var item in results)
        {
            if (item is not null)
            {
                await Assert.That(item).IsSameReferenceAs(first);
            }
        }
    }

    /// <summary>Check that invalidate plays nicely.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetsResultsFromCacheValuesWhenInvalidateAndGetAreUsed()
    {
        var instance = GetTestInstance();
        var tests = Enumerable.Range(0, ParallelIterationCount);

        List<IEnumerable<DummyObjectClass1>>? results = null;

        await Assert.That(() => results = tests.AsParallel().Select(i =>
            {
                instance.Invalidate(SampleKey);
                _ = instance.Get(SampleKey);
                return instance.CachedValues();
            }).ToList()).ThrowsNothing();

        await Assert.That(results).IsNotNull();
    }

    /// <summary>Check that invalidate plays nicely.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetsResultsWhenInvalidateAndGetAreUsed()
    {
        var instance = GetTestInstance();
        var tests = Enumerable.Range(0, ParallelIterationCount);

        List<DummyObjectClass1>? results = null;

        await Assert.That(() => results = tests.AsParallel().Select(i =>
            {
                instance.Invalidate(SampleKey);
                var result = instance.Get(SampleKey);

                // Also exercise CachedValues
                _ = instance.CachedValues();
                return result;
            }).ToList()).ThrowsNothing();

        await Assert.That(results).IsNotNull();
    }

    /// <summary>Check that invalidate all plays nicely.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetsResultsWhenInvalidateAllAndGetAreUsed()
    {
        var instance = GetTestInstance();
        var tests = Enumerable.Range(0, ParallelIterationCount);

        List<DummyObjectClass1>? results = null;

        await Assert.That(() => results = tests.AsParallel().Select(_ =>
            {
                instance.InvalidateAll();
                return instance.Get(SampleKey);
            }).ToList()).ThrowsNothing();

        await Assert.That(results).IsNotNull();
    }

    /// <summary>Creates a test instance of the <see cref="MemoizingMRUCache{TParam, TVal}"/> class.</summary>
    /// <returns>A new test cache instance.</returns>
    private static MemoizingMRUCache<string, DummyObjectClass1> GetTestInstance() =>
        new(static (_, _) => new(), DefaultMaxCacheSize);
}
