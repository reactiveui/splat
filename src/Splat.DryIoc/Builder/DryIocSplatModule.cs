// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using DryIoc;

using Splat.DryIoc;

namespace Splat.Builder;

/// <summary>Provides a module for integrating DryIoc as the dependency injection container within Splat-based applications.</summary>
/// <remarks>This module enables the use of DryIoc for resolving dependencies in applications that utilize the
/// Splat library. It is typically registered with a dependency resolver during application startup to configure DryIoc
/// as the underlying container.</remarks>
[System.Diagnostics.DebuggerDisplay("DryIocSplatModule: {_container}")]
public sealed class DryIocSplatModule : IModule
{
    /// <summary>The DryIoc container that registrations are applied to when the module runs.</summary>
    private readonly IContainer _container;

    /// <summary>Initializes a new instance of the <see cref="DryIocSplatModule"/> class.</summary>
    /// <param name="container">The DryIoc container.</param>
    public DryIocSplatModule(IContainer container)
    {
        ArgumentExceptionHelper.ThrowIfNull(container);
        _container = container;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Configure(IMutableDependencyResolver resolver) => _container.UseDryIocDependencyResolver();
}
