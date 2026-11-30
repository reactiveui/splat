// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CsCheck;
using Microsoft.Extensions.DependencyInjection;
using Splat.Tests.ServiceLocation;

namespace Splat.Microsoft.Extensions.DependencyInjection.Tests;

/// <summary>Property-based tests for <see cref="MicrosoftDependencyResolver"/>.</summary>
[InheritsTests]
public sealed class MicrosoftDependencyResolverPropertyTests : BaseDependencyResolverPropertyTests<MicrosoftDependencyResolver>
{
    /// <summary>The dictionary key standing in for the null contract.</summary>
    private const string NullContractKey = "\0null";

    /// <summary>The contracts used by the provider tests: null, empty, whitespace, very long, unicode and look-alike names.</summary>
    private static readonly string?[] ProviderContracts =
        [null, string.Empty, " ", new('x', 1000), "café✓", "DefaultKey", "DefaultKey1"];

    /// <summary>Generates the contract index of each registration made before the provider is built.</summary>
    private static readonly Gen<int[]> RegistrationsGen = Gen.Int[0, ProviderContracts.Length - 1].Array[0, 20];

    /// <inheritdoc/>
    protected override bool SupportsRegistrationCallbacks => false;

    /// <inheritdoc/>
    protected override bool TreatsEmptyContractAsDefault => false;

    /// <inheritdoc/>
    protected override bool DisposesConstants => false;

    /// <inheritdoc/>
    protected override bool CompletesNonDisposableSingletonResolutionAfterDisposal => true;

    /// <summary>Verifies a resolver built over a finished provider reports exactly what was registered under each contract.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task AProviderBackedResolverMatchesTheRegistrationsMade(CancellationToken cancellationToken) =>
        RegistrationsGen.SampleAsync(async contractIndexes =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var services = new ServiceCollection();
            var expected = new Dictionary<string, List<int>>(StringComparer.Ordinal);
            for (var i = 0; i < contractIndexes.Length; i++)
            {
                var value = i;
                var contract = ProviderContracts[contractIndexes[i]];
                if (contract is null)
                {
                    _ = services.AddTransient(_ => new ProviderService(value));
                }
                else
                {
                    _ = services.AddKeyedTransient(contract, (_, _) => new ProviderService(value));
                }

                (CollectionsMarshal.GetValueRefOrAddDefault(expected, contract ?? NullContractKey, out _) ??= []).Add(value);
            }

            await using var provider = services.BuildServiceProvider();
            var resolver = new MicrosoftDependencyResolver(provider);

            foreach (var contract in ProviderContracts)
            {
                var values = expected.TryGetValue(contract ?? NullContractKey, out var list) ? list : [];
                await Assert.That(resolver.GetServices<ProviderService>(contract).Select(static item => item.Value).SequenceEqual(values)).IsTrue();
                await Assert.That(resolver.GetService<ProviderService>(contract)?.Value).IsEqualTo(values.Count == 0 ? null : values[^1]);
                await Assert.That(resolver.HasRegistration<ProviderService>(contract)).IsEqualTo(values.Count > 0);
            }
        });

    /// <summary>Verifies every mutation of a resolver built over a finished provider throws and changes nothing.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ProviderBackedResolversRejectEveryMutation(CancellationToken cancellationToken) =>
        Gen.Int[0, ProviderContracts.Length - 1].SampleAsync(async contractIndex =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var contract = ProviderContracts[contractIndex];
            await using var provider = new ServiceCollection().BuildServiceProvider();
            var resolver = new MicrosoftDependencyResolver(provider);

            await Assert.That(() => resolver.Register(static () => new ProviderService(0), contract)).Throws<InvalidOperationException>();
            await Assert.That(() => resolver.Register(static () => new ProviderService(0), typeof(ProviderService), contract)).Throws<InvalidOperationException>();
            await Assert.That(() => resolver.RegisterConstant(new ProviderService(0), contract)).Throws<InvalidOperationException>();
            await Assert.That(() => resolver.RegisterLazySingleton(static () => new ProviderService(0), contract)).Throws<InvalidOperationException>();
            await Assert.That(() => resolver.UnregisterCurrent<ProviderService>(contract)).Throws<InvalidOperationException>();
            await Assert.That(() => resolver.UnregisterAll<ProviderService>(contract)).Throws<InvalidOperationException>();
            await Assert.That(resolver.HasRegistration<ProviderService>(contract)).IsFalse();
        });

    /// <inheritdoc/>
    protected override MicrosoftDependencyResolver GetDependencyResolver() => new();

    /// <summary>A service that carries a value.</summary>
    /// <param name="value">The value the service carries.</param>
    private sealed class ProviderService(int value)
    {
        /// <summary>Gets the value.</summary>
        public int Value { get; } = value;
    }
}
