// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Splat;

/// <summary>The level and composite format string of a message the typed-argument overloads write.</summary>
/// <param name="Level">The level the message is written at.</param>
/// <param name="MessageFormat">The composite format string.</param>
internal readonly record struct FormattedLogEntry(LogLevel Level, string MessageFormat);
