// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests.ServiceLocation;

/// <summary>Property-based tests for <see cref="ServiceTypeRegistryCache.Registry"/>.</summary>
public partial class ServiceTypeRegistryCacheTests
{
    /// <summary>Verifies a per-resolver registry matches a dictionary-of-lists model, keeping each contract exactly as given.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task MatchesADictionaryOfListsModel(CancellationToken cancellationToken) =>
        ServiceRegistryModel.Operations.SampleAsync(operations =>
        {
            var registry = ServiceTypeRegistryCache.Get(new());
            var adapter = new RegistryAdapter(
                registry.Register,
                registry.TrackNonGenericRegistration,
                registry.UnregisterCurrent,
                registry.UnregisterAll,
                registry.Clear,
                registry.GetService,
                registry.GetServices,
                registry.GetCount,
                registry.HasRegistration,
                registry.HasNonGenericRegistrations,
                registry.GetAllFactoriesForDisposal);

            return ServiceRegistryModel.VerifyAsync(adapter, static contract => contract, operations, cancellationToken);
        });
}
