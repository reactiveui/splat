// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Splat.Tests.ServiceLocation;

/// <summary>Adapts a non-generic service type registry so a single model can drive it.</summary>
/// <param name="Register">Registers a factory for a service type and contract.</param>
/// <param name="Track">Records that the service type and contract hold a non-generic registration.</param>
/// <param name="UnregisterCurrent">Removes the newest factory for a service type and contract.</param>
/// <param name="UnregisterAll">Removes every factory for a service type and contract.</param>
/// <param name="Clear">Removes everything.</param>
/// <param name="GetService">Invokes the newest factory.</param>
/// <param name="GetServices">Invokes every factory and keeps the non-null results.</param>
/// <param name="GetCount">Counts the factories, including those that return null.</param>
/// <param name="HasRegistration">Reports whether any factory exists.</param>
/// <param name="HasNonGenericRegistrations">Reports whether a non-generic registration is tracked.</param>
/// <param name="GetAllFactoriesForDisposal">Returns every live factory.</param>
internal sealed record RegistryAdapter(
    Action<Type, Func<object?>, string?> Register,
    Action<Type, string?> Track,
    Action<Type, string?> UnregisterCurrent,
    Action<Type, string?> UnregisterAll,
    Action Clear,
    Func<Type, string?, object?> GetService,
    Func<Type, string?, object[]> GetServices,
    Func<Type, string?, int> GetCount,
    Func<Type, string?, bool> HasRegistration,
    Func<Type, string?, bool> HasNonGenericRegistrations,
    Func<Func<object?>[]> GetAllFactoriesForDisposal);
