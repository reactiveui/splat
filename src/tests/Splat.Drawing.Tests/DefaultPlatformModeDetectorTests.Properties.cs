// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Drawing.Tests;

/// <summary>Tests the design-host filename and probe rules.</summary>
public sealed class DefaultPlatformModeDetectorTests
{
    /// <summary>A directory component longer than typical filesystem path limits.</summary>
    private const int OversizeComponentLength = 8192;

    /// <summary>Checks that a network-style prefix does not consume the final executable name.</summary>
    /// <param name="prefix">The opening separators of the malformed path.</param>
    /// <param name="host">The final executable name.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("//", "Blend.exe")]
    [Arguments("/\\", "xDesProc.exe")]
    public async Task NetworkStylePrefixDoesNotHideDesignHost(string prefix, string host) =>
        await Assert.That(DefaultPlatformModeDetector.IsDesignEnvironmentEntry($"{prefix}server\0\u2603/{host}")).IsTrue();

    /// <summary>Checks that a drive prefix is recognized only on Windows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DriveRelativeDesignHostUsesPlatformSeparators() =>
        await Assert.That(DefaultPlatformModeDetector.IsDesignEnvironmentEntry("C:Blend.exe")).IsEqualTo(OperatingSystem.IsWindows());

    /// <summary>Checks hostile path strings without accessing the filesystem.</summary>
    /// <returns>A task that completes after sampling path strings and probe results.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task OnlyTheFinalPathComponentIdentifiesTheHost() =>
        Gen.Select(Gen.String, Gen.Bool, Gen.Bool).SampleAsync(static async sample =>
        {
            var (directory, wpf, winRt) = sample;
            var prefix = $"/{directory}\0\u2603/";
            (string? Path, bool Expected)[] cases =
            [
                (null, false), (string.Empty, false), ($"{prefix}Blend.ExE", true),
                ($"{prefix}xDesProc.exe", true), ($"{prefix}Blend.exe/", false),
                ($"{prefix}Blend.exe.tmp", false), ($"/{new string('a', OversizeComponentLength)}/Blend.exe", true),
            ];

            foreach (var (path, expected) in cases)
            {
                await Assert.That(DefaultPlatformModeDetector.IsDesignEnvironmentEntry(path)).IsEqualTo(expected);
                await Assert.That(DefaultPlatformModeDetector.ResolveDesignMode(wpf, winRt, path)).IsEqualTo(wpf || winRt || expected);
            }
        });
}
