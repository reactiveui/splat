// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests.ServiceLocation.GenericFirst;

/// <summary>Property-based tests for <see cref="ContractContainer{T}"/>.</summary>
public partial class ContractContainerTests
{
    /// <summary>The container under test, adapted for the shared model.</summary>
    private static readonly ContractStoreAdapter Store = new(
        static (contract, service) => ContractContainer<ContainerPropertyService>.Add(service, contract),
        static (contract, factory) => ContractContainer<ContainerPropertyService>.Add(factory, contract),
        ContractContainer<ContainerPropertyService>.RemoveCurrent,
        ContractContainer<ContainerPropertyService>.Clear,
        ContractContainer<ContainerPropertyService>.ClearAll,
        ContractContainer<ContainerPropertyService>.HasRegistrations,
        static contract => ContractContainer<ContainerPropertyService>.TryGet(contract, out var instance) ? instance : null,
        ContractContainer<ContainerPropertyService>.GetAll);

    /// <summary>Verifies the container matches a dictionary-of-lists model, treating a null contract as the empty contract.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task MatchesADictionaryOfListsModel(CancellationToken cancellationToken) =>
        ContractStoreModel.Operations(ContractStoreModel.NullableContracts.Length).SampleAsync(
            operations => ContractStoreModel.VerifyAsync(Store, ContractStoreModel.NullableContracts, operations, cancellationToken),
            threads: 1); // The container is static, so samples cannot run in parallel.
}
