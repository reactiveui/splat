// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Splat.Common.Test;

namespace Splat.Prism.Tests;

/// <summary>Checks Prism registration identity and explicit constructor arguments.</summary>
public partial class SplatContainerExtensionTests
{
    /// <summary>Includes the default name and look-alike named registrations.</summary>
    private static readonly string[] PropertyContracts = [string.Empty, " ", "\u2603", "key", "keys"];

    /// <summary>Verifies each contract resolves its last registration with the requested lifetime.</summary>
    /// <returns>A task that completes after sampling registrations.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ResolvesTheLastRegistrationForEachContract() =>
        Gen.Select(Gen.Int[0, PropertyContracts.Length - 1], Gen.Int[0, 2]).Array[1, 20].SampleAsync(
        static async operations =>
        {
            using var locator = new AppLocatorScope();
            using var container = new SplatContainerExtension();
            var model = new Dictionary<int, (int Value, bool Singleton)>();
            for (var position = 0; position < operations.Length; position++)
            {
                var value = position;
                var (key, operation) = operations[position];
                var contract = PropertyContracts[key];
                switch (operation)
                {
                    case 0:
                        {
                            _ = container.Register(typeof(ResolvedValue), typeof(ResolvedValue), contract, () => new ResolvedValue(value));
                            break;
                        }

                    case 1:
                        {
                            _ = container.RegisterInstance(typeof(ResolvedValue), new ResolvedValue(value), contract);
                            break;
                        }

                    default:
                        {
                            _ = container.RegisterSingleton(typeof(ResolvedValue), typeof(ResolvedValue), contract, () => new ResolvedValue(value));
                            break;
                        }
                }

                model[key] = (value, operation != 0);
            }

            for (var key = 0; key < PropertyContracts.Length; key++)
            {
                var contract = PropertyContracts[key];
                var found = model.TryGetValue(key, out var expected);
                await Assert.That(container.IsRegistered(typeof(ResolvedValue), contract)).IsEqualTo(found);
                if (!found)
                {
                    await Assert.That(() => container.Resolve(typeof(ResolvedValue), contract)).Throws<InvalidOperationException>();
                    continue;
                }

                var first = (ResolvedValue)container.Resolve(typeof(ResolvedValue), contract);
                var second = (ResolvedValue)container.Resolve(typeof(ResolvedValue), contract);
                await Assert.That(first.Value).IsEqualTo(expected.Value);
                await Assert.That(ReferenceEquals(first, second)).IsEqualTo(expected.Singleton);
            }
        },
        threads: 1);

    /// <summary>Verifies the constructor receives the supplied objects in call order.</summary>
    /// <returns>A task that completes after sampling positional arguments.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ActivationKeepsArgumentOrder() =>
        Gen.Int.Array[0, 20].SampleAsync(
        static async values =>
        {
            using var locator = new AppLocatorScope();
            using var container = new SplatContainerExtension();
            _ = container.Register(typeof(OrderedArguments), typeof(OrderedArguments));
            _ = container.Register(typeof(ResolvedValue), typeof(ResolvedValue));
            var arguments = values.Select(static value => (typeof(int), (object)value)).ToArray();
            var resolved = (OrderedArguments)container.Resolve(typeof(OrderedArguments), arguments);
            await Assert.That(resolved.Values.Cast<int>().SequenceEqual(values)).IsTrue();
            await Assert.That(() => container.Resolve(typeof(IDisposable))).Throws<InvalidOperationException>();
            await Assert.That(() => container.Resolve(typeof(IDisposable), arguments)).Throws<InvalidOperationException>();
            await Assert.That(() => container.Resolve(typeof(OrderedArguments), "missing", arguments)).Throws<InvalidOperationException>();
            await Assert.That(() => container.Resolve(typeof(ResolvedValue), arguments)).Throws<InvalidOperationException>();
        },
        threads: 1);

    /// <summary>Checks that a second disposal does not replace the already reset locator.</summary>
    /// <returns>A task that completes after checking locator identity.</returns>
    [Test]
    public async Task DisposeResetsTheLocatorOnlyOnce()
    {
        using var locator = new AppLocatorScope();
        var container = new SplatContainerExtension();
        await Assert.That(AppLocator.Current).IsSameReferenceAs(container.Instance);

        container.Dispose();
        var reset = AppLocator.Current;
        container.Dispose();

        await Assert.That(reset).IsNotSameReferenceAs(container.Instance);
        await Assert.That(AppLocator.Current).IsSameReferenceAs(reset);
    }

    /// <summary>Carries the registration index so the resolved value can be matched to the model.</summary>
    /// <param name="value">The registration index.</param>
    private sealed class ResolvedValue(int value)
    {
        /// <summary>Gets the registration index.</summary>
        public int Value { get; } = value;
    }

    /// <summary>Captures the positional array passed by Prism.</summary>
    /// <param name="values">The constructor arguments.</param>
    private sealed class OrderedArguments(object[] values)
    {
        /// <summary>Gets the arguments in the order received.</summary>
        public object[] Values { get; } = values;
    }
}
