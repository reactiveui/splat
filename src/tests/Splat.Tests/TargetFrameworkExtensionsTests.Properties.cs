// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests;

/// <summary>Checks exact framework names and the uniqueness of their short names.</summary>
public partial class TargetFrameworkExtensionsTests
{
    /// <summary>Checks that only exact keys from the known monikers map to short names.</summary>
    /// <returns>A task that completes after sampling monikers and nearby non-matches.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task LookupDoesNotFoldCaseOrIgnoreWhitespace() =>
        Gen.Select(Gen.OneOf(FrameworkNamesTestSource.ToArray()), Gen.String).SampleAsync(static async sample =>
        {
            var ((framework, expected), extra) = sample;
            var values = FrameworkNamesTestSource.Select(static entry => entry.FrameworkName.GetTargetFrameworkName()).ToArray();
            await Assert.That(framework.GetTargetFrameworkName()).IsEqualTo(expected);
            await Assert.That(values.Distinct(StringComparer.Ordinal).Count()).IsEqualTo(values.Length);
            await Assert.That(framework.ToLowerInvariant().GetTargetFrameworkName()).IsNull();
            await Assert.That($" {framework}".GetTargetFrameworkName()).IsNull();
            await Assert.That($"{framework} {extra}".GetTargetFrameworkName()).IsNull();
        });
}
