// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests;

/// <summary>Tests loading names that are malformed, absent or not constructible.</summary>
public partial class AssemblyFinderTests
{
    /// <summary>Checks that malformed and nonconstructible type descriptions produce no instance.</summary>
    /// <returns>A task that completes after sampling type descriptions.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task InvalidTypeDescriptionsReturnNoInstance() =>
        Gen.String.SampleAsync(static async fragment =>
        {
            string[] names = [$"Missing`1[[{fragment}", $"Missing+{fragment}\0", $"Missing, {fragment}, Version=not-a-version", "Splat.Locator"];
            foreach (var name in names)
            {
                await Assert.That(AssemblyFinder.AttemptToLoadType<object>(name)).IsNull();
            }
        });
}
