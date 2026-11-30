// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;

namespace Splat.Common.Test;

/// <summary>An <see cref="IScreen"/> implementation.</summary>
/// <seealso cref="IScreen" />
[ExcludeFromCodeCoverage]
public class MockScreen : IScreen
{
    /// <inheritdoc />
    public string Name => nameof(MockScreen);
}
