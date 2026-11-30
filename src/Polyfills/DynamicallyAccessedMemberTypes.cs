// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NET

namespace System.Diagnostics.CodeAnalysis;

/// <summary>
/// Specifies the types of members that are dynamically accessed.
/// This enumeration has a <see cref="FlagsAttribute"/> attribute that allows a
/// bitwise combination of its member values.
/// </summary>
[Flags]
[SuppressMessage(
    "Design",
    "SST2303:Flags enums should declare bit values",
    Justification = "Mirrors the shape of the corresponding BCL type (System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes); the polyfill compiles only where the BCL lacks it.")]
internal enum DynamicallyAccessedMemberTypes
{
    /// <summary>Specifies no members.</summary>
    None = 0,

    /// <summary>Specifies the default, parameterless public constructor.</summary>
    PublicParameterlessConstructor = 1 << 0,

    /// <summary>Specifies the public constructors that take parameters.</summary>
    PublicParameterizedConstructors = 1 << 1,

    /// <summary>Specifies all public constructors.</summary>
    PublicConstructors = PublicParameterizedConstructors | PublicParameterlessConstructor,

    /// <summary>Specifies all non-public constructors.</summary>
    NonPublicConstructors = 1 << 2,

    /// <summary>Specifies all public methods.</summary>
    PublicMethods = 1 << 3,

    /// <summary>Specifies all non-public methods.</summary>
    NonPublicMethods = 1 << 4,

    /// <summary>Specifies all public fields.</summary>
    PublicFields = 1 << 5,

    /// <summary>Specifies all non-public fields.</summary>
    NonPublicFields = 1 << 6,

    /// <summary>Specifies all public nested types.</summary>
    PublicNestedTypes = 1 << 7,

    /// <summary>Specifies all non-public nested types.</summary>
    NonPublicNestedTypes = 1 << 8,

    /// <summary>Specifies all public properties.</summary>
    PublicProperties = 1 << 9,

    /// <summary>Specifies all non-public properties.</summary>
    NonPublicProperties = 1 << 10,

    /// <summary>Specifies all public events.</summary>
    PublicEvents = 1 << 11,

    /// <summary>Specifies all non-public events.</summary>
    NonPublicEvents = 1 << 12,

    /// <summary>Specifies all interfaces implemented by the type.</summary>
    Interfaces = 1 << 13,

    /// <summary>Specifies all members.</summary>
    All = PublicConstructors | NonPublicConstructors | PublicMethods | NonPublicMethods
        | PublicFields | NonPublicFields | PublicNestedTypes | NonPublicNestedTypes
        | PublicProperties | NonPublicProperties | PublicEvents | NonPublicEvents | Interfaces,
}

#else
using System.Runtime.CompilerServices;

[assembly: TypeForwardedTo(typeof(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes))]
#endif
