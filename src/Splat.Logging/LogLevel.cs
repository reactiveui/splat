// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Splat;

/// <summary>Specifies the minimum severity level of a log message.</summary>
/// <remarks>Use this enumeration to indicate the importance or urgency of log entries. Higher values represent
/// more severe conditions, such as errors or fatal failures, while lower values are used for informational or debugging
/// messages. The specific meaning and handling of each level may vary depending on the logging framework or application
/// configuration.</remarks>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1008:Enums should have zero value", Justification = "Existing API")]
public enum LogLevel
{
    /// <summary>The log message is for debugging purposes.</summary>
    Debug = 1,

    /// <summary>The log message is for information purposes.</summary>
    Info = 2,

    /// <summary>The log message is for warning purposes.</summary>
    Warn = 3,

    /// <summary>The log message is for error purposes.</summary>
    Error = 4,

    /// <summary>The log message is for fatal purposes.</summary>
    Fatal = 5,
}
