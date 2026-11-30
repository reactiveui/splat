// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.DryIoc.Tests;

/// <summary>Tests DryIoc's default and keyed registration rules.</summary>
public sealed partial class DryIocDependencyResolverTests
{
    /// <summary>Checks that unkeyed registrations append, while explicit DryIoc look-alike keys stay isolated.</summary>
    /// <returns>A task that completes after sampling the resolver.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task DefaultAndLookAlikeContractsStaySeparate() =>
        Gen.Select(Gen.Int[2, 12], Gen.Int[1, 100]).SampleAsync(static async sample =>
        {
            var (count, suffix) = sample;
            var contract = $"DefaultKey{suffix}";
            using var resolver = new DryIocDependencyResolver();
            var constants = Enumerable.Range(0, count).Select(static _ => new object()).ToArray();
            foreach (var constant in constants)
            {
                resolver.RegisterConstant(constant, string.Empty);
            }

            var named = new object();
            resolver.RegisterConstant(new object(), contract);
            resolver.RegisterConstant(named, contract);

            using (Assert.Multiple())
            {
                await Assert.That(resolver.HasRegistration<object>(string.Empty)).IsTrue();
                await Assert.That(resolver.GetServices<object>().SequenceEqual(constants)).IsTrue();
                await Assert.That(resolver.GetService<object>(string.Empty)).IsSameReferenceAs(constants[^1]);
                await Assert.That(resolver.GetServices<object>(contract).SequenceEqual([named])).IsTrue();
            }

            resolver.UnregisterAll<object>(string.Empty);
            await Assert.That(resolver.HasRegistration<object>()).IsFalse();
            await Assert.That(resolver.GetService<object>(contract)).IsSameReferenceAs(named);
        });
}
