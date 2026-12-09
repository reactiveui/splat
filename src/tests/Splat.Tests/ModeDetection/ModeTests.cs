// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Common.Test;
using Splat.ModeDetection;

namespace Splat.Tests.ModeDetection;

/// <summary>Tests for the mode detection behaviour.</summary>
[NotInParallel]
public class ModeTests
{
    /// <summary>The mode detector scope used to isolate each test.</summary>
    private ModeDetectorScope? _modeDetectorScope;

    /// <summary>Setup method to initialize ModeDetectorScope before each test.</summary>
    [Before(HookType.Test)]
    public void SetUpModeDetectorScope() => _modeDetectorScope = new();

    /// <summary>Teardown method to dispose ModeDetectorScope after each test.</summary>
    [After(HookType.Test)]
    public void TearDownModeDetectorScope()
    {
        _modeDetectorScope?.Dispose();
        _modeDetectorScope = null;
    }

    /// <summary>Tests the <see cref="Mode.Run"/> mode.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RunModeTest()
    {
        // Arrange
        ModeDetector.OverrideModeDetector(Mode.Run);

        // Act
        var inUnitTestRunner = ModeDetector.InUnitTestRunner();

        // Assert
        await Assert.That(inUnitTestRunner).IsFalse();
    }

    /// <summary>Tests the <see cref="Mode.Test"/> mode.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TestModeTest()
    {
        // Arrange
        ModeDetector.OverrideModeDetector(Mode.Test);

        // Act
        var inUnitTestRunner = ModeDetector.InUnitTestRunner();

        // Assert
        await Assert.That(inUnitTestRunner).IsTrue();
    }

    /// <summary>Tests that ModeDetector caches results properly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ModeDetectorCachesResults()
    {
        // Arrange
        ModeDetector.OverrideModeDetector(Mode.Test);

        // Act - Call multiple times
        var result1 = ModeDetector.InUnitTestRunner();
        var result2 = ModeDetector.InUnitTestRunner();
        var result3 = ModeDetector.InUnitTestRunner();

        using (Assert.Multiple())
        {
            // Assert - Should all be the same (cached)
            await Assert.That(result1).IsTrue();
            await Assert.That(result2).IsTrue();
            await Assert.That(result3).IsTrue();
        }
    }

    /// <summary>Tests that overriding mode detector clears cache.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ModeDetectorOverrideClearsCache()
    {
        // Arrange
        ModeDetector.OverrideModeDetector(Mode.Test);
        var result1 = ModeDetector.InUnitTestRunner();
        await Assert.That(result1).IsTrue();

        // Act - Override with different mode
        ModeDetector.OverrideModeDetector(Mode.Run);
        var result2 = ModeDetector.InUnitTestRunner();

        // Assert - Should reflect new mode
        await Assert.That(result2).IsFalse();
    }

    /// <summary>Tests that ModeDetector handles null detector gracefully.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ModeDetectorHandlesNullDetector()
    {
        // Arrange
        ModeDetector.OverrideModeDetector(NullArgument.Of<IModeDetector>(null));

        // Act
        var result = ModeDetector.InUnitTestRunner();

        // Assert - Should return false as fallback
        await Assert.That(result).IsFalse();
    }
}
