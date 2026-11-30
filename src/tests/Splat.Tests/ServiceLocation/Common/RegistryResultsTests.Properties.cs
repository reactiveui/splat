// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests.ServiceLocation;

/// <summary>Property-based tests for <see cref="RegistryResults"/>.</summary>
public partial class RegistryResultsTests
{
    /// <summary>The kind for a null result.</summary>
    private const int NullKind = 0;

    /// <summary>The kind for a plain string result.</summary>
    private const int StringKind = 1;

    /// <summary>The kind for a plain integer result.</summary>
    private const int IntegerKind = 2;

    /// <summary>The kind for a wrapper that produces a string.</summary>
    private const int WrappedStringKind = 3;

    /// <summary>The kind for a wrapper that produces null.</summary>
    private const int WrappedNullKind = 4;

    /// <summary>The longest result list generated.</summary>
    private const int LongestResultList = 20;

    /// <summary>Verifies Select matches unwrap-then-filter, runs each wrapper once and CountUnwrapped counts the non-null values.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task SelectMatchesUnwrapThenFilterAndRunsEachWrapperOnce(CancellationToken cancellationToken) =>
        Gen.Int[NullKind, WrappedNullKind].Array[0, LongestResultList].SampleAsync(async kinds =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var wrapperRuns = 0;
            var results = new object[kinds.Length];
            var expected = new List<string>();
            var expectedNonNull = 0;
            for (var i = 0; i < kinds.Length; i++)
            {
                var text = $"value{i}";
                var index = i;
                results[i] = kinds[i] switch
                {
                    NullKind => null!,
                    StringKind => text,
                    IntegerKind => index,
                    WrappedStringKind => new NullServiceType(() =>
                    {
                        wrapperRuns++;
                        return text;
                    }),
                    _ => new NullServiceType(() =>
                    {
                        wrapperRuns++;
                        return null;
                    }),
                };

                if (kinds[i] is StringKind or WrappedStringKind)
                {
                    expected.Add(text);
                }

                if (kinds[i] is StringKind or IntegerKind or WrappedStringKind)
                {
                    expectedNonNull++;
                }
            }

            var wrappers = kinds.Count(static kind => kind >= WrappedStringKind);

            await Assert.That(RegistryResults.Select<string>(results).SequenceEqual(expected)).IsTrue();
            await Assert.That(wrapperRuns).IsEqualTo(wrappers);

            wrapperRuns = 0;
            await Assert.That(RegistryResults.CountUnwrapped(results)).IsEqualTo(expectedNonNull);
            await Assert.That(wrapperRuns).IsEqualTo(wrappers);
        });
}
