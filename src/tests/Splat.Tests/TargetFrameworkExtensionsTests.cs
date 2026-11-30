// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Reflection;
using System.Reflection.Emit;

namespace Splat.Tests;

/// <summary>Tests for <see cref="TargetFrameworkExtensions"/>.</summary>
public class TargetFrameworkExtensionsTests
{
    /// <summary>Gets the test source data for Framework names.</summary>
    public static IEnumerable<(string FrameworkName, string Expected)> FrameworkNamesTestSource { get; } = new[]
    {
        (".NETCoreApp,Version=v11.0", "net11.0"),
        (".NETCoreApp,Version=v10.0", "net10.0"),
        (".NETCoreApp,Version=v9.0", "net9.0"),
        (".NETCoreApp,Version=v8.0", "net8.0"),
        (".NETCoreApp,Version=v7.0", "net7.0"),
        (".NETCoreApp,Version=v6.0", "net6.0"),
        (".NETCoreApp,Version=v5.0", "net5.0"),
        (".NETCoreApp,Version=v3.1", "netcoreapp3.1"),
        (".NETCoreApp,Version=v3.0", "netcoreapp3.0"),
        (".NETCoreApp,Version=v2.2", "netcoreapp2.2"),
        (".NETCoreApp,Version=v2.1", "netcoreapp2.1"),
        (".NETCoreApp,Version=v2.0", "netcoreapp2.0"),
        (".NETCoreApp,Version=v1.1", "netcoreapp1.1"),
        (".NETCoreApp,Version=v1.0", "netcoreapp1.0"),
        (".NETStandard,Version=v2.1", "netstandard2.1"),
        (".NETStandard,Version=v2.0", "netstandard2.0"),
        (".NETStandard,Version=v1.6", "netstandard1.6"),
        (".NETStandard,Version=v1.5", "netstandard1.5"),
        (".NETStandard,Version=v1.4", "netstandard1.4"),
        (".NETStandard,Version=v1.3", "netstandard1.3"),
        (".NETStandard,Version=v1.2", "netstandard1.2"),
        (".NETStandard,Version=v1.1", "netstandard1.1"),
        (".NETStandard,Version=v1.0", "netstandard1.0"),
        (".NETFramework,Version=v4.8.1", "net481"),
        (".NETFramework,Version=v4.8", "net48"),
        (".NETFramework,Version=v4.7.2", "net472"),
        (".NETFramework,Version=v4.7.1", "net471"),
        (".NETFramework,Version=v4.7", "net47"),
        (".NETFramework,Version=v4.6.2", "net462"),
        (".NETFramework,Version=v4.6.1", "net461"),
        (".NETFramework,Version=v4.6", "net46"),
        (".NETFramework,Version=v4.5.2", "net452"),
        (".NETFramework,Version=v4.5.1", "net451"),
        (".NETFramework,Version=v4.5", "net45"),
        (".NETFramework,Version=v4.0.3", "net403"),
        (".NETFramework,Version=v4.0", "net40"),
        (".NETFramework,Version=v3.5", "net35"),
        (".NETFramework,Version=v2.0", "net20"),
        (".NETFramework,Version=v1.1", "net11"),
    };

    /// <summary>Checks to ensure the framework name is returned.</summary>
    /// <param name="frameworkName">The framework name.</param>
    /// <param name="expected">The expected result.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodDataSource(nameof(FrameworkNamesTestSource))]
    public async Task ReturnsName(string frameworkName, string expected)
    {
        var actual = TargetFrameworkExtensions.GetTargetFrameworkName(frameworkName);
        await Assert.That(actual).IsEqualTo(expected);
    }

    /// <summary>Verifies that an unrecognized framework moniker maps to null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetTargetFrameworkNameUnknownFrameworkReturnsNull()
    {
        var actual = TargetFrameworkExtensions.GetTargetFrameworkName(".NETUnknown,Version=v99.0");
        await Assert.That(actual).IsNull();
    }

    /// <summary>Verifies that a null framework moniker maps to null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetTargetFrameworkNameNullFrameworkReturnsNull()
    {
        var actual = TargetFrameworkExtensions.GetTargetFrameworkName((string?)null);
        await Assert.That(actual).IsNull();
    }

    /// <summary>Verifies an assembly without a target framework attribute maps to null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetTargetFrameworkNameForAssemblyWithoutAttributeReturnsNull()
    {
        AssemblyName name = new(nameof(GetTargetFrameworkNameForAssemblyWithoutAttributeReturnsNull));
        var assembly = AssemblyBuilder.DefineDynamicAssembly(name, AssemblyBuilderAccess.Run);

        await Assert.That(assembly.GetTargetFrameworkName()).IsNull();
    }

    /// <summary>Verifies the assembly extension member resolves the running assembly's short target framework moniker.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetTargetFrameworkNameForCurrentAssemblyReturnsExpectedShortName()
    {
#if NET8_0
        const string expected = "net8.0";
#elif NET9_0
        const string expected = "net9.0";
#elif NET10_0
        const string expected = "net10.0";
#elif NET11_0
        const string expected = "net11.0";
#else
#error Unhandled target framework; add its short name to the moniker map and to this test.
#endif

        var actual = typeof(TargetFrameworkExtensions).Assembly.GetTargetFrameworkName();

        await Assert.That(actual).IsEqualTo(expected);
    }
}
