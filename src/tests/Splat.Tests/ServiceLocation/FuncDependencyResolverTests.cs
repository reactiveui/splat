// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using Splat.Common.Test;

namespace Splat.Tests.ServiceLocation;

/// <summary>Tests for the <see cref="FuncDependencyResolver"/> class.</summary>
[NotInParallel]
[InheritsTests]
public class FuncDependencyResolverTests : BaseDependencyResolverTests<FuncDependencyResolver>
{
    /// <summary>Contract name used for the first registration in these tests.</summary>
    private const string First = "first";

    /// <summary>Contract name used for the second registration in these tests.</summary>
    private const string Second = "second";

    /// <summary>Contract name used for the third registration in these tests.</summary>
    private const string Third = "third";

    /// <summary>Contract name used when registering against a custom contract.</summary>
    private const string MyContract = "mycontract";

    /// <summary>The number of services expected after registering three factories.</summary>
    private const int ExpectedServiceCount = 3;

    /// <summary>Zero-based index of the third item.</summary>
    private const int ThirdIndex = 2;

    /// <summary>The value produced by a <see cref="NullServiceType"/>-wrapped registration once unwrapped.</summary>
    private const string UnwrappedValue = "unwrapped";

    /// <summary>A plain, non-wrapped service value.</summary>
    private const string PlainValue = "plain";

    /// <summary>The number of services yielded by the mixed wrapped/plain sequence.</summary>
    private const int MixedServiceCount = 2;

    /// <summary>Marker interface used by the tests.</summary>
    private interface ITestInterface
    {
        /// <summary>Gets the name.</summary>
        string Name { get; }
    }

    /// <summary>Verifies that the constructor accepts only the minimal required parameters.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorShouldAcceptMinimalParameters()
    {
        // Arrange & Act
        var resolver = new FuncDependencyResolver(static (_, _) => []);

        // Assert
        await Assert.That(resolver).IsNotNull();
    }

    /// <summary>Verifies that the constructor accepts all optional delegates and the disposable.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorShouldAcceptAllParameters()
    {
        // Arrange
        var disposable = new TestDisposable();

        // Act
        var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            register: static (_, _, _) => { },
            unregisterCurrent: static (_, _) => { },
            unregisterAll: static (_, _) => { },
            toDispose: disposable);

        // Assert
        await Assert.That(resolver).IsNotNull();
        await Assert.That(disposable.IsDisposed).IsFalse();

