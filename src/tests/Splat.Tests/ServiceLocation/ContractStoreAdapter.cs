// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Splat.Tests.ServiceLocation;

/// <summary>Adapts one of the container classes so a single model can drive it.</summary>
/// <param name="AddInstance">Adds a constant instance under a contract.</param>
/// <param name="AddFactory">Adds a factory under a contract.</param>
/// <param name="RemoveCurrent">Removes the newest registration under a contract.</param>
/// <param name="Clear">Removes every registration under a contract.</param>
/// <param name="ClearAll">Removes every registration under every contract.</param>
/// <param name="HasRegistrations">Reports whether a contract holds any registration.</param>
/// <param name="TryGet">Resolves the newest registration under a contract.</param>
/// <param name="GetAll">Resolves every non-null registration under a contract.</param>
internal sealed record ContractStoreAdapter(
    Action<string?, ContainerPropertyService> AddInstance,
    Action<string?, Func<ContainerPropertyService?>> AddFactory,
    Action<string> RemoveCurrent,
    Action<string> Clear,
    Action ClearAll,
    Func<string, bool> HasRegistrations,
    Func<string, ContainerPropertyService?> TryGet,
    Func<string, ContainerPropertyService[]> GetAll);
