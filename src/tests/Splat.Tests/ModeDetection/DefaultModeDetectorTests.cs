// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Common.Test;

namespace Splat.Tests.ModeDetection;

/// <summary>Tests for the <see cref="DefaultModeDetector"/>.</summary>
public partial class DefaultModeDetectorTests
{
    /// <summary>The environment variable / AppContext key used to flag a test run.</summary>
    private const string DotnetRunningInTest = "DOTNET_RUNNING_IN_TEST";

    /// <summary>The environment variable that signals a run under the NUnit test runner.</summary>
    private const string NUnitTest = "NUNIT_TEST";

    /// <summary>Test that DefaultModeDetector can detect unit test runner.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DefaultModeDetectorCanDetectUnitTestRunner()
    {
        // Arrange
        var detector = new DefaultModeDetector();

        // Act
        var result = detector.InUnitTestRunner();

        // Assert
        // Since we're running under TUnit, this should return true
        using (Assert.Multiple())
        {
            await Assert.That(result.HasValue).IsTrue();
            await Assert.That(RequiredValue.Of(result)).IsTrue();
        }
    }

    /// <summary>Test that DefaultModeDetector implements IModeDetector.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DefaultModeDetectorImplementsIModeDetector()
    {
        // Arrange & Act
        var detector = new DefaultModeDetector();

        // Assert
        await Assert.That(detector).IsAssignableTo<IModeDetector>();
    }

    /// <summary>Test that DefaultModeDetector implements IEnableLogger.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DefaultModeDetectorImplementsIEnableLogger()
    {
        // Arrange & Act
        var detector = new DefaultModeDetector();

        // Assert
        await Assert.That(detector).IsAssignableTo<IEnableLogger>();
    }

    /// <summary>Test that DefaultModeDetector handles exceptions gracefully.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DefaultModeDetectorHandlesExceptionsGracefully()
    {
        // Arrange
        var detector = new DefaultModeDetector();

        // Act & Assert - should not throw
        await Assert.That(() => detector.InUnitTestRunner()).ThrowsNothing();
    }

    /// <summary>Test that DefaultModeDetector returns consistent results.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DefaultModeDetectorReturnsConsistentResults()
    {
        // Arrange
        var detector = new DefaultModeDetector();

        // Act
        var result1 = detector.InUnitTestRunner();
        var result2 = detector.InUnitTestRunner();
        var result3 = detector.InUnitTestRunner();

        // Assert - Should return consistent results
        using (Assert.Multiple())
        {
            await Assert.That(result2).IsEqualTo(result1);
            await Assert.That(result3).IsEqualTo(result2);
        }
    }

#if NET8_0_OR_GREATER
    /// <summary>
    /// Verifies that DefaultModeDetector correctly detects when running in a unit test runner
    /// by evaluating the explicit DOTNET_RUNNING_IN_TEST environment variable with commonly
    /// used true-value representations; non-affirmative values are not an explicit signal but detection still succeeds through the runner scan.
    /// </summary>
    /// <param name="value">The value to set for the DOTNET_RUNNING_IN_TEST environment variable to test detection logic.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Arguments("1")]
    [Arguments("true")]
    [Arguments("TRUE")]
    [Arguments("yes")]
    [Arguments("YES")]
    [Arguments("0")]
    [Arguments("no")]
    [Arguments("false")]
    public async Task DefaultModeDetectorExplicitEnvVarValuesDetectViaRunner(string value)
    {
        // Arrange
        var detector = new DefaultModeDetector();
        var oldEnv = Environment.GetEnvironmentVariable(DotnetRunningInTest);
        var oldAppCtx = AppContext.GetData(DotnetRunningInTest);

        try
        {
            // Prefer explicit env var; clear AppContext override to exercise env path.
            Environment.SetEnvironmentVariable(DotnetRunningInTest, value);
            AppContext.SetData(DotnetRunningInTest, null);

            // Act
            var result = detector.InUnitTestRunner();

            // Assert
            using (Assert.Multiple())
            {
                await Assert.That(result.HasValue).IsTrue();
                await Assert.That(RequiredValue.Of(result)).IsTrue();
            }
        }
        finally
        {
            // Restore prior state
            Environment.SetEnvironmentVariable(DotnetRunningInTest, oldEnv);
            AppContext.SetData(DotnetRunningInTest, oldAppCtx);
        }
    }
#endif

#if NET8_0_OR_GREATER
    /// <summary>Verifies explicit AppContext-based detection using DOTNET_RUNNING_IN_TEST data.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DefaultModeDetectorAppContextDotnetRunningInTestReturnsTrue()
    {
        // Arrange
        var detector = new DefaultModeDetector();
        var oldEnv = Environment.GetEnvironmentVariable(DotnetRunningInTest);
        var oldAppCtx = AppContext.GetData(DotnetRunningInTest);

        try
        {
            // Clear env var and set AppContext data
            Environment.SetEnvironmentVariable(DotnetRunningInTest, null);
            AppContext.SetData(DotnetRunningInTest, "true");

            // Act
            var result = detector.InUnitTestRunner();

            // Assert
            using (Assert.Multiple())
            {
                await Assert.That(result.HasValue).IsTrue();
                await Assert.That(RequiredValue.Of(result)).IsTrue();
            }
        }
        finally
        {
            Environment.SetEnvironmentVariable(DotnetRunningInTest, oldEnv);
            AppContext.SetData(DotnetRunningInTest, oldAppCtx);
        }
    }
#endif

#if NET8_0_OR_GREATER
    /// <summary>Verifies detection via exact test runner environment variables.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DefaultModeDetectorExactEnvVarNUnitTestReturnsTrue()
    {
        // Arrange
        var detector = new DefaultModeDetector();
        var oldDotnetEnv = Environment.GetEnvironmentVariable(DotnetRunningInTest);
        var oldAppCtx = AppContext.GetData(DotnetRunningInTest);
        var oldNUnitEnv = Environment.GetEnvironmentVariable(NUnitTest);

        try
        {
            // Clear explicit signals to exercise runner env signal path and set NUNIT_TEST.
            Environment.SetEnvironmentVariable(DotnetRunningInTest, null);
            AppContext.SetData(DotnetRunningInTest, null);
            Environment.SetEnvironmentVariable(NUnitTest, "1");

            // Act
            var result = detector.InUnitTestRunner();

            // Assert
            using (Assert.Multiple())
            {
                await Assert.That(result.HasValue).IsTrue();
                await Assert.That(RequiredValue.Of(result)).IsTrue();
            }
        }
        finally
        {
            Environment.SetEnvironmentVariable(DotnetRunningInTest, oldDotnetEnv);
            AppContext.SetData(DotnetRunningInTest, oldAppCtx);
            Environment.SetEnvironmentVariable(NUnitTest, oldNUnitEnv);
        }
    }
#endif

#if NET8_0_OR_GREATER
    /// <summary>Verifies detection via environment variable prefix signals (e.g., VSTEST_*, XUNIT_*).</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DefaultModeDetectorEnvPrefixVSTESTReturnsTrue()
    {
        // Arrange
        var detector = new DefaultModeDetector();
        var oldDotnetEnv = Environment.GetEnvironmentVariable(DotnetRunningInTest);
        var oldAppCtx = AppContext.GetData(DotnetRunningInTest);
        const string customVarName = "VSTEST_MY_CUSTOM_FLAG";
        var oldCustom = Environment.GetEnvironmentVariable(customVarName);

        try
        {
            // Clear explicit signals and set a prefixed env var.
            Environment.SetEnvironmentVariable(DotnetRunningInTest, null);
            AppContext.SetData(DotnetRunningInTest, null);
            Environment.SetEnvironmentVariable(customVarName, "1");

            // Act
            var result = detector.InUnitTestRunner();

            // Assert
            using (Assert.Multiple())
            {
                await Assert.That(result.HasValue).IsTrue();
                await Assert.That(RequiredValue.Of(result)).IsTrue();
            }
        }
        finally
        {
            Environment.SetEnvironmentVariable(DotnetRunningInTest, oldDotnetEnv);
            AppContext.SetData(DotnetRunningInTest, oldAppCtx);
            Environment.SetEnvironmentVariable(customVarName, oldCustom);
        }
    }
#endif