        resolver.Dispose();
        await Assert.That(disposable.IsDisposed).IsTrue();
    }

    /// <summary>Verifies that GetService returns the last service when multiple are registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceShouldReturnLastServiceWhenMultipleRegistered()
    {
        // Arrange
        var services = new List<object> { First, Second, Third };
        using var resolver = new FuncDependencyResolver((_, _) => services);

        // Act
        var result = resolver.GetService<object>();

        // Assert
        await Assert.That(result).IsEqualTo(Third);
    }

    /// <summary>Verifies that GetService returns null when no services are registered.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceShouldReturnNullWhenNoServicesRegistered()
    {
        // Arrange
        using var resolver = new FuncDependencyResolver(static (_, _) => []);

        // Act
        var result = resolver.GetService<string>();

        // Assert
        await Assert.That(result).IsNull();
    }

    /// <summary>Verifies that GetService with a contract returns the last matching service.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceWithContractShouldReturnLastService()
    {
        // Arrange
        var services = new List<object> { First, Second };
        using var resolver = new FuncDependencyResolver((_, contract) =>
            contract == "test" ? services : []);

        // Act
        var result = resolver.GetService<object>("test");

        // Assert
        await Assert.That(result).IsEqualTo(Second);
    }

    /// <summary>Verifies that GetServices returns an empty list when the delegate returns null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesShouldReturnEmptyListWhenGetAllServicesReturnsNull()
    {
        // Arrange
        using var resolver = new FuncDependencyResolver(static (_, _) => NullArgument.Of<IEnumerable<object>>(null));

        // Act
        var result = resolver.GetServices<string>().ToList();

        // Assert
        await Assert.That(result).IsEmpty();
    }

    /// <summary>Verifies that GetServices returns all registered services.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesShouldReturnAllServices()
    {
        // Arrange
        var services = new List<object> { First, Second, Third };
        using var resolver = new FuncDependencyResolver((_, _) => services);

        // Act
        var result = resolver.GetServices<string>().ToList();

        // Assert
        await Assert.That(result.Count).IsEqualTo(ExpectedServiceCount);
        await Assert.That(result[0]).IsEqualTo(First);
        await Assert.That(result[1]).IsEqualTo(Second);
        await Assert.That(result[ThirdIndex]).IsEqualTo(Third);
    }

    /// <summary>Verifies that GetServices passes the contract through to the delegate.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesWithContractShouldPassContractToGetAllServices()
    {
        // Arrange
        string? capturedContract = null;
        using var resolver = new FuncDependencyResolver((_, contract) =>
        {
            capturedContract = contract;
            return [];
        });

        // Act
        _ = resolver.GetServices<string>(MyContract).ToList();

        // Assert
        await Assert.That(capturedContract).IsEqualTo(MyContract);
    }

    /// <summary>Verifies that GetServices substitutes the null service type when none is supplied.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesWithNullServiceTypeShouldUseNullServiceType()
    {
        // Arrange
        Type? capturedType = null;
        using var resolver = new FuncDependencyResolver((type, _) =>
        {
            capturedType = type;
            return [];
        });

        // Act
        _ = resolver.GetServices(serviceType: null).ToList();

        // Assert
        await Assert.That(capturedType).IsEqualTo(NullServiceType.CachedType);
    }

    /// <summary>Verifies that HasRegistration returns true when the delegate returns a non-null result.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task HasRegistrationShouldReturnTrueWhenGetAllServicesReturnsNonNull()
    {
        // Arrange
        using var resolver = new FuncDependencyResolver(static (_, _) => []);

        // Act
        var result = resolver.HasRegistration<string>();

        // Assert
        await Assert.That(result).IsTrue();
    }

    /// <summary>Verifies that HasRegistration returns false when the delegate returns null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task HasRegistrationShouldReturnFalseWhenGetAllServicesReturnsNull()
    {
        // Arrange
        using var resolver = new FuncDependencyResolver(static (_, _) => NullArgument.Of<IEnumerable<object>>(null));

        // Act
        var result = resolver.HasRegistration<string>();

        // Assert
        await Assert.That(result).IsFalse();
    }

    /// <summary>Verifies that HasRegistration passes the contract through to the delegate.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task HasRegistrationWithContractShouldPassContractToGetAllServices()
    {
        // Arrange
        string? capturedContract = null;
        using var resolver = new FuncDependencyResolver((_, contract) =>
        {
            capturedContract = contract;
            return [];
        });

        // Act
        _ = resolver.HasRegistration<string>(MyContract);

        // Assert
        await Assert.That(capturedContract).IsEqualTo(MyContract);
    }

    /// <summary>Verifies that Register throws NotSupportedException when no register delegate is provided.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterShouldThrowNotSupportedExceptionWhenRegisterDelegateIsNull()
    {
        // Arrange
        var resolver = new FuncDependencyResolver(static (_, _) => []);

        // Act & Assert
        await Assert.That(() => resolver.Register(static () => "test", typeof(string)))
            .Throws<NotSupportedException>()
            .WithMessageContaining("Register is not supported", StringComparison.Ordinal);
    }

    /// <summary>Verifies that Register invokes the register delegate with the expected arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterShouldCallRegisterDelegateWhenProvided()
    {
        // Arrange
        Func<object?>? capturedFactory = null;
        Type? capturedType = null;
        string? capturedContract = null;

        using var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            register: (factory, type, contract) =>
            {
                capturedFactory = factory;
                capturedType = type;
                capturedContract = contract;
            });

        // Act
        resolver.Register(static () => "test", typeof(string));

        // Assert
        await Assert.That(RequiredValue.Of(capturedFactory)).IsNotNull();
        await Assert.That(capturedType).IsEqualTo(typeof(string));
        await Assert.That(capturedContract).IsEqualTo(string.Empty);
    }

    /// <summary>Verifies that Register passes the contract through to the register delegate.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterWithContractShouldPassContractToDelegate()
    {
        // Arrange
        string? capturedContract = null;

        using var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            register: (_, _, contract) => capturedContract = contract);

        // Act
        resolver.Register(static () => "test", typeof(string), MyContract);

        // Assert
        await Assert.That(capturedContract).IsEqualTo(MyContract);
    }

    /// <summary>Verifies that Register wraps a null service type in the null service type.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterWithNullServiceTypeShouldWrapInNullServiceType()
    {
        // Arrange
        object? capturedValue = null;

        using var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            register: (factory, _, _) => capturedValue = factory());

        // Act
        resolver.Register(static () => "test", serviceType: null);

        // Assert
        await Assert.That(capturedValue).IsNotNull();
        await Assert.That(capturedValue).IsTypeOf<NullServiceType>();
    }

    /// <summary>Verifies that the generic Register throws when the factory is null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterGenericShouldThrowArgumentNullExceptionWhenFactoryIsNull()
    {
        // Arrange
        var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            register: static (_, _, _) => { });

        // Act & Assert
        await Assert.That(() => resolver.Register(NullArgument.Of<Func<string?>>(null)))
            .Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that RegisterConstant registers the supplied value.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterConstantShouldRegisterValue()
    {
        // Arrange
        object? capturedValue = null;

        using var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            register: (factory, _, _) => capturedValue = factory());

        var testValue = new TestClass();

        // Act
        resolver.RegisterConstant(testValue);

        // Assert
        await Assert.That(ReferenceEquals(capturedValue, testValue)).IsTrue();
    }

    /// <summary>Verifies that RegisterLazySingleton throws when the factory is null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterLazySingletonShouldThrowArgumentNullExceptionWhenFactoryIsNull()
    {
        // Arrange
        var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            register: static (_, _, _) => { });

        // Act & Assert
        await Assert.That(() => resolver.RegisterLazySingleton(NullArgument.Of<Func<TestClass?>>(null)))
            .Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that RegisterLazySingleton registers a factory that produces a single instance.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterLazySingletonShouldRegisterLazyValue()
    {
        // Arrange
        var callCount = 0;
        Func<object?>? capturedFactory = null;

        using var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => NullArgument.Of<IEnumerable<object>>(null), // Return null to avoid triggering factories during registration callbacks
            register: (factory, _, _) => capturedFactory = factory);

        // Act
        resolver.RegisterLazySingleton<TestClass>(() =>
        {
            callCount++;
            return new();
        });

        // Assert - factory should be captured
        await Assert.That(RequiredValue.Of(capturedFactory)).IsNotNull();

        // Call the factory twice to verify lazy singleton behavior
        var value1 = capturedFactory();
        var value2 = capturedFactory();

        // Should only create once (lazy singleton)
        await Assert.That(callCount).IsEqualTo(1);
        await Assert.That(ReferenceEquals(value1, value2)).IsTrue();
    }

    /// <summary>Verifies that UnregisterCurrent throws NotSupportedException when no delegate is provided.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UnregisterCurrentShouldThrowNotSupportedExceptionWhenDelegateIsNull()
    {
        // Arrange
        var resolver = new FuncDependencyResolver(static (_, _) => []);

        // Act & Assert
        await Assert.That(() => resolver.UnregisterCurrent<string>())
            .Throws<NotSupportedException>()
            .WithMessageContaining("UnregisterCurrent is not supported", StringComparison.Ordinal);
    }

    /// <summary>Verifies that UnregisterCurrent invokes the delegate with the expected arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UnregisterCurrentShouldCallDelegateWhenProvided()
    {
        // Arrange
        Type? capturedType = null;
        string? capturedContract = null;

        using var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            unregisterCurrent: (type, contract) =>
            {
                capturedType = type;
                capturedContract = contract;
            });

        // Act
        resolver.UnregisterCurrent<string>();

        // Assert
        await Assert.That(capturedType).IsEqualTo(typeof(string));
        await Assert.That(capturedContract).IsNull();
    }

    /// <summary>Verifies that UnregisterCurrent passes the contract through to the delegate.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UnregisterCurrentWithContractShouldPassContractToDelegate()
    {
        // Arrange
        string? capturedContract = null;

        using var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            unregisterCurrent: (_, contract) => capturedContract = contract);

        // Act
        resolver.UnregisterCurrent<string>(MyContract);

        // Assert
        await Assert.That(capturedContract).IsEqualTo(MyContract);
    }

    /// <summary>Verifies that UnregisterAll throws NotSupportedException when no delegate is provided.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UnregisterAllShouldThrowNotSupportedExceptionWhenDelegateIsNull()
    {
        // Arrange
        var resolver = new FuncDependencyResolver(static (_, _) => []);

        // Act & Assert
        await Assert.That(() => resolver.UnregisterAll<string>())
            .Throws<NotSupportedException>();
    }

    /// <summary>Verifies that UnregisterAll invokes the delegate with the expected arguments.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UnregisterAllShouldCallDelegateWhenProvided()
    {
        // Arrange
        Type? capturedType = null;
        string? capturedContract = null;

        using var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            unregisterAll: (type, contract) =>
            {
                capturedType = type;
                capturedContract = contract;
            });

        // Act
        resolver.UnregisterAll<string>();

        // Assert
        await Assert.That(capturedType).IsEqualTo(typeof(string));
        await Assert.That(capturedContract).IsNull();
    }

    /// <summary>Verifies that UnregisterAll passes the contract through to the delegate.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UnregisterAllWithContractShouldPassContractToDelegate()
    {
        // Arrange
        string? capturedContract = null;

        using var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            unregisterAll: (_, contract) => capturedContract = contract);

        // Act
        resolver.UnregisterAll<string>(MyContract);

        // Assert
        await Assert.That(capturedContract).IsEqualTo(MyContract);
    }

    /// <summary>Verifies that ServiceRegistrationCallback registers a callback invoked on registration.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbackShouldRegisterCallback()
    {
        // Arrange
        var callbackInvoked = false;
        var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            register: static (_, _, _) => { });

        // Act
        var disposable = resolver.ServiceRegistrationCallback<string>(disp => callbackInvoked = true);

        // Register a service to trigger callbacks
        resolver.Register(static () => "test", typeof(string));

        // Assert
        await Assert.That(callbackInvoked).IsTrue();
        await Assert.That(disposable).IsNotNull();
    }

    /// <summary>Verifies that ServiceRegistrationCallback throws when the callback is null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbackShouldThrowArgumentNullExceptionWhenCallbackIsNull()
    {
        // Arrange
        var resolver = new FuncDependencyResolver(static (_, _) => []);

        // Act & Assert
        await Assert.That(() => resolver.ServiceRegistrationCallback<string>(NullArgument.Of<Action<IDisposable>>(null)))
            .Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that disposing the subscription removes the registration callback.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbackDisposeShouldRemoveCallback()
    {
        // Arrange
        var callbackInvoked = false;
        var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            register: static (_, _, _) => { });

        var disposable = resolver.ServiceRegistrationCallback<string>(disp => callbackInvoked = true);

        // Act
        disposable.Dispose();
        resolver.Register(static () => "test", typeof(string));

        // Assert - callback should not be invoked after disposal
        await Assert.That(callbackInvoked).IsFalse();
    }

    /// <summary>Verifies that ServiceRegistrationCallback registers a callback for the given contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbackWithContractShouldRegisterCallback()
    {
        // Arrange
        var callbackInvoked = false;
        var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            register: static (_, _, _) => { });

        // Act
        _ = resolver.ServiceRegistrationCallback<string>(MyContract, _ => callbackInvoked = true);
        resolver.Register(static () => "test", typeof(string), MyContract);

        // Assert
        await Assert.That(callbackInvoked).IsTrue();
    }

    /// <summary>Verifies that the registration callback is not invoked for a different contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbackShouldNotInvokeCallbackForDifferentContract()
    {
        // Arrange
        var callbackInvoked = false;
        var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            register: static (_, _, _) => { });

        // Act
        _ = resolver.ServiceRegistrationCallback<string>("contract1", _ => callbackInvoked = true);
        resolver.Register(static () => "test", typeof(string), "contract2");

        // Assert - callback should not be invoked for different contract
        await Assert.That(callbackInvoked).IsFalse();
    }

    /// <summary>Verifies that the registration callback is removed after it disposes itself.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ServiceRegistrationCallbackShouldRemoveCallbackAfterDisposal()
    {
        // Arrange
        var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            register: static (_, _, _) => { });

        var callbackInvoked = false;
        _ = resolver.ServiceRegistrationCallback<string>(disp =>
        {
            callbackInvoked = true;
            disp.Dispose(); // Signal to remove this callback
        });

        // Act - first registration should invoke callback
        resolver.Register(static () => "test1", typeof(string));
        var firstInvocation = callbackInvoked;

        callbackInvoked = false;

        // Second registration should not invoke callback (it was removed)
        resolver.Register(static () => "test2", typeof(string));

        // Assert
        await Assert.That(firstInvocation).IsTrue();
        await Assert.That(callbackInvoked).IsFalse();
    }

    /// <summary>Verifies that Dispose disposes the inner disposable.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeShouldDisposeInnerDisposable()
    {
        // Arrange
        var disposable = new TestDisposable();
        var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            toDispose: disposable);

        // Act
        resolver.Dispose();

        // Assert
        await Assert.That(disposable.IsDisposed).IsTrue();
    }

    /// <summary>Verifies that Dispose only disposes the inner disposable once.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeShouldBeIdempotent()
    {
        // Arrange
        var disposeCount = 0;
        var disposable = new TestDisposable(() => disposeCount++);
        var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            toDispose: disposable);

        // Act
        resolver.Dispose();
        resolver.Dispose();
        resolver.Dispose();

        // Assert - should only dispose once
        await Assert.That(disposeCount).IsEqualTo(1);
    }

    /// <summary>Verifies that Dispose does not throw when there is no inner disposable.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeShouldNotThrowWhenInnerDisposableIsNull()
    {
        // Arrange
        var resolver = new FuncDependencyResolver(static (_, _) => []);

        // Act & Assert
        await Assert.That(() => resolver.Dispose()).ThrowsNothing();
    }

    /// <summary>
    /// FuncDependencyResolver is a lightweight wrapper that doesn't track instances.
    /// Service disposal is the responsibility of the external getAllServices function provider.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public override async Task DisposeDisposesRegisteredServices()
    {
        // FuncDependencyResolver does not track created instances, so disposing it must not
        // dispose services registered through it; disposal stays the responsibility of the
        // external getAllServices provider.
        var resolver = GetDependencyResolver();
        var disposableService = new DisposableTestService();
        resolver.RegisterConstant(disposableService);

        resolver.Dispose();

        await Assert.That(disposableService.IsDisposed).IsFalse();
    }

    /// <summary>Verifies that the two-type-parameter Register creates a new instance each time.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterTwoTypeParametersShouldCreateNewInstance()
    {
        // Arrange
        Func<object?>? capturedFactory = null;

        using var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            register: (factory, _, _) => capturedFactory = factory);

        // Act
        resolver.Register<ITestInterface, TestClass>();

        // Assert
        await Assert.That(RequiredValue.Of(capturedFactory)).IsNotNull();
        var instance1 = capturedFactory();
        var instance2 = capturedFactory();

        await Assert.That(instance1).IsTypeOf<TestClass>();
        await Assert.That(ReferenceEquals(instance1, instance2)).IsFalse();
    }

    /// <summary>Verifies that the two-type-parameter Register passes the contract through.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterTwoTypeParametersWithContractShouldPassContract()
    {
        // Arrange
        string? capturedContract = null;

        using var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            register: (_, _, contract) => capturedContract = contract);

        // Act
        resolver.Register<ITestInterface, TestClass>(MyContract);

        // Assert
        await Assert.That(capturedContract).IsEqualTo(MyContract);
    }

    /// <summary>
    /// Verifies that resolving a null service type over a lazily-evaluated (non-collection) sequence unwraps
    /// <see cref="NullServiceType"/> markers by materializing a new list.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesWithNullServiceTypeOverNonCollectionUnwrapsMarkers()
    {
        // Arrange - the sequence is an iterator, so it is not an ICollection and takes the materializing unwrap path.
        using var resolver = new FuncDependencyResolver(static (_, _) => WrappedThenPlainServices());

        // Act
        var services = resolver.GetServices((Type?)null).ToList();

        // Assert - the wrapper is unwrapped to its factory value; the plain value passes through unchanged.
        using (Assert.Multiple())
        {
            await Assert.That(services.Count).IsEqualTo(MixedServiceCount);
            await Assert.That(services[0]).IsEqualTo(UnwrappedValue);
            await Assert.That(services[1]).IsEqualTo(PlainValue);
        }
    }

    /// <summary>Verifies that an exception thrown while disposing a created lazy singleton is suppressed on <see cref="FuncDependencyResolver.Dispose()"/>.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeWhenLazySingletonDisposalThrowsDoesNotPropagate()
    {
        // Arrange
        var resolver = GetDependencyResolver();
        resolver.RegisterLazySingleton(static () => new ThrowingDisposableService());

        // Force creation so the lazy value exists and is disposed during teardown.
        var service = resolver.GetService<ThrowingDisposableService>();
        await Assert.That(service).IsNotNull();

        // Act & Assert - the disposal exception from the created singleton must not escape.
        await Assert.That(() =>
        {
            resolver.Dispose();
            return Task.CompletedTask;
        }).ThrowsNothing();
    }

    /// <summary>Verifies that an exception thrown by a registered service during resolver disposal is suppressed.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeWhenRegisteredServiceDisposalThrowsDoesNotPropagate()
    {
        // Arrange - the backing store surfaces a disposable that records the attempt, then throws.
        var throwing = new TestDisposable(static () => throw new InvalidOperationException("disposal failure"));
        var resolver = new FuncDependencyResolver((_, _) => new object[] { throwing });

        // Act & Assert
        await Assert.That(() =>
        {
            resolver.Dispose();
            return Task.CompletedTask;
        }).ThrowsNothing();

        await Assert.That(throwing.IsDisposed).IsTrue();
    }

    /// <summary>Verifies that the contract overload of UnregisterCurrent throws when no delegate is provided.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UnregisterCurrentWithContractShouldThrowNotSupportedExceptionWhenDelegateIsNull()
    {
        var resolver = new FuncDependencyResolver(static (_, _) => []);

        await Assert.That(() => resolver.UnregisterCurrent(TestType.Erase(typeof(string)), MyContract))
            .Throws<NotSupportedException>();
    }

    /// <summary>Verifies that the contract overload of UnregisterAll throws when no delegate is provided.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UnregisterAllWithContractShouldThrowNotSupportedExceptionWhenDelegateIsNull()
    {
        var resolver = new FuncDependencyResolver(static (_, _) => []);

        await Assert.That(() => resolver.UnregisterAll(TestType.Erase(typeof(string)), MyContract))
            .Throws<NotSupportedException>();
    }

    /// <summary>Verifies that UnregisterCurrent substitutes the null service type when none is supplied.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UnregisterCurrentWithNullServiceTypeUsesNullServiceType()
    {
        Type? capturedType = null;
        using var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            unregisterCurrent: (type, _) => capturedType = type);

        resolver.UnregisterCurrent(serviceType: null, MyContract);

        await Assert.That(capturedType).IsEqualTo(NullServiceType.CachedType);
    }

    /// <summary>Verifies that UnregisterAll substitutes the null service type when none is supplied.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task UnregisterAllWithNullServiceTypeUsesNullServiceType()
    {
        Type? capturedType = null;
        using var resolver = new FuncDependencyResolver(
            getAllServices: static (_, _) => [],
            unregisterAll: (type, _) => capturedType = type);

        resolver.UnregisterAll(serviceType: null, MyContract);

        await Assert.That(capturedType).IsEqualTo(NullServiceType.CachedType);
    }

    /// <summary>Verifies that HasRegistration substitutes the null service type when none is supplied.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task HasRegistrationWithNullServiceTypeUsesNullServiceType()
    {
        Type? capturedType = null;
        using var resolver = new FuncDependencyResolver((type, _) =>
        {
            capturedType = type;
            return [];
        });

        _ = resolver.HasRegistration(serviceType: null, MyContract);

        await Assert.That(capturedType).IsEqualTo(NullServiceType.CachedType);
    }

    /// <summary>Verifies that GetService returns the last element of an <see cref="IReadOnlyList{T}"/> that is not an <see cref="IList{T}"/>.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceOverReadOnlyListReturnsLastElement()
    {
        var services = new ReadOnlyServiceList([First, Second]);
        using var resolver = new FuncDependencyResolver((_, _) => services);

        var result = resolver.GetService<object>();

        await Assert.That(result).IsEqualTo(Second);
    }

    /// <summary>Verifies that GetService returns null over an empty <see cref="IReadOnlyList{T}"/> that is not an <see cref="IList{T}"/>.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceOverEmptyReadOnlyListReturnsNull()
    {
        var services = new ReadOnlyServiceList([]);
        using var resolver = new FuncDependencyResolver((_, _) => services);

        var result = resolver.GetService<object>();

        await Assert.That(result).IsNull();
    }

    /// <summary>Verifies that GetService returns the last element of a lazily-evaluated sequence.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceOverEnumerableReturnsLastElement()
    {
        using var resolver = new FuncDependencyResolver(static (_, _) => Sequence(First, Second));

        var result = resolver.GetService<object>();

        await Assert.That(result).IsEqualTo(Second);
    }

    /// <summary>Verifies that GetService returns null over an empty lazily-evaluated sequence.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceOverEmptyEnumerableReturnsNull()
    {
        using var resolver = new FuncDependencyResolver(static (_, _) => Sequence());

        var result = resolver.GetService<object>();

        await Assert.That(result).IsNull();
    }

    /// <summary>Verifies that resolving a null service type over a materialized collection unwraps <see cref="NullServiceType"/> markers.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServicesWithNullServiceTypeOverCollectionUnwrapsMarkers()
    {
        var services = new List<object> { new NullServiceType(static () => UnwrappedValue), PlainValue };
        using var resolver = new FuncDependencyResolver((_, _) => services);

        var result = resolver.GetServices((Type?)null).ToList();

        using (Assert.Multiple())
        {
            await Assert.That(result.Count).IsEqualTo(MixedServiceCount);
            await Assert.That(result[0]).IsEqualTo(UnwrappedValue);
            await Assert.That(result[1]).IsEqualTo(PlainValue);
        }
    }

    /// <summary>Verifies that a lazy singleton whose factory disposes the resolver disposes the value and throws.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetServiceWhenLazySingletonAccessedAfterDisposeDisposesValueAndThrows()
    {
        var resolver = GetDependencyResolver();
        resolver.RegisterLazySingleton(static () => new DisposableTestService());

        // Dispose before the lazy value is ever created; the next resolve constructs it and observes disposal.
        resolver.Dispose();

        await Assert.That(() => resolver.GetService<DisposableTestService>())
            .Throws<ObjectDisposedException>();
    }

    /// <summary>Verifies that disposing a resolver constructed without a services delegate does not throw.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeWithNullGetAllServicesDoesNotThrow()
    {
        var resolver = new FuncDependencyResolver(getAllServices: NullArgument.Of<Func<Type?, string?, IEnumerable<object>>>(null));

        await Assert.That(() =>
        {
            resolver.Dispose();
            return Task.CompletedTask;
        }).ThrowsNothing();
    }

    /// <inheritdoc/>
    protected override FuncDependencyResolver GetDependencyResolver()
    {
        var services = new Dictionary<(Type? Type, string Contract), List<Func<object?>>>();

        return new(
            getAllServices: (type, contract) => GetAllServices(services, type, contract),
            register: (factory, type, contract) => RegisterService(services, factory, type, contract),
            unregisterCurrent: (type, contract) => UnregisterCurrentService(services, type, contract),
            unregisterAll: (type, contract) => UnregisterAllServices(services, type, contract));
    }

    /// <summary>Normalizes a service type and contract into the dictionary key used by the backing store.</summary>
    /// <param name="type">The service type, or <see langword="null"/> for the null service type.</param>
    /// <param name="contract">The registration contract, or <see langword="null"/> for the default contract.</param>
    /// <returns>The normalized key.</returns>
    private static (Type Type, string Contract) NormalizeKey(Type? type, string? contract) =>
        (type ?? NullServiceType.CachedType, contract ?? string.Empty);

    /// <summary>Returns the materialized services registered for the given type and contract.</summary>
    /// <param name="services">The backing service store.</param>
    /// <param name="type">The service type.</param>
    /// <param name="contract">The registration contract.</param>
    /// <returns>The registered service instances, or <see langword="null"/> when none are registered.</returns>
    private static IEnumerable<object> GetAllServices(
        Dictionary<(Type? Type, string Contract), List<Func<object?>>> services,
        Type? type,
        string? contract)
    {
        var key = NormalizeKey(type, contract);

        // The resolver treats a null sequence as "nothing registered", although the delegate type does not admit it.
        return services.TryGetValue(key, out var list) && list.Count > 0
            ? [.. list.Select(static f => f()).OfType<object>()]
            : NullArgument.Of<IEnumerable<object>>(null);
    }

    /// <summary>Registers a factory for the given service type and contract.</summary>
    /// <param name="services">The backing service store.</param>
    /// <param name="factory">The factory that produces the service instance.</param>
    /// <param name="type">The service type.</param>
    /// <param name="contract">The registration contract.</param>
    private static void RegisterService(
        Dictionary<(Type? Type, string Contract), List<Func<object?>>> services,
        Func<object?> factory,
        Type? type,
        string? contract)
    {
        var key = NormalizeKey(type, contract);
#if NET6_0_OR_GREATER
        ref var value = ref System.Runtime.InteropServices.CollectionsMarshal.GetValueRefOrAddDefault(services, key, out _);
        value ??= [];
#else
        if (!services.TryGetValue(key, out var value))
        {
            value = [];
            services[key] = value;
        }
#endif

        value.Add(factory);
    }

    /// <summary>Removes the most recently registered factory for the given service type and contract.</summary>
    /// <param name="services">The backing service store.</param>
    /// <param name="type">The service type.</param>
    /// <param name="contract">The registration contract.</param>
    private static void UnregisterCurrentService(
        Dictionary<(Type? Type, string Contract), List<Func<object?>>> services,
        Type? type,
        string? contract)
    {
        var key = NormalizeKey(type, contract);
        if (!services.TryGetValue(key, out var list) || list.Count == 0)
        {
            return;
        }

        list.RemoveAt(list.Count - 1);
        if (list.Count != 0)
        {
            return;
        }

        _ = services.Remove(key);
    }

    /// <summary>Removes all registered factories for the given service type and contract.</summary>
    /// <param name="services">The backing service store.</param>
    /// <param name="type">The service type.</param>
    /// <param name="contract">The registration contract.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void UnregisterAllServices(
        Dictionary<(Type? Type, string Contract), List<Func<object?>>> services,
        Type? type,
        string? contract) =>
        services.Remove(NormalizeKey(type, contract));

    /// <summary>
    /// Yields a <see cref="NullServiceType"/>-wrapped value followed by a plain value as a lazily evaluated
    /// (non-collection) sequence, forcing the null-service-type unwrap loop that materializes a new list.
    /// </summary>
    /// <returns>A non-materialized sequence of services.</returns>
    private static IEnumerable<object> WrappedThenPlainServices()
    {
        yield return new NullServiceType(static () => UnwrappedValue);
        yield return PlainValue;
    }

    /// <summary>Yields the supplied items as a lazily-evaluated sequence that is neither a list nor a read-only list.</summary>
    /// <param name="items">The items to yield.</param>
    /// <returns>A non-materialized sequence of the items.</returns>
    private static IEnumerable<object> Sequence(params object[] items)
    {
        foreach (var item in items)
        {
            yield return item;
        }
    }

    /// <summary>Concrete implementation used as a test service.</summary>
    private sealed class TestClass : ITestInterface
    {
        /// <summary>Gets the name.</summary>
        public string Name => nameof(TestClass);
    }

    /// <summary>A read-only list wrapper that deliberately does not implement <see cref="IList{T}"/>.</summary>
    /// <param name="items">The backing items.</param>
    private sealed class ReadOnlyServiceList(IReadOnlyList<object> items) : IReadOnlyList<object>
    {
        /// <inheritdoc />
        public int Count => items.Count;

        /// <inheritdoc />
        public object this[int index] => items[index];

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IEnumerator<object> GetEnumerator() => items.GetEnumerator();

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
    }

    /// <summary>Disposable test helper that records whether it has been disposed.</summary>
    private sealed class TestDisposable : IDisposable
    {
        /// <summary>The optional callback invoked when this instance is disposed.</summary>
        private readonly Action? _onDispose;

        /// <summary>Initializes a new instance of the <see cref="TestDisposable"/> class.</summary>
        /// <param name="onDispose">Optional callback invoked on disposal.</param>
        public TestDisposable(Action? onDispose = null) => _onDispose = onDispose;

        /// <summary>Gets a value indicating whether this instance has been disposed.</summary>
        public bool IsDisposed { get; private set; }

        /// <inheritdoc />
        public void Dispose()
        {
            if (IsDisposed)
            {
                return;
            }

            IsDisposed = true;
            _onDispose?.Invoke();
        }
    }
}
