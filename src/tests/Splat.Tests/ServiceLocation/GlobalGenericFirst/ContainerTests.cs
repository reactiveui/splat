// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Common.Test;

namespace Splat.Tests.ServiceLocation.GenericFirst;

/// <summary>Tests for the Container&lt;T&gt; class.</summary>
[NotInParallel] // Container<T> is static, tests must run sequentially
public partial class ContainerTests
{
    /// <summary>Contract name used for the first registration in these tests.</summary>
    private const string First = "first";

    /// <summary>Contract name used for the second registration in these tests.</summary>
    private const string Second = "second";

    /// <summary>Contract name used for the third registration in these tests.</summary>
    private const string Third = "third";

    /// <summary>The expected registration count when two items are present.</summary>
    private const int TwoItems = 2;

    /// <summary>The expected registration count when three items are present.</summary>
    private const int ThreeItems = 3;

    /// <summary>A sample value registered in the container during these tests.</summary>
    private const int SampleValue = 42;

    /// <summary>The value of the first item used in these tests.</summary>
    private const int FirstValue = 1;

    /// <summary>The value of the second item used in these tests.</summary>
    private const int SecondValue = 2;

    /// <summary>The value of the third item used in these tests.</summary>
    private const int ThirdValue = 3;

    /// <summary>Zero-based index of the second item.</summary>
    private const int SecondIndex = 1;

    /// <summary>Zero-based index of the third item.</summary>
    private const int ThirdIndex = 2;

    /// <summary>Clears the container state before each test.</summary>
    [Before(Test)]
    [After(Test)]
    public void ResetContainers()
    {
        Container<string>.Clear();
        Container<int>.Clear();
        Container<int?>.Clear();
        Container<TestService>.Clear();
    }

    /// <summary>Tests that has registrations when empty returns false.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task HasRegistrationsWhenEmptyReturnsFalse() =>
        await Assert.That(Container<string>.HasRegistrations).IsFalse(); // Act & Assert

    /// <summary>Tests that has registrations after adding returns true.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task HasRegistrationsAfterAddingReturnsTrue()
    {
        // Act
        Container<string>.Add("test");

        // Assert
        await Assert.That(Container<string>.HasRegistrations).IsTrue();
    }

    /// <summary>Tests that add with instance stores instance.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AddWithInstanceStoresInstance()
    {
        // Arrange
        const string instance = "test value";

        // Act
        Container<string>.Add(instance);
        var success = Container<string>.TryGet(out var result);

        // Assert
        await Assert.That(success).IsTrue();
        await Assert.That(result).IsEqualTo(instance);
    }

    /// <summary>Tests that add with factory stores factory.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AddWithFactoryStoresFactory()
    {
        // Arrange
        const int expectedValue = 42;
        Func<int?> factory = static () => expectedValue;

        // Act
        Container<int?>.Add(factory);
        var success = Container<int?>.TryGet(out var result);

        // Assert
        await Assert.That(success).IsTrue();
        await Assert.That(result).IsEqualTo(expectedValue);
    }

    /// <summary>Tests that add multiple instances returns latest.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AddMultipleInstancesReturnsLatest()
    {
        // Act
        Container<string>.Add(First);
        Container<string>.Add(Second);
        Container<string>.Add(Third);

        var success = Container<string>.TryGet(out var result);

        // Assert
        await Assert.That(success).IsTrue();
        await Assert.That(result).IsEqualTo(Third);
    }

    /// <summary>Tests that try get when empty returns false.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TryGetWhenEmptyReturnsFalse()
    {
        // Act
        var success = Container<string>.TryGet(out var result);

        // Assert
        await Assert.That(success).IsFalse();
        await Assert.That(result).IsNull();
    }

    /// <summary>Tests that try get with factory returning null returns false.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TryGetWithFactoryReturningNullReturnsFalse()
    {
        // Arrange
        Container<string?>.Add(static () => null);

        // Act
        var success = Container<string?>.TryGet(out var result);

        // Assert
        await Assert.That(success).IsFalse();
        await Assert.That(result).IsNull();
    }

