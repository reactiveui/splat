// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using DryIoc;
using Splat.Tests.ServiceLocation;

namespace Splat.DryIoc.Tests;

/// <summary>Property-based tests for <see cref="DryIocDependencyResolver"/>.</summary>
[InheritsTests]
public sealed class DryIocDependencyResolverPropertyTests : BaseDependencyResolverPropertyTests<DryIocDependencyResolver>
{
    /// <inheritdoc/>
    protected override bool ReplacesNamedRegistrations => true;

    /// <inheritdoc/>
    protected override bool SupportsRegistrationCallbacks => false;

    /// <inheritdoc/>
    protected override bool ReportsDisposalDuringLazyConstruction => false;

    /// <inheritdoc/>
    protected override DryIocDependencyResolver GetDependencyResolver() => new(new Container());
}
