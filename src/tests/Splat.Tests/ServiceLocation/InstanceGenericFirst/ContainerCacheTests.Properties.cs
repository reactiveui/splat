// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests.ServiceLocation;

/// <summary>Property-based tests for <see cref="ContainerCache{T}"/>.</summary>
public partial class ContainerCacheTests
{
    /// <summary>Verifies a per-resolver container matches a list model and never leaks into another resolver.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task MatchesAListModelAndStaysIsolatedPerResolver(CancellationToken cancellationToken) =>
        ContractStoreModel.Operations(ContractStoreModel.SingleContract.Length).SampleAsync(async operations =>
        {
            var other = ContainerCache<ContainerPropertyService>.Get(new());
            var container = ContainerCache<ContainerPropertyService>.Get(new());
            var adapter = new ContractStoreAdapter(
                (_, service) => container.Add(service),
                (_, factory) => container.Add(factory),
                _ => container.RemoveCurrent(),
                _ => container.Clear(),
                container.Clear,
                _ => container.HasRegistrations,
                _ => container.TryGet(out var instance) ? instance : null,
                _ => container.GetAll());

            await ContractStoreModel.VerifyAsync(adapter, ContractStoreModel.SingleContract, operations, cancellationToken);

            other.Add(new ContainerPropertyService(operations.Length));

            await Assert.That(container.HasRegistrations).IsFalse();
            await Assert.That(other.HasRegistrations).IsTrue();
        });
}
