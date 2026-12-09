// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NET5_0_OR_GREATER

using System.Diagnostics;

namespace System.Diagnostics.CodeAnalysis;

/// <summary>Specifies that the listed members are not <see langword="null"/> when the member returns <see cref="ReturnValue"/>.</summary>
[ExcludeFromCodeCoverage]
[DebuggerNonUserCode]
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property, Inherited = false, AllowMultiple = true)]
internal sealed class MemberNotNullWhenAttribute : Attribute
{
    /// <summary>Initializes a new instance of the <see cref="MemberNotNullWhenAttribute"/> class.</summary>
    /// <param name="returnValue">The return value that means the members are not <see langword="null"/>.</param>
    /// <param name="members">The names of the members that are not <see langword="null"/>.</param>
    internal MemberNotNullWhenAttribute(bool returnValue, params string[] members)
    {
        ReturnValue = returnValue;
        Members = members;
    }

    /// <summary>Gets the return value that means the members are not <see langword="null"/>.</summary>
    internal bool ReturnValue { get; }

    /// <summary>Gets the names of the members that are not <see langword="null"/>.</summary>
    internal string[] Members { get; }
}

#endif
