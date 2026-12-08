// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CsCheck;

using Splat.Common.Test;

namespace Splat.Tests.ServiceLocation;

/// <summary>Model-based property tests shared by every in-box <see cref="IDependencyResolver"/>.</summary>
/// <typeparam name="T">The dependency resolver to test.</typeparam>
[NotInParallel]
public abstract class BaseDependencyResolverPropertyTests<T>
    where T : IDependencyResolver
{
    /// <summary>The operation code for a generic Register call.</summary>
    private const int RegisterGenericOperation = 0;

    /// <summary>The operation code for a non-generic Register call.</summary>
    private const int RegisterNonGenericOperation = 1;

    /// <summary>The operation code for a RegisterConstant call.</summary>
    private const int RegisterConstantOperation = 2;

    /// <summary>The operation code for a RegisterLazySingleton call.</summary>
    private const int RegisterLazyOperation = 3;

    /// <summary>The operation code for a generic UnregisterCurrent call.</summary>
    private const int UnregisterCurrentGenericOperation = 4;

    /// <summary>The operation code for a non-generic UnregisterCurrent call.</summary>
    private const int UnregisterCurrentNonGenericOperation = 5;

    /// <summary>The operation code for a generic UnregisterAll call.</summary>
    private const int UnregisterAllGenericOperation = 6;

    /// <summary>The operation code for a non-generic UnregisterAll call.</summary>
    private const int UnregisterAllNonGenericOperation = 7;

    /// <summary>The length of the very long contract.</summary>
    private const int LongContractLength = 1000;

    /// <summary>The longest operation sequence generated.</summary>
    private const int LongestSequence = 40;

    /// <summary>The number of distinct service types.</summary>
    private const int ServiceTypeCount = 2;

    /// <summary>The number of registrations in the lifetime tests.</summary>
    private const int LongestLifetimeList = 12;

    /// <summary>The lifetime kind for a constant.</summary>
    private const int ConstantLifetime = 0;

    /// <summary>The lifetime kind for a lazy singleton that is resolved.</summary>
    private const int ResolvedLazyLifetime = 1;

    /// <summary>The number of contracts in the pool.</summary>
    private const int ContractCount = 7;

    /// <summary>The contracts for resolvers that treat the empty contract as the default one: null, empty, whitespace, very long, unicode and look-alike names.</summary>
    private static readonly string?[] DefaultAliasedContracts =
        [null, string.Empty, " ", new('x', LongContractLength), "café✓", "DefaultKey", "DefaultKey1"];

    /// <summary>The contracts for resolvers that keep null and empty apart, so the empty contract is replaced by a plain name.</summary>
    private static readonly string?[] DistinctContracts =
        [null, "other", " ", new('x', LongContractLength), "café✓", "DefaultKey", "DefaultKey1"];

    /// <summary>Generates operation sequences as (operation, type index, contract index) triples.</summary>
    private static readonly Gen<(int Operation, int TypeIndex, int ContractIndex)[]> OperationsGen = Gen.Select(
        Gen.Int[RegisterGenericOperation, UnregisterAllNonGenericOperation],
        Gen.Int[0, ServiceTypeCount - 1],
        Gen.Int[0, ContractCount - 1]).Array[0, LongestSequence];

    /// <summary>Gets a value indicating whether the resolver treats the empty contract the same as a null one.</summary>
    /// <remarks>
    /// <see cref="ModernDependencyResolver"/> and <see cref="FuncDependencyResolver"/> do; the generic-first resolvers keep the two apart,
    /// so their tests never mix null and empty contracts.
    /// </remarks>
    protected virtual bool TreatsEmptyContractAsDefault => true;

    /// <summary>Gets a value indicating whether registrations for one service type may be made through both the generic and the <see cref="Type"/> overloads.</summary>
    /// <remarks>
    /// The generic-first resolvers keep generic registrations in per-type containers that a runtime <see cref="Type"/> cannot reach without
    /// reflection: a generic read ignores later <see cref="Type"/> registrations, and unregistering by <see cref="Type"/> leaves the generic
    /// ones behind. For them the first service type is only ever registered and removed through the generic overloads, and the second only
    /// through the <see cref="Type"/> overloads.
    /// </remarks>
    protected virtual bool MixesGenericAndTypeRegistrations => true;

    /// <summary>Gets a value indicating whether a registration under a non-empty contract replaces the earlier ones instead of adding to them.</summary>
    protected virtual bool ReplacesNamedRegistrations => false;

    /// <summary>Gets a value indicating whether the resolver supports registration callbacks.</summary>
    /// <remarks>When it does not, subscribing must throw <see cref="NotSupportedException"/>.</remarks>
    protected virtual bool SupportsRegistrationCallbacks => true;

    /// <summary>Gets a value indicating whether the underlying registration list can be changed by removal.</summary>
    protected virtual bool SupportsUnregistration => true;

    /// <summary>Gets a value indicating whether whitespace also aliases the null contract.</summary>
    protected virtual bool TreatsWhitespaceContractAsDefault => false;

    /// <summary>Gets a value indicating whether constants are disposed with the resolver.</summary>
    /// <remarks><see cref="FuncDependencyResolver"/> only disposes the services its caller-supplied lookup returns, so it opts out.</remarks>
    protected virtual bool DisposesConstants => true;

    /// <summary>Gets a value indicating whether the resolver owns values created by its setup-phase singleton factories.</summary>
    protected virtual bool DisposesResolvedLazySingletons => true;

    /// <summary>Gets a value indicating whether the container may finish an in-flight resolve for a non-disposable singleton after disposal.</summary>
    protected virtual bool CompletesNonDisposableSingletonResolutionAfterDisposal => false;

    /// <summary>Gets the contracts the operations use.</summary>
    private string?[] Contracts => TreatsEmptyContractAsDefault ? DefaultAliasedContracts : DistinctContracts;

    /// <summary>Verifies the resolver matches a dictionary-of-lists model, and that generic and non-generic paths are interchangeable.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task MatchesADictionaryOfListsModel(CancellationToken cancellationToken) =>
        OperationsGen.SampleAsync(
            async operations =>
            {
                using var resolver = GetDependencyResolver();
                var model = new Dictionary<(int TypeIndex, string Contract), List<int>>();
                var traits = new ResolverTraits(MixesGenericAndTypeRegistrations, ReplacesNamedRegistrations, TreatsWhitespaceContractAsDefault);

                for (var step = 0; step < operations.Length; step++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var (operation, typeIndex, contractIndex) = operations[step];
                    var contract = Contracts[contractIndex];
                    if (SupportsUnregistration || operation <= RegisterLazyOperation)
                    {
                        Apply(resolver, model, operation, typeIndex, contract, step, traits);
                    }
                    else if (operation is UnregisterCurrentGenericOperation or UnregisterCurrentNonGenericOperation)
                    {
                        await Assert.That(() => UnregisterCurrent(resolver, operation == UnregisterCurrentGenericOperation, typeIndex, contract)).Throws<NotSupportedException>();
                    }
                    else
                    {
                        await Assert.That(() => UnregisterAll(resolver, operation == UnregisterAllGenericOperation, typeIndex, contract)).Throws<NotSupportedException>();
                    }

                    await AssertMatchesAsync(resolver, model, typeIndex, contract, traits.WhitespaceAliasesDefault);
                }

                for (var typeIndex = 0; typeIndex < ServiceTypeCount; typeIndex++)
                {
                    foreach (var contract in Contracts)
                    {
                        await AssertMatchesAsync(resolver, model, typeIndex, contract, traits.WhitespaceAliasesDefault);
                    }
                }
            },
            threads: 1); // Some resolvers keep static state, so samples cannot run in parallel.

    /// <summary>Verifies a lazy singleton factory runs at most once however often it is resolved, and never when it is not resolved.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task LazySingletonsRunTheirFactoryAtMostOnce(CancellationToken cancellationToken) =>
        Gen.Select(Gen.Int[0, LongestLifetimeList], Gen.Int[0, ContractCount - 1]).SampleAsync(
            async pair =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                var (resolutions, contractIndex) = pair;
                var contract = Contracts[contractIndex];
                var runs = 0;
                using var resolver = GetDependencyResolver();
                resolver.RegisterLazySingleton(
                    () =>
                    {
                        runs++;
                        return new FirstService(runs);
                    },
                    contract);

                await Assert.That(runs).IsEqualTo(0);
                for (var i = 0; i < resolutions; i++)
                {
                    await Assert.That(RequiredValue.Of(resolver.GetService<FirstService>(contract)).Value).IsEqualTo(1);
                    await Assert.That(resolver.GetServices<FirstService>(contract).Count()).IsEqualTo(1);
                }

                await Assert.That(runs).IsEqualTo(Math.Min(resolutions, 1));
            },
            threads: 1);

    /// <summary>Verifies each callback fires once per existing registration and once per later registration, and never after disposal.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task RegistrationCallbacksFireOncePerRegistration(CancellationToken cancellationToken) =>
        OperationsGen.SampleAsync(
            async operations =>
            {
                using var resolver = GetDependencyResolver();
                if (!SupportsRegistrationCallbacks)
                {
                    await Assert.That(() => resolver.ServiceRegistrationCallback<FirstService>(static _ => { })).Throws<NotSupportedException>();
                    return;
                }

                var registrations = new Dictionary<(int TypeIndex, string Contract), int>();
                var subscriptions = new List<CallbackSubscription>();

                for (var step = 0; step < operations.Length; step++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var (operation, typeIndex, contractIndex) = operations[step];
                    var contract = Contracts[contractIndex];
                    var key = (typeIndex, contract ?? string.Empty);
                    _ = registrations.TryGetValue(key, out var existing);

                    if (operation <= RegisterConstantOperation)
                    {
                        RegisterOne(resolver, typeIndex, contract, step);
                        registrations[key] = existing + 1;
                        foreach (var subscription in subscriptions.Where(item => !item.Disposed && item.Key == key))
                        {
                            subscription.Expected++;
                        }
                    }
                    else if (operation <= UnregisterCurrentGenericOperation)
                    {
                        var subscription = new CallbackSubscription(key, existing);
                        subscription.Handle = Subscribe(resolver, typeIndex, contract, subscription);
                        subscriptions.Add(subscription);
                    }
                    else if (subscriptions.Count > 0)
                    {
                        var subscription = subscriptions[step % subscriptions.Count];
                        RequiredValue.Of(subscription.Handle).Dispose();
                        subscription.Disposed = true;
                    }

                    foreach (var subscription in subscriptions)
                    {
                        await Assert.That(subscription.Actual).IsEqualTo(subscription.Expected);
                    }
                }
            },
            threads: 1);

    /// <summary>Verifies constants and resolved lazy singletons are disposed exactly once, even when the resolver is disposed twice.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task DisposeDisposesTrackedSingletonsExactlyOnce(CancellationToken cancellationToken) =>
        Gen.Int[ConstantLifetime, ResolvedLazyLifetime + 1].Array[0, LongestLifetimeList].SampleAsync(
            async lifetimes =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                var probes = new List<DisposableProbe>();
                var unresolvedRuns = 0;
                var resolver = GetDependencyResolver();
                resolver.RegisterLazySingleton(
                    () =>
                    {
                        unresolvedRuns++;
                        return new DisposableProbe();
                    },
                    "unresolved");

                for (var i = 0; i < lifetimes.Length; i++)
                {
                    var contract = $"contract{i}";
                    var probe = new DisposableProbe();
                    if (lifetimes[i] == ConstantLifetime)
                    {
                        if (DisposesConstants)
                        {
                            probes.Add(probe);
                        }

                        resolver.RegisterConstant(probe, contract);
                    }
                    else if (lifetimes[i] == ResolvedLazyLifetime)
                    {
                        if (DisposesResolvedLazySingletons)
                        {
                            probes.Add(probe);
                        }

                        resolver.RegisterLazySingleton(() => probe, contract);
                        _ = resolver.GetService<DisposableProbe>(contract);
                    }
                    else
                    {
                        resolver.RegisterLazySingleton(
                            () =>
                            {
                                unresolvedRuns++;
                                return probe;
                            },
                            contract);
                    }
                }

                resolver.Dispose();
                resolver.Dispose();

                foreach (var probe in probes)
                {
                    await Assert.That(probe.DisposeCount).IsEqualTo(1);
                }

                await Assert.That(unresolvedRuns).IsEqualTo(0);
            },
            threads: 1);

    /// <summary>Verifies that a disposable singleton is cleaned up when its factory closes the resolver.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task LazySingletonResolutionDuringDisposalRespectsOwnership(CancellationToken cancellationToken) =>
        Gen.Select(Gen.Int[0, ContractCount - 1], Gen.Bool).SampleAsync(
            async sample =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                var (contractIndex, disposable) = sample;
                var contract = Contracts[contractIndex];
                var probe = disposable ? new DisposableProbe() : null;
                var value = (object?)probe ?? new object();
                var resolver = GetDependencyResolver();
                resolver.RegisterLazySingleton(
                    () =>
                    {
                        resolver.Dispose();
                        return value;
                    },
                    contract);

                if (!disposable && CompletesNonDisposableSingletonResolutionAfterDisposal)
                {
                    await Assert.That(resolver.GetService<object>(contract)).IsSameReferenceAs(value);
                    return;
                }

                await Assert.That(() => resolver.GetService<object>(contract)).Throws<ObjectDisposedException>();
                if (probe is not null)
                {
                    await Assert.That(probe.DisposeCount).IsEqualTo(1);
                }
            },
            threads: 1);

    /// <summary>Creates a fresh resolver for one sample.</summary>
    /// <returns>The resolver under test.</returns>
    protected abstract T GetDependencyResolver();

    /// <summary>Registers one service through the path the operation selects.</summary>
    /// <param name="resolver">The resolver.</param>
    /// <param name="typeIndex">The service type index.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="value">The value the service carries.</param>
    private static void RegisterOne(IDependencyResolver resolver, int typeIndex, string? contract, int value)
    {
        if (typeIndex == 0)
        {
            resolver.Register(() => new FirstService(value), contract);
        }
        else
        {
            resolver.Register(() => new SecondService(value), typeof(SecondService), contract);
        }
    }

    /// <summary>Subscribes a callback for the service type and contract.</summary>
    /// <param name="resolver">The resolver.</param>
    /// <param name="typeIndex">The service type index.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="subscription">The subscription that counts the calls.</param>
    /// <returns>The handle that ends the subscription.</returns>
    private static IDisposable Subscribe(IDependencyResolver resolver, int typeIndex, string? contract, CallbackSubscription subscription) =>
        typeIndex == 0
            ? resolver.ServiceRegistrationCallback<FirstService>(contract, _ => subscription.Actual++)
            : resolver.ServiceRegistrationCallback(ServiceType(typeIndex), contract, _ => subscription.Actual++);

    /// <summary>Applies one operation to the resolver and the model.</summary>
    /// <param name="resolver">The resolver under test.</param>
    /// <param name="model">The model.</param>
    /// <param name="operation">The operation code.</param>
    /// <param name="typeIndex">The service type index.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="value">The value an added service carries.</param>
    /// <param name="traits">How the resolver differs from the plain dictionary-of-lists model.</param>
    private static void Apply(
        IDependencyResolver resolver,
        Dictionary<(int TypeIndex, string Contract), List<int>> model,
        int operation,
        int typeIndex,
        string? contract,
        int value,
        ResolverTraits traits)
    {
        var key = (typeIndex, ModelContract(contract, traits.WhitespaceAliasesDefault));
        var mixesPaths = traits.MixesPaths;
        if (operation <= RegisterLazyOperation)
        {
            Register(resolver, RegistrationOperation(operation, typeIndex, mixesPaths), typeIndex, contract, value);
            var list = CollectionsMarshal.GetValueRefOrAddDefault(model, key, out _) ??= [];
            if (traits.ReplacesNamedRegistrations && key.Item2.Length > 0)
            {
                list.Clear();
            }

            list.Add(value);
        }
        else if (operation is UnregisterCurrentGenericOperation or UnregisterCurrentNonGenericOperation)
        {
            UnregisterCurrent(resolver, UsesGenericOverload(operation == UnregisterCurrentGenericOperation, typeIndex, mixesPaths), typeIndex, contract);
            if (model.TryGetValue(key, out var current) && current.Count > 0)
            {
                current.RemoveAt(current.Count - 1);
            }
        }
        else
        {
            UnregisterAll(resolver, UsesGenericOverload(operation == UnregisterAllGenericOperation, typeIndex, mixesPaths), typeIndex, contract);
            _ = model.Remove(key);
        }
    }

    /// <summary>Decides whether an unregister call uses the generic overload.</summary>
    /// <param name="requested">Whether the operation asked for the generic overload.</param>
    /// <param name="typeIndex">The service type index.</param>
    /// <param name="mixesPaths">Whether the resolver allows one service type on both paths.</param>
    /// <returns><see langword="true"/> to use the generic overload.</returns>
    private static bool UsesGenericOverload(bool requested, int typeIndex, bool mixesPaths) =>
        requested || (!mixesPaths && typeIndex == 0);

    /// <summary>Picks the registration operation, keeping the two service types on separate paths when the resolver cannot mix them.</summary>
    /// <param name="operation">The requested registration operation code.</param>
    /// <param name="typeIndex">The service type index.</param>
    /// <param name="mixesPaths">Whether the resolver allows one service type on both paths.</param>
    /// <returns>The operation code to use: the first type stays on the generic overloads and the second on the type overloads.</returns>
    private static int RegistrationOperation(int operation, int typeIndex, bool mixesPaths) =>
        mixesPaths || (typeIndex == 0 && operation != RegisterNonGenericOperation) ? operation : RegisterGenericOperation;

    /// <summary>Removes the newest registration through the generic or non-generic path.</summary>
    /// <param name="resolver">The resolver.</param>
    /// <param name="generic">Whether to use the generic path.</param>
    /// <param name="typeIndex">The service type index.</param>
    /// <param name="contract">The contract.</param>
    private static void UnregisterCurrent(IDependencyResolver resolver, bool generic, int typeIndex, string? contract)
    {
        if (generic && typeIndex == 0)
        {
            resolver.UnregisterCurrent<FirstService>(contract);
        }
        else if (generic)
        {
            resolver.UnregisterCurrent<SecondService>(contract);
        }
        else
        {
            resolver.UnregisterCurrent(ServiceType(typeIndex), contract);
        }
    }

    /// <summary>Removes every registration through the generic or non-generic path.</summary>
    /// <param name="resolver">The resolver.</param>
    /// <param name="generic">Whether to use the generic path.</param>
    /// <param name="typeIndex">The service type index.</param>
    /// <param name="contract">The contract.</param>
    private static void UnregisterAll(IDependencyResolver resolver, bool generic, int typeIndex, string? contract)
    {
        if (generic && typeIndex == 0)
        {
            resolver.UnregisterAll<FirstService>(contract);
        }
        else if (generic)
        {
            resolver.UnregisterAll<SecondService>(contract);
        }
        else
        {
            resolver.UnregisterAll(ServiceType(typeIndex), contract);
        }
    }

    /// <summary>Reads the newest value, every value and the registration flag through the generic path.</summary>
    /// <param name="resolver">The resolver.</param>
    /// <param name="typeIndex">The service type index.</param>
    /// <param name="contract">The contract.</param>
    /// <returns>The newest value, every value and the registration flag.</returns>
    private static (int? Newest, int[] All, bool Has) ObserveGeneric(IDependencyResolver resolver, int typeIndex, string? contract) =>
        typeIndex == 0
            ? (
                resolver.GetService<FirstService>(contract)?.Value,
                [.. resolver.GetServices<FirstService>(contract).Select(static item => item.Value)],
                resolver.HasRegistration<FirstService>(contract))
            : (
                resolver.GetService<SecondService>(contract)?.Value,
                [.. resolver.GetServices<SecondService>(contract).Select(static item => item.Value)],
                resolver.HasRegistration<SecondService>(contract));

    /// <summary>Registers one service through the generic, non-generic, constant or lazy path.</summary>
    /// <param name="resolver">The resolver.</param>
    /// <param name="operation">The registration operation code.</param>
    /// <param name="typeIndex">The service type index.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="value">The value the service carries.</param>
    private static void Register(IDependencyResolver resolver, int operation, int typeIndex, string? contract, int value)
    {
        if (operation == RegisterGenericOperation)
        {
            RegisterOne(resolver, typeIndex, contract, value);
        }
        else if (operation == RegisterNonGenericOperation && typeIndex == 0)
        {
            resolver.Register(() => new FirstService(value), typeof(FirstService), contract);
        }
        else if (operation == RegisterNonGenericOperation)
        {
            resolver.Register<SecondService>(() => new(value), contract);
        }
        else if (operation == RegisterConstantOperation && typeIndex == 0)
        {
            resolver.RegisterConstant(new FirstService(value), contract);
        }
        else if (operation == RegisterConstantOperation)
        {
            resolver.RegisterConstant(new SecondService(value), contract);
        }
        else if (typeIndex == 0)
        {
            resolver.RegisterLazySingleton(() => new FirstService(value), contract);
        }
        else
        {
            resolver.RegisterLazySingleton(() => new SecondService(value), contract);
        }
    }

    /// <summary>Gets the service type for an index.</summary>
    /// <param name="typeIndex">The service type index.</param>
    /// <returns>The type.</returns>
    private static Type ServiceType(int typeIndex) => typeIndex == 0 ? typeof(FirstService) : typeof(SecondService);

    /// <summary>Asserts every read path reports what the model expects for one type and contract.</summary>
    /// <param name="resolver">The resolver under test.</param>
    /// <param name="model">The model.</param>
    /// <param name="typeIndex">The service type index.</param>
    /// <param name="contract">The contract.</param>
    /// <param name="whitespaceAliasesDefault">Whether whitespace is unkeyed in this resolver.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    private static async Task AssertMatchesAsync(
        IDependencyResolver resolver,
        Dictionary<(int TypeIndex, string Contract), List<int>> model,
        int typeIndex,
        string? contract,
        bool whitespaceAliasesDefault)
    {
        var expected = model.TryGetValue((typeIndex, ModelContract(contract, whitespaceAliasesDefault)), out var list) ? list : [];
        int? expectedLast = expected.Count == 0 ? null : expected[^1];
        var type = ServiceType(typeIndex);

        var (newest, all, has) = ObserveGeneric(resolver, typeIndex, contract);

        await Assert.That(newest).IsEqualTo(expectedLast);
        await Assert.That(all.SequenceEqual(expected)).IsTrue();
        await Assert.That(has).IsEqualTo(expected.Count > 0);
        await Assert.That((resolver.GetService(type, contract) as ValuedService)?.Value).IsEqualTo(expectedLast);
        await Assert.That(resolver.GetServices(type, contract).Cast<ValuedService>().Select(static item => item.Value).SequenceEqual(expected)).IsTrue();
        await Assert.That(resolver.HasRegistration(type, contract)).IsEqualTo(expected.Count > 0);
    }

    /// <summary>Returns the model key for an explicit or default contract.</summary>
    /// <param name="contract">The optional contract.</param>
    /// <param name="whitespaceAliasesDefault">Whether whitespace is unkeyed in this resolver.</param>
    /// <returns>The model key.</returns>
    private static string ModelContract(string? contract, bool whitespaceAliasesDefault) =>
        whitespaceAliasesDefault && string.IsNullOrWhiteSpace(contract) ? string.Empty : contract ?? string.Empty;

    /// <summary>How a resolver differs from the plain dictionary-of-lists model.</summary>
    /// <param name="MixesPaths">Whether one service type may be registered through both the generic and the type overloads.</param>
    /// <param name="ReplacesNamedRegistrations">Whether a registration under a non-empty contract replaces the earlier ones.</param>
    /// <param name="WhitespaceAliasesDefault">Whether whitespace represents a default registration.</param>
    private readonly record struct ResolverTraits(bool MixesPaths, bool ReplacesNamedRegistrations, bool WhitespaceAliasesDefault);

    /// <summary>A service that carries a value.</summary>
    /// <param name="value">The value the service carries.</param>
    private class ValuedService(int value)
    {
        /// <summary>Gets the value.</summary>
        public int Value { get; } = value;
    }

    /// <summary>The first service type.</summary>
    /// <param name="value">The value the service carries.</param>
    private sealed class FirstService(int value) : ValuedService(value);

    /// <summary>The second service type.</summary>
    /// <param name="value">The value the service carries.</param>
    private sealed class SecondService(int value) : ValuedService(value);

    /// <summary>A disposable that counts its disposals.</summary>
    private sealed class DisposableProbe : IDisposable
    {
        /// <summary>Gets how many times the probe was disposed.</summary>
        public int DisposeCount { get; private set; }

        /// <inheritdoc/>
        public void Dispose() => DisposeCount++;
    }

    /// <summary>Tracks one callback subscription and how often its callback ran.</summary>
    /// <param name="key">The service type index and normalized contract the callback listens to.</param>
    /// <param name="expected">The number of calls expected so far.</param>
    private sealed class CallbackSubscription((int TypeIndex, string Contract) key, int expected)
    {
        /// <summary>Gets the service type index and normalized contract the callback listens to.</summary>
        public (int TypeIndex, string Contract) Key { get; } = key;

        /// <summary>Gets or sets the number of calls expected so far.</summary>
        public int Expected { get; set; } = expected;

        /// <summary>Gets or sets the number of calls received.</summary>
        public int Actual { get; set; }

        /// <summary>Gets or sets a value indicating whether the subscription was disposed.</summary>
        public bool Disposed { get; set; }

        /// <summary>Gets or sets the handle that ends the subscription.</summary>
        public IDisposable? Handle { get; set; }
    }
}