    /// <summary>Tests that try get invokes factory each time.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TryGetInvokesFactoryEachTime()
    {
        // Arrange
        var invocationCount = 0;
        Container<int>.Add(() =>
        {
            invocationCount++;
            return invocationCount;
        });

        // Act
        _ = Container<int>.TryGet(out var result1);
        _ = Container<int>.TryGet(out var result2);

        // Assert
        await Assert.That(invocationCount).IsEqualTo(TwoItems);
        await Assert.That(result1).IsEqualTo(FirstValue);
        await Assert.That(result2).IsEqualTo(SecondValue);
    }

    /// <summary>Tests that get all when empty returns empty array.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetAllWhenEmptyReturnsEmptyArray()
    {
        // Act
        var result = Container<string>.GetAll();

        // Assert
        await Assert.That(result).IsNotNull();
        await Assert.That(result.Length).IsEqualTo(0);
    }

    /// <summary>Tests that get all with multiple registrations returns all values.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetAllWithMultipleRegistrationsReturnsAllValues()
    {
        // Arrange
        Container<string>.Add(First);
        Container<string>.Add(Second);
        Container<string>.Add(Third);

        // Act
        var result = Container<string>.GetAll();

        // Assert
        await Assert.That(result.Length).IsEqualTo(ThreeItems);
        await Assert.That(result[0]).IsEqualTo(First);
        await Assert.That(result[SecondIndex]).IsEqualTo(Second);
        await Assert.That(result[ThirdIndex]).IsEqualTo(Third);
    }

    /// <summary>Tests that get all with factories invokes all factories.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetAllWithFactoriesInvokesAllFactories()
    {
        // Arrange
        var invocationCount = 0;
        Container<int>.Add(() =>
        {
            invocationCount++;
            return FirstValue;
        });
        Container<int>.Add(() =>
        {
            invocationCount++;
            return SecondValue;
        });
        Container<int>.Add(() =>
        {
            invocationCount++;
            return ThirdValue;
        });

        // Act
        var result = Container<int>.GetAll();

        // Assert
        await Assert.That(invocationCount).IsEqualTo(ThreeItems);
        await Assert.That(result.Length).IsEqualTo(ThreeItems);
        await Assert.That(result[0]).IsEqualTo(FirstValue);
        await Assert.That(result[SecondIndex]).IsEqualTo(SecondValue);
        await Assert.That(result[ThirdIndex]).IsEqualTo(ThirdValue);
    }

    /// <summary>Tests that get all with mixed registrations returns all values.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetAllWithMixedRegistrationsReturnsAllValues()
    {
        // Arrange
        Container<string>.Add("instance");
        Container<string>.Add(static () => "factory");
        Container<string>.Add("another instance");

        // Act
        var result = Container<string>.GetAll();

        // Assert
        await Assert.That(result.Length).IsEqualTo(ThreeItems);
        await Assert.That(result[0]).IsEqualTo("instance");
        await Assert.That(result[SecondIndex]).IsEqualTo("factory");
        await Assert.That(result[ThirdIndex]).IsEqualTo("another instance");
    }

    /// <summary>Tests that remove current when empty does not throw.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RemoveCurrentWhenEmptyDoesNotThrow()
    {
        // Act & Assert - should not throw
        Container<string>.RemoveCurrent();
        await Assert.That(Container<string>.HasRegistrations).IsFalse();
    }

    /// <summary>Tests that remove current with single item clears container.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RemoveCurrentWithSingleItemClearsContainer()
    {
        // Arrange
        Container<string>.Add("test");

        // Act
        Container<string>.RemoveCurrent();

        // Assert
        await Assert.That(Container<string>.HasRegistrations).IsFalse();
        var success = Container<string>.TryGet(out _);
        await Assert.That(success).IsFalse();
    }

    /// <summary>Tests that remove current with multiple items removes latest.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RemoveCurrentWithMultipleItemsRemovesLatest()
    {
        // Arrange
        Container<string>.Add(First);
        Container<string>.Add(Second);
        Container<string>.Add(Third);

        // Act
        Container<string>.RemoveCurrent();
        var success = Container<string>.TryGet(out var result);

        // Assert
        await Assert.That(success).IsTrue();
        await Assert.That(result).IsEqualTo(Second);
    }

