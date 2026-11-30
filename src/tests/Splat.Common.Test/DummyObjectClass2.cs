// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;

namespace Splat.Tests.Mocks;

/// <summary>A dummy class used during Locator testing.</summary>
[ExcludeFromCodeCoverage]
public class DummyObjectClass2 : IDummyInterface
{
    /// <inheritdoc />
    public string Name => nameof(DummyObjectClass2);
}
