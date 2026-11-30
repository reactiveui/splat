// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Splat;

/// <summary>Stateless helpers for registration callbacks.</summary>
internal static class RegistrationCallbacks
{
    /// <summary>Calls a new registration callback once for each registration that already exists.</summary>
    /// <param name="existing">The number of registrations that already exist.</param>
    /// <param name="callback">The callback to call.</param>
    /// <param name="subscription">The subscription passed to every call and returned.</param>
    /// <returns><paramref name="subscription"/>.</returns>
    internal static IDisposable ReplayExisting(int existing, Action<IDisposable> callback, IDisposable subscription)
    {
        for (var i = 0; i < existing; i++)
        {
            callback(subscription);
        }

        return subscription;
    }
}
