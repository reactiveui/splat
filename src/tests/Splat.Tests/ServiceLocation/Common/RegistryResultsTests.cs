// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Splat.Tests.ServiceLocation;

/// <summary>Tests for <see cref="RegistryResults"/>.</summary>
public class RegistryResultsTests
{
    /// <summary>The first plain value.</summary>
    private const string First = "first";

    /// <summary>The second plain value.</summary>
    private const string Second = "second";

    /// <summary>The value a <see cref="NullServiceType"/> wrapper produces.</summary>
    private const string Wrapped = "wrapped";

    /// <summary>A value that is not a <see cref="string"/>.</summary>
    private const int NotAString = 42;

    /// <summary>The number of times a wrapper's factory runs for one selection.</summary>
    private const int SingleFactoryCall = 1;

    /// <summary>Verifies an empty result set selects nothing.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SelectWithNoResultsReturnsEmpty() =>
        await Assert.That(RegistryResults.Select<string>([])).IsEmpty();

    /// <summary>Verifies results that all match are returned in registration order.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SelectWithAllMatchingResultsKeepsOrder() =>
        await Assert.That(RegistryResults.Select<string>([First, Second]))
            .IsEquivalentTo([First, Second], TUnit.Assertions.Enums.CollectionOrdering.Matching);

    /// <summary>Verifies wrappers are unwrapped, and non-matching values and wrapped nulls are dropped, keeping order.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SelectUnwrapsAndFiltersMixedResults()
    {
        object[] results = [First, NotAString, new NullServiceType(static () => Wrapped), new NullServiceType(static () => null!), Second];

        await Assert.That(RegistryResults.Select<string>(results))
            .IsEquivalentTo([First, Wrapped, Second], TUnit.Assertions.Enums.CollectionOrdering.Matching);
    }

    /// <summary>Verifies a wrapper's factory runs once per selection.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SelectRunsEachWrapperFactoryOnce()
    {
        var calls = 0;
        object[] results = [new NullServiceType(() =>
        {
            calls++;
            return Wrapped;
        })];

        _ = RegistryResults.Select<string>(results);

        await Assert.That(calls).IsEqualTo(SingleFactoryCall);
    }

    /// <summary>Verifies a null result set is rejected.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SelectWithNullResultsThrows() =>
        await Assert.That(static () => RegistryResults.Select<string>(null!)).Throws<ArgumentNullException>();
}
