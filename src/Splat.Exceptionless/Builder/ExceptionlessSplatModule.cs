// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Exceptionless;

using Splat.Exceptionless;

namespace Splat.Builder;

/// <summary>Provides a Splat module that configures logging to use Exceptionless as the logging backend.</summary>
/// <remarks>This module enables integration of Exceptionless logging with Splat by registering an
/// Exceptionless-based logger in the dependency resolver. Register this module with your Splat dependency resolver to
/// route log messages to Exceptionless.</remarks>
[System.Diagnostics.DebuggerDisplay("ExceptionlessSplatModule: {_container}")]
public sealed class ExceptionlessSplatModule : IModule
{
    /// <summary>The Exceptionless client that the registered logger is configured against.</summary>
    private readonly ExceptionlessClient _container;

    /// <summary>Initializes a new instance of the <see cref="ExceptionlessSplatModule"/> class.</summary>
    /// <param name="exceptionlessClient">The Exceptionless client.</param>
    public ExceptionlessSplatModule(ExceptionlessClient exceptionlessClient)
    {
        ArgumentExceptionHelper.ThrowIfNull(exceptionlessClient);
        _container = exceptionlessClient;
    }

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Configure(IMutableDependencyResolver resolver) => resolver.UseExceptionlessWithWrappingFullLogger(_container);
}
