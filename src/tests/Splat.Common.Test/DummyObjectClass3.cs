// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;

namespace Splat.Tests.Mocks;

/// <summary>A dummy class used during Locator testing.</summary>
[ExcludeFromCodeCoverage]
public class DummyObjectClass3 : IDummyInterface
{
    /// <inheritdoc />
    public string Name => nameof(DummyObjectClass3);
}
