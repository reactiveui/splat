// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NETCOREAPP3_0_OR_GREATER && !NETSTANDARD2_1_OR_GREATER

using System.Diagnostics;

namespace System.Diagnostics.CodeAnalysis;

/// <summary>Specifies that the parameter is not <see langword="null"/> when the method returns <see cref="ReturnValue"/>.</summary>
[ExcludeFromCodeCoverage]
[DebuggerNonUserCode]
[AttributeUsage(AttributeTargets.Parameter)]
internal sealed class NotNullWhenAttribute : Attribute
{
    /// <summary>Initializes a new instance of the <see cref="NotNullWhenAttribute"/> class.</summary>
    /// <param name="returnValue">The return value that means the parameter is not <see langword="null"/>.</param>
    internal NotNullWhenAttribute(bool returnValue) => ReturnValue = returnValue;

    /// <summary>Gets the return value that means the parameter is not <see langword="null"/>.</summary>
    internal bool ReturnValue { get; }
}

#endif