    /// <summary>
    /// Verifies that DefaultModeDetector can detect Microsoft Testing Platform (MTP) via assembly scan.
    /// This test ensures MTP is recognized as a unit test framework.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DefaultModeDetectorDetectsMicrosoftTestingPlatform()
    {
        // Arrange
        var detector = new DefaultModeDetector();

        // Act
        var result = detector.InUnitTestRunner();

        // Determine if Microsoft.Testing.Platform is actually loaded.
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();
        var hasMTPAssembly = false;
        foreach (var assembly in assemblies)
        {
            var fullName = assembly.FullName;
            if (string.IsNullOrEmpty(fullName) || !fullName.Contains("Microsoft.Testing.Platform", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            hasMTPAssembly = true;
            break;
        }

        // Assert - When running under Microsoft Testing Platform, should return true
        // Only enforce this when the Microsoft.Testing.Platform assembly is actually loaded.
        using (Assert.Multiple())
        {
            if (hasMTPAssembly)
            {
                await Assert.That(result.HasValue).IsTrue();
                await Assert.That(RequiredValue.Of(result)).IsTrue();
            }
        }
    }

    /// <summary>
    /// Verifies that the Microsoft.Testing.Platform assembly marker is recognized.
    /// This is a sanity check that the constant is correctly added to the markers array.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DefaultModeDetectorIncludesMTPAssemblyMarker()
    {
        // Arrange & Act
        // Check if any loaded assemblies contain Microsoft.Testing.Platform
        var assemblies = AppDomain.CurrentDomain.GetAssemblies();
        var hasMTPAssembly = Array.Exists(
            assemblies,
            static a => a.FullName?.Contains("Microsoft.Testing.Platform", StringComparison.OrdinalIgnoreCase) == true);

        var detector = new DefaultModeDetector();
        var result = detector.InUnitTestRunner();

        // Assert
        using (Assert.Multiple())
        {
            if (hasMTPAssembly)
            {
                await Assert.That(result).IsTrue();
            }

            // Ensure this test only passes if the MTP assembly is present or another test framework is detected
            await Assert.That(hasMTPAssembly || result == true).IsTrue();
        }
    }

    /// <summary>
    /// Verifies the marker matching helper across null, empty, matching, and non-matching names,
    /// including case-insensitive comparison.
    /// </summary>
    /// <param name="name">The candidate name to test.</param>
    /// <param name="expected">The expected match result.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Arguments(null, false)]
    [Arguments("", false)]
    [Arguments("just-an-ordinary-app", false)]
    [Arguments("MyTestHostRunner", true)]
    [Arguments("some/path/to/VSTEST.console", true)]
    public async Task NameContainsAnyMarkerMatchesExpected(string? name, bool expected)
    {
        var markers = new[] { "testhost", "vstest" };

        var actual = DefaultModeDetector.NameContainsAnyMarker(name, markers, StringComparison.OrdinalIgnoreCase);

        await Assert.That(actual).IsEqualTo(expected);
    }
}
