// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;

namespace Splat.Tests;

/// <summary>Creates throwaway Exceptionless API keys for clients that never send anything.</summary>
/// <remarks>
/// The client only needs a key to count as configured. Generating one keeps credential-looking literals out of the
/// source, and each call returns a new value, so assigning one always raises the configuration-changed notification.
/// </remarks>
internal static class GeneratedApiKey
{
    /// <summary>Gets the key for <see cref="global::Exceptionless.ExceptionlessClient.Default"/>, created once per process.</summary>
    /// <remarks>The shared default client rejects a different key once it has started, so every test must reuse this one.</remarks>
    internal static string DefaultClient { get; } = Create();

    /// <summary>Creates a new random API key.</summary>
    /// <returns>A 32-character hexadecimal key.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string Create() => Guid.NewGuid().ToString("N", CultureInfo.InvariantCulture);
}
