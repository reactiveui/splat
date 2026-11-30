// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Splat.NLog;

namespace Splat.Builder;

/// <summary>Provides an Autofac module that configures NLog as the logging backend for Splat-based applications.</summary>
/// <remarks>This module enables integration of NLog with Splat by registering the necessary logging services. Add
/// this module to your dependency injection container to ensure that Splat uses NLog for logging throughout the
/// application.</remarks>
public sealed class NLogSplatModule : IModule
{
    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Configure(IMutableDependencyResolver resolver) => resolver.UseNLogWithWrappingFullLogger();
}
