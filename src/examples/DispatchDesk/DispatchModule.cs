// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat;
using Splat.Builder;

namespace DispatchDesk;

/// <summary>Registers the shared delivery queue and a fresh packing label for each request.</summary>
internal sealed class DispatchModule : IModule
{
    /// <inheritdoc/>
    public void Configure(IMutableDependencyResolver resolver)
    {
        resolver.RegisterLazySingleton(static () => new Queue<string>());
        resolver.Register(static () => new System.Text.StringBuilder());
    }
}
