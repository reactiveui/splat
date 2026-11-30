// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests.ServiceLocation.GenericFirst;

/// <summary>Property-based tests for <see cref="Container{T}"/>.</summary>
public partial class ContainerTests
{
    /// <summary>The container under test, adapted for the shared model; the contract is ignored because the container has none.</summary>
    private static readonly ContractStoreAdapter Store = new(
        static (_, service) => Container<ContainerPropertyService>.Add(service),
        static (_, factory) => Container<ContainerPropertyService>.Add(factory),
        static _ => Container<ContainerPropertyService>.RemoveCurrent(),
        static _ => Container<ContainerPropertyService>.Clear(),
        static () => Container<ContainerPropertyService>.Clear(),
        static _ => Container<ContainerPropertyService>.HasRegistrations,
        static _ => Container<ContainerPropertyService>.TryGet(out var instance) ? instance : null,
        static _ => Container<ContainerPropertyService>.GetAll());

    /// <summary>Verifies the container matches a list model.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task MatchesAListModel(CancellationToken cancellationToken) =>
        ContractStoreModel.Operations(ContractStoreModel.SingleContract.Length).SampleAsync(
            operations => ContractStoreModel.VerifyAsync(Store, ContractStoreModel.SingleContract, operations, cancellationToken),
            threads: 1); // The container is static, so samples cannot run in parallel.
}
