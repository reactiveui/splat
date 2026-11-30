// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Splat;

/// <summary>How much of a service's registrations an unregister call removes.</summary>
internal enum RegistrationRemoval
{
    /// <summary>Removes only the most recent registration.</summary>
    Current = 0,

    /// <summary>Removes every registration.</summary>
    All = 1,
}
