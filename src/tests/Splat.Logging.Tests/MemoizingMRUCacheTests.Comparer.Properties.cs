// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests.Logging;

/// <summary>Checks memoization and eviction with a non-default equality comparer.</summary>
public partial class MemoizingMRUCacheTests
{
    /// <summary>Checks equivalent keys share an entry and invalidation removes every spelling.</summary>
    /// <returns>A task that completes after sampling keys and invalid capacities.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CaseInsensitiveKeysShareAnEntry() =>
        Gen.Select(Gen.Int, Gen.Int[int.MinValue, 0]).SampleAsync(static async sample =>
        {
            var (value, invalidCapacity) = sample;
            var calls = 0;
            var cache = new MemoizingMRUCache<string, int>((_, _) => ++calls, 1, StringComparer.OrdinalIgnoreCase);
            var lower = $"key{value}";
            var upper = lower.ToUpperInvariant();
            await Assert.That(cache.Get(lower)).IsEqualTo(cache.Get(upper));
            await Assert.That(calls).IsEqualTo(1);
            cache.Invalidate(upper);
            await Assert.That(cache.TryGet(lower, out _)).IsFalse();
            const int CallsAfterInvalidation = 2;
            await Assert.That(cache.Get(upper)).IsEqualTo(CallsAfterInvalidation);
            await Assert.That(() => new MemoizingMRUCache<string, int>(static (_, _) => 0, invalidCapacity)).Throws<ArgumentOutOfRangeException>();
        });
}
