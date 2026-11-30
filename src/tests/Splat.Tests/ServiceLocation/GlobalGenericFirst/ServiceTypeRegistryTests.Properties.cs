// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests.ServiceLocation.GenericFirst;

/// <summary>Property-based tests for <see cref="ServiceTypeRegistry"/>.</summary>
public partial class ServiceTypeRegistryTests
{
    /// <summary>The registry under test, adapted for the shared model.</summary>
    private static readonly RegistryAdapter Registry = new(
        ServiceTypeRegistry.Register,
        ServiceTypeRegistry.TrackNonGenericRegistration,
        ServiceTypeRegistry.UnregisterCurrent,
        ServiceTypeRegistry.UnregisterAll,
        ServiceTypeRegistry.Clear,
        ServiceTypeRegistry.GetService,
        ServiceTypeRegistry.GetServices,
        ServiceTypeRegistry.GetCount,
        ServiceTypeRegistry.HasRegistration,
        ServiceTypeRegistry.HasNonGenericRegistrations,
        ServiceTypeRegistry.GetAllFactoriesForDisposal);

    /// <summary>Verifies the registry matches a dictionary-of-lists model, treating a null contract as the empty contract.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task MatchesADictionaryOfListsModel(CancellationToken cancellationToken) =>
        ServiceRegistryModel.Operations.SampleAsync(
            operations => ServiceRegistryModel.VerifyAsync(Registry, static contract => contract ?? string.Empty, operations, cancellationToken),
            threads: 1); // The registry is static, so samples cannot run in parallel.
}
