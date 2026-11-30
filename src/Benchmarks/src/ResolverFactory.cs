// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Splat.Benchmarks;

/// <summary>Creates the empty resolver a benchmark runs against.</summary>
internal static class ResolverFactory
{
    /// <summary>Creates an empty resolver of the requested kind.</summary>
    /// <param name="resolver">The kind of resolver to create.</param>
    /// <returns>A new resolver with no registrations.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the resolver type is unknown.</exception>
    internal static IDependencyResolver Create(ResolverType resolver) => resolver switch
    {
        ResolverType.Global => new GlobalGenericFirstDependencyResolver(),
        ResolverType.Instance => new InstanceGenericFirstDependencyResolver(),
        ResolverType.Modern => new ModernDependencyResolver(),
        _ => throw new InvalidOperationException($"Unknown resolver type: {resolver}"),
    };
}
