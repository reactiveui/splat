// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;

using Splat.Microsoft.Extensions.DependencyInjection;

namespace Splat.Builder;

/// <summary>
/// Provides a module that configures dependency resolution using the Microsoft.Extensions.DependencyInjection service
/// collection.
/// </summary>
/// <remarks>This module enables integration of Microsoft.Extensions.DependencyInjection with dependency resolver
/// frameworks that support modules. It is typically used to bridge third-party or legacy dependency resolution systems
/// with the Microsoft DI container.</remarks>
[System.Diagnostics.DebuggerDisplay("MicrosoftDependencyResolverModule: {_container}")]
public sealed class MicrosoftDependencyResolverModule : IModule
{
    /// <summary>The service collection that registrations are applied to when the module runs.</summary>
    private readonly IServiceCollection _container;

    /// <summary>Initializes a new instance of the <see cref="MicrosoftDependencyResolverModule"/> class.</summary>
    /// <param name="serviceCollection">The service collection.</param>
    public MicrosoftDependencyResolverModule(IServiceCollection serviceCollection)
    {
        ArgumentExceptionHelper.ThrowIfNull(serviceCollection);
        _container = serviceCollection;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Configure(IMutableDependencyResolver resolver) => _container.UseMicrosoftDependencyResolver();
}
