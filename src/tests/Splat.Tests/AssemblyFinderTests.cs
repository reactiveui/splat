// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Common.Test;

namespace Splat.Tests;

/// <summary>Tests for the assembly finder helpers.</summary>
public partial class AssemblyFinderTests
{
    /// <summary>Test that AttemptToLoadType returns default for non-existent type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AttemptToLoadTypeReturnsDefaultForNonExistentType()
    {
        // Act
        var result = AssemblyFinder.AttemptToLoadType<string>("NonExistent.Type");

        // Assert
        await Assert.That(result).IsNull();
    }

    /// <summary>Test that AttemptToLoadType returns default for invalid type name.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AttemptToLoadTypeReturnsDefaultForInvalidTypeName()
    {
        // Act
        var result = AssemblyFinder.AttemptToLoadType<object>("Invalid..Type..Name");

        // Assert
        await Assert.That(result).IsNull();
    }

    /// <summary>Test that AttemptToLoadType works with well-known types.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AttemptToLoadTypeWorksWithWellKnownTypes()
    {
        // Act - Try to load a well-known system type
        var result = AssemblyFinder.AttemptToLoadType<object>("System.String");

        // Assert - Should return default for reference types when type can't be instantiated with parameterless constructor
        await Assert.That(result).IsNull();
    }

    /// <summary>Test that AttemptToLoadType returns default for value types when type doesn't exist.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AttemptToLoadTypeReturnsDefaultForValueTypes()
    {
        // Act
        var result = AssemblyFinder.AttemptToLoadType<int>("NonExistent.ValueType");

        // Assert
        await Assert.That(result).IsEqualTo(0); // Default for int
    }

    /// <summary>Test that AttemptToLoadType handles empty string gracefully.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AttemptToLoadTypeHandlesEmptyString()
    {
        // Act
        var result = AssemblyFinder.AttemptToLoadType<string>(string.Empty);

        // Assert
        await Assert.That(result).IsNull();
    }

    /// <summary>Test that AttemptToLoadType handles null string gracefully.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AttemptToLoadTypeHandlesNull()
    {
        // Act
        var result = AssemblyFinder.AttemptToLoadType<string>(NullArgument.Of<string>(null));

        // Assert
        await Assert.That(result).IsNull();
    }

    /// <summary>Test that AttemptToLoadType instantiates a type that exists in the same assembly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AttemptToLoadTypeInstantiatesExistingType()
    {
        // Act - DefaultModeDetector lives in the same assembly as AssemblyFinder and has a public parameterless constructor.
        var result = AssemblyFinder.AttemptToLoadType<DefaultModeDetector>("Splat.DefaultModeDetector");

        // Assert
        await Assert.That(result).IsNotNull();
        await Assert.That(result).IsTypeOf<DefaultModeDetector>();
    }
}
