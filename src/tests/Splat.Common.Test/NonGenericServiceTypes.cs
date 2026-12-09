// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Splat.Common.Test;

/// <summary>Service types for tests that call the non-generic <see cref="Type"/> overloads on purpose.</summary>
/// <remarks>
/// Passing these instead of a <see langword="typeof"/> expression keeps CA2263 from steering the call to the generic
/// overload, which a separate test already covers.
/// </remarks>
public static class NonGenericServiceTypes
{
    /// <summary>Gets the <see cref="Type"/> of <see cref="Test.ViewModelOne"/>, typed as a plain <see cref="Type"/>.</summary>
    public static Type ViewModelOne { get; } = typeof(ViewModelOne);
}
