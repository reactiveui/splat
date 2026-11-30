// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using SimpleInjector;
using Splat.Common.Test;
using Splat.SimpleInjector;

namespace Splat.Simplnjector;

/// <summary>Checks the contract records before and after their transfer to Simple Injector.</summary>
public sealed class SimpleInjectorInitializerTests
{
    /// <summary>Includes distinct default, empty, whitespace, Unicode and similar named contracts.</summary>
    private static readonly string?[] Contracts = [null, string.Empty, " ", "\u2603", "named", "named-longer"];

    /// <summary>A service type that cannot be implicitly constructed by the container.</summary>
    private interface IProbe
    {
        /// <summary>Gets the registration index in the sample.</summary>
        int Position { get; }
    }

    /// <summary>Compares registration order, null filtering and singleton identity before and after replay.</summary>
    /// <returns>A task that completes after sampling registrations.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ReplayPreservesContractsOrderAndIdentity() =>
        Gen.Select(Gen.Int[0, Contracts.Length - 1], Gen.Int[0, 2]).Array[1, 18].SampleAsync(static async sample =>
        {
            using var initializer = new SimpleInjectorInitializer();
            var model = Enumerable.Range(0, Contracts.Length).Select(static _ => new List<IProbe>()).ToArray();
            var lazyCalls = 0;
            var lazyCount = 0;
            for (var position = 0; position < sample.Length; position++)
            {
                var (key, operation) = sample[position];
                var probe = new Probe(position);
                model[key].Add(probe);
                if (operation == 0)
                {
                    initializer.Register(() => probe, typeof(IProbe), Contracts[key]);
                }
                else if (operation == 1)
                {
                    initializer.RegisterConstant<IProbe>(probe, Contracts[key]);
                }
                else
                {
                    lazyCount++;
                    initializer.RegisterLazySingleton<IProbe>(
                        () =>
                        {
                            lazyCalls++;
                            return probe;
                        },
                        Contracts[key]);
                }
            }

            const int EmptyContractIndex = 1;
            initializer.Register<IProbe>(static () => null, Contracts[EmptyContractIndex]);
            await Assert.That(lazyCalls).IsEqualTo(0);
            using var resolver = new SimpleInjectorDependencyResolver(new Container(), initializer);
            var serviceType = TestType.Erase(typeof(IProbe));
            for (var key = 0; key < Contracts.Length; key++)
            {
                var contract = Contracts[key];
                var expected = model[key];
                var last = key == EmptyContractIndex ? null : expected.LastOrDefault();
                await Assert.That(initializer.GetServices<IProbe>(contract).SequenceEqual(expected)).IsTrue();
                await Assert.That(initializer.GetServices(serviceType, contract).Cast<IProbe>().Select(static value => value.Position)
                    .SequenceEqual(expected.Select(static value => value.Position))).IsTrue();
                await Assert.That(resolver.GetServices<IProbe>(contract).SequenceEqual(expected)).IsTrue();
                await Assert.That(initializer.GetService<IProbe>(contract)).IsEqualTo(last);
                await Assert.That(resolver.GetService<IProbe>(contract)).IsEqualTo(last);
                await Assert.That(initializer.HasRegistration<IProbe>(contract)).IsEqualTo(key == EmptyContractIndex || expected.Count > 0);
                await Assert.That(resolver.HasRegistration(serviceType, contract)).IsEqualTo(key == EmptyContractIndex || expected.Count > 0);
                await Assert.That(() => initializer.UnregisterCurrent<IProbe>(contract)).Throws<NotSupportedException>();
            }

            await Assert.That(lazyCalls).IsEqualTo(lazyCount);
        });

    /// <summary>A distinct instance in the registration model.</summary>
    /// <param name="position">The registration index.</param>
    private sealed class Probe(int position) : IProbe
    {
        /// <inheritdoc/>
        public int Position { get; } = position;
    }
}
