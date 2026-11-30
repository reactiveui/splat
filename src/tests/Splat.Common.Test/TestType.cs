// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace Splat.Common.Test;

/// <summary>Supplies <see cref="Type"/> values to tests that deliberately exercise the non-generic overloads.</summary>
public static class TestType
{
    /// <summary>Returns <paramref name="type"/> unchanged, so a call that takes it stays on its non-generic overload.</summary>
    /// <param name="type">The type to pass on.</param>
    /// <returns>The same <see cref="Type"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Type Erase(Type type) => type;
}
