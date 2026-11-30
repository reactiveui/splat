// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;

namespace Splat.Common.Test;

/// <summary>View Model One.</summary>
[ExcludeFromCodeCoverage]
public class ViewModelOne : IViewModelOne
{
    /// <inheritdoc />
    public string Name => nameof(ViewModelOne);
}
