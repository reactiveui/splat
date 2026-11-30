// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace Splat;

/// <summary>Provides access to the current bitmap loader used for loading bitmap images within the application.</summary>
/// <remarks>The bitmap loader is responsible for resolving and loading bitmap resources. The default
/// implementation is obtained from the application's dependency resolver. This class is typically used to configure or
/// retrieve the global bitmap loader instance. Changing the current loader affects all subsequent bitmap loading
/// operations that rely on this static context.</remarks>
public static class BitmapLoader
{
    /// <summary>
    /// The current bitmap loader, resolved eagerly from the locator. This can be refined
    /// later if the "Detect in Unit Test Runner" detection is moved into Splat.
    /// </summary>
    private static IBitmapLoader? _current = AppLocator.Current.GetService<IBitmapLoader>();

    /// <summary>Gets or sets the current default bitmap loader instance used by the application.</summary>
    /// <remarks>This property provides access to the global bitmap loader implementation. Setting this
    /// property replaces the current default loader for all subsequent bitmap loading operations. Typically, this is
    /// configured during application startup and should not be changed at runtime unless reconfiguring the dependency
    /// resolver.</remarks>
    public static IBitmapLoader Current
    {
        get => RequireLoader();
        set => _current = value;
    }

    /// <summary>Gets the current bitmap loader state, if available. Used by test scopes.</summary>
    /// <returns>The current <see cref="IBitmapLoader"/> instance representing the loader state, or <see langword="null"/> if no
    /// state is set.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IBitmapLoader? GetState() => _current;

    /// <summary>Restores the current bitmap loader state to the specified value. Used by test scopes.</summary>
    /// <param name="state">The bitmap loader state to restore. Can be null to clear the current state.</param>
    internal static void RestoreState(IBitmapLoader? state) => _current = state;

    /// <summary>Resets the internal bitmap loader state to use the current application service instance. Used by test scopes.</summary>
    /// <remarks>This method is intended for internal use to reinitialize the bitmap loader, typically after
    /// application service changes. It should not be called directly by application code.</remarks>
    internal static void ResetState() => _current = AppLocator.Current.GetService<IBitmapLoader>();

    /// <summary>Gets the registered bitmap loader.</summary>
    /// <returns>The registered <see cref="IBitmapLoader"/>.</returns>
    /// <exception cref="BitmapLoaderException">Thrown when no bitmap loader is registered.</exception>
    private static IBitmapLoader RequireLoader() =>
        _current ?? throw new BitmapLoaderException("Could not find a default bitmap loader. This should never happen, your dependency resolver is broken");
}
