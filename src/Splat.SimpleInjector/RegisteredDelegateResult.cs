// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using SimpleInjector;

namespace Splat.SimpleInjector;

/// <summary>Checks the result of a delegate registered with Simple Injector.</summary>
internal static class RegisteredDelegateResult
{
    /// <summary>Returns a registered delegate's result, rejecting <see langword="null"/> as Simple Injector does.</summary>
    /// <typeparam name="T">The result type.</typeparam>
    /// <param name="value">The value the delegate produced.</param>
    /// <param name="serviceType">The type the delegate is registered for, used in the message.</param>
    /// <returns><paramref name="value"/>.</returns>
    /// <exception cref="ActivationException">Thrown when <paramref name="value"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static T Require<T>(T? value, Type serviceType)
        where T : class =>
        value ?? throw new ActivationException($"The registered delegate for type {serviceType} returned null.");
}