    /// <summary>Tests that remove current multiple removes in reverse order.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RemoveCurrentMultipleRemovesInReverseOrder()
    {
        // Arrange
        Container<int>.Add(FirstValue);
        Container<int>.Add(SecondValue);
        Container<int>.Add(ThirdValue);

        // Act & Assert
        Container<int>.RemoveCurrent();
        _ = Container<int>.TryGet(out var result1);
        await Assert.That(result1).IsEqualTo(SecondValue);

        Container<int>.RemoveCurrent();
        _ = Container<int>.TryGet(out var result2);
        await Assert.That(result2).IsEqualTo(FirstValue);

        Container<int>.RemoveCurrent();
        var success = Container<int>.TryGet(out _);
        await Assert.That(success).IsFalse();
    }

    /// <summary>Tests that clear removes all registrations.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ClearRemovesAllRegistrations()
    {
        // Arrange
        Container<string>.Add(First);
        Container<string>.Add(Second);
        Container<string>.Add(Third);

        // Act
        Container<string>.Clear();

        // Assert
        await Assert.That(Container<string>.HasRegistrations).IsFalse();
        var result = Container<string>.GetAll();
        await Assert.That(result.Length).IsEqualTo(0);
    }

    /// <summary>Tests that clear when empty does not throw.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ClearWhenEmptyDoesNotThrow()
    {
        // Act & Assert - should not throw
        Container<string>.Clear();
        await Assert.That(Container<string>.HasRegistrations).IsFalse();
    }

    /// <summary>Tests that container with complex type works correctly.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ContainerWithComplexTypeWorksCorrectly()
    {
        // Arrange
        var service = new TestService { Id = 1, Name = "Test" };

        // Act
        Container<TestService>.Add(service);
        var success = Container<TestService>.TryGet(out var result);

        // Assert
        await Assert.That(success).IsTrue();
        await Assert.That(result).IsEqualTo(service);
        await Assert.That(RequiredValue.Of(result).Id).IsEqualTo(1);
        await Assert.That(result.Name).IsEqualTo("Test");
    }

    /// <summary>Tests that container thread safety concurrent adds.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ContainerThreadSafetyConcurrentAdds()
    {
        // Arrange
        var tasks = new List<Task>();
        const int itemCount = 100;

        // Act - add items concurrently
        for (int i = 0; i < itemCount; i++)
        {
            var value = i;
            tasks.Add(Task.Run(() => Container<int>.Add(value)));
        }

        await Task.WhenAll(tasks);

        // Assert
        var result = Container<int>.GetAll();
        await Assert.That(result.Length).IsEqualTo(itemCount);
        await Assert.That(Container<int>.HasRegistrations).IsTrue();
    }

    /// <summary>Tests that container different types are isolated.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ContainerDifferentTypesAreIsolated()
    {
        // Arrange & Act
        Container<string>.Add("string value");
        Container<int>.Add(SampleValue);

        // Assert
        _ = Container<string>.TryGet(out var stringResult);
        _ = Container<int>.TryGet(out var intResult);

        await Assert.That(stringResult).IsEqualTo("string value");
        await Assert.That(intResult).IsEqualTo(SampleValue);
    }

    /// <summary>Tests that add large number of items maintains performance.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AddLargeNumberOfItemsMaintainsPerformance()
    {
        // Arrange
        const int itemCount = 1000;

        // Act
        for (int i = 0; i < itemCount; i++)
        {
            Container<int>.Add(i);
        }

        var result = Container<int>.GetAll();

        // Assert
        await Assert.That(result.Length).IsEqualTo(itemCount);
        await Assert.That(result[0]).IsEqualTo(0);
        await Assert.That(result[itemCount - 1]).IsEqualTo(itemCount - 1);
    }

    /// <summary>A simple service type used for testing the container.</summary>
    private sealed class TestService
    {
        /// <summary>Gets or sets the identifier.</summary>
        public int Id { get; set; }

        /// <summary>Gets or sets the name.</summary>
        public string? Name { get; set; }
    }
}
