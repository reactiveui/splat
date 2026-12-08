// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

using Splat.Common.Test;

namespace Splat.Tests.ServiceLocation;

/// <summary>Property-based tests for <see cref="ContractContainerCache{T}"/>.</summary>
public partial class ContractContainerCacheTests
{
    /// <summary>Verifies a per-resolver contract container matches a dictionary-of-lists model and never leaks into another resolver.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task MatchesADictionaryOfListsModelAndStaysIsolatedPerResolver(CancellationToken cancellationToken) =>
        ContractStoreModel.Operations(ContractStoreModel.NonNullContracts.Length).SampleAsync(async operations =>
        {
            var other = ContractContainerCache<ContainerPropertyService>.Get(new());
            var container = ContractContainerCache<ContainerPropertyService>.Get(new());
            var adapter = new ContractStoreAdapter(
                (contract, service) => container.Add(service, RequiredValue.Of(contract)),
                (contract, factory) => container.Add(factory, RequiredValue.Of(contract)),
                container.RemoveCurrent,
                container.Clear,
                container.ClearAll,
                container.HasRegistrations,
                contract => container.TryGet(contract, out var instance) ? instance : null,
                container.GetAll);

            await ContractStoreModel.VerifyAsync(adapter, ContractStoreModel.NonNullContracts, operations, cancellationToken);

            foreach (var contract in ContractStoreModel.NonNullContracts)
            {
                other.Add(new ContainerPropertyService(operations.Length), RequiredValue.Of(contract));
                await Assert.That(container.HasRegistrations(contract)).IsFalse();
                await Assert.That(other.HasRegistrations(contract)).IsTrue();
            }
        });
}
