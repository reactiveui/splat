// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Splat.Tests.ServiceLocation;

/// <summary>Property-based tests for <see cref="InstanceGenericFirstDependencyResolver"/>.</summary>
[InheritsTests]
public sealed class InstanceGenericFirstDependencyResolverPropertyTests : BaseDependencyResolverPropertyTests<InstanceGenericFirstDependencyResolver>
{
    /// <inheritdoc/>
    protected override bool TreatsEmptyContractAsDefault => false;

    /// <inheritdoc/>
    protected override bool MixesGenericAndTypeRegistrations => false;

    /// <inheritdoc/>
    protected override InstanceGenericFirstDependencyResolver GetDependencyResolver() => new();
}
