// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;

namespace Splat;

/// <summary>Provides methods for locating and instantiating types from assemblies at runtime using reflection.</summary>
/// <remarks>This class is intended for internal use and supports dynamic type loading scenarios where types may
/// not be statically referenced. Methods in this class may not be compatible with ahead-of-time (AOT) compilation
/// environments due to their reliance on reflection.</remarks>
internal static class AssemblyFinder
{
    /// <summary>Attempts to load a type by its fully qualified name and create an instance of it, returning the instance if successful.</summary>
    /// <typeparam name="T">The type to instantiate. Must have a public parameterless constructor.</typeparam>
    /// <param name="fullTypeName">The fully qualified name of the type to load, including its namespace.</param>
    /// <returns>An instance of type T if the type is found and instantiated successfully; otherwise, null.</returns>
    /// <remarks>This method uses reflection to dynamically load types from the current assembly or its
    /// portable variant. It is not compatible with ahead-of-time (AOT) compilation and may not work in environments
    /// where reflection is restricted. The method returns null if the type cannot be found or instantiated.</remarks>
    [RequiresUnreferencedCode("This method uses reflection to dynamically load types and cannot be made AOT-compatible.")]
    [SuppressMessage(
        "StyleSharp",
        "SST2307:A generic method's type parameter appears in no parameter, so no caller can infer it",
        Justification = "T is the caller-supplied target type to instantiate; it is identified by its fully qualified name string, not a value of type T, so it cannot appear in the parameter list.")]
    internal static T? AttemptToLoadType<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] T>(string fullTypeName)
    {
        var thisType = typeof(AssemblyFinder);

        // AssemblyQualifiedName is null only for a generic type parameter; AssemblyFinder is a concrete
        // non-generic type, so it is always populated here.
        var thisTypeName = thisType.AssemblyQualifiedName!;

        AssemblyName[] toSearch =
        [
#if NET6_0_OR_GREATER
            new(thisTypeName.Replace($"{thisType.FullName}, ", string.Empty, StringComparison.CurrentCulture)),
            new(thisTypeName.Replace($"{thisType.FullName}, ", string.Empty, StringComparison.CurrentCulture).Replace(".Portable", string.Empty, StringComparison.CurrentCulture)),
#else
            new(thisTypeName.Replace($"{thisType.FullName}, ", string.Empty)),
            new(thisTypeName.Replace($"{thisType.FullName}, ", string.Empty).Replace(".Portable", string.Empty)),
#endif
        ];

        foreach (var assembly in toSearch)
        {
            var fullName = $"{fullTypeName}, {assembly.FullName}";
            try
            {
                var type = Type.GetType(fullName, false);
                if (type is null || type.IsAbstract || type.ContainsGenericParameters || !typeof(T).IsAssignableFrom(type))
                {
                    continue;
                }

                GC.KeepAlive(type);
                return (T?)Activator.CreateInstance(type);
            }
            catch (Exception exception) when (exception is ArgumentException or FileLoadException or TypeLoadException or MemberAccessException)
            {
                // Even with throwOnError disabled, malformed assembly names and nonconstructible types can throw.
            }
        }

        return default;
    }
}
