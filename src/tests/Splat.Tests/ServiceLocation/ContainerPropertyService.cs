// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Splat.Tests.ServiceLocation;

/// <summary>A private-to-the-tests service type, so the static generic containers hold only the property tests' data.</summary>
/// <param name="value">The identifying value.</param>
internal sealed class ContainerPropertyService(int value)
{
    /// <summary>Gets the identifying value.</summary>
    internal int Value { get; } = value;
}
