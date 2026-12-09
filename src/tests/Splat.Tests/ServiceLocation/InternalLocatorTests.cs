// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Splat.Common.Test;

namespace Splat.Tests.ServiceLocation;

/// <summary>Tests for the <see cref="InternalLocator"/> class.</summary>
[NotInParallel]
public sealed partial class InternalLocatorTests
{
    /// <summary>The internal locator scope created for the duration of each test.</summary>
    private InternalLocatorScope? _scope;

    /// <summary>Marker service interface used by the tests.</summary>
    private interface ITestService
    {
        /// <summary>Gets the name.</summary>
        string Name { get; }
    }

    /// <summary>Gets the internal locator under test, obtained from the current scope.</summary>
    private InternalLocator Locator => RequiredValue.Of(_scope).Locator;

    /// <summary>Creates a fresh locator scope before each test.</summary>
    [Before(Test)]
    public void SetUp() => _scope = new();

    /// <summary>Disposes the locator scope after each test.</summary>
    [After(Test)]
    public void TearDown()
    {
        _scope?.Dispose();
        _scope = null;
    }

    /// <summary>Verifies that the constructor initializes with the default resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorShouldInitializeWithDefaultResolver()
    {
        await Assert.That(Locator.Internal).IsNotNull();
        await Assert.That(Locator.Internal).IsTypeOf<InstanceGenericFirstDependencyResolver>();
    }

    /// <summary>Verifies that Current returns the internal resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CurrentShouldReturnInternal() => await Assert.That(Locator.Current).IsEqualTo(Locator.Internal);

    /// <summary>Verifies that CurrentMutable returns the internal resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CurrentMutableShouldReturnInternal() => await Assert.That(Locator.CurrentMutable).IsEqualTo(Locator.Internal);

    /// <summary>Verifies that SetLocator throws when the resolver is null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SetLocatorWithNullResolverShouldThrowArgumentNullException() =>
        await Assert.That(() => Locator.SetLocator(NullArgument.Of<IDependencyResolver>(null))).ThrowsExactly<ArgumentNullException>();

    /// <summary>Verifies that SetLocator updates the internal resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SetLocatorShouldUpdateInternal()
    {
        var newResolver = new FuncDependencyResolver(
            static (_, _) => NullArgument.Of<IEnumerable<object>>(null),
            static (_, _, _) => { },
            static (_, _) => { },
            static (_, _) => { });

        Locator.SetLocator(newResolver);

        await Assert.That(Locator.Internal).IsEqualTo(newResolver);
    }

    /// <summary>Verifies that SetLocator invokes registered change callbacks.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SetLocatorShouldInvokeRegisteredCallbacks()
    {
        var callbackInvoked = false;

        _ = Locator.RegisterResolverCallbackChanged(() => callbackInvoked = true);
        callbackInvoked = false; // Reset after initial registration

        var newResolver = new FuncDependencyResolver(
            static (_, _) => NullArgument.Of<IEnumerable<object>>(null),
            static (_, _, _) => { },
            static (_, _) => { },
            static (_, _) => { });
        Locator.SetLocator(newResolver);

        await Assert.That(callbackInvoked).IsTrue();
    }

    /// <summary>Verifies that SetLocator does not invoke callbacks while notifications are suppressed.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SetLocatorWithSuppressedNotificationsShouldNotInvokeCallbacks()
    {
        var callbackInvoked = false;

        _ = Locator.RegisterResolverCallbackChanged(() => callbackInvoked = true);
        callbackInvoked = false; // Reset after initial registration

        using (Locator.SuppressResolverCallbackChangedNotifications())
        {
            var newResolver = new FuncDependencyResolver(
                static (_, _) => NullArgument.Of<IEnumerable<object>>(null),
                static (_, _, _) => { },
                static (_, _) => { },
                static (_, _) => { });
            Locator.SetLocator(newResolver);

            await Assert.That(callbackInvoked).IsFalse();
        }
    }

    /// <summary>Verifies that RegisterResolverCallbackChanged throws when the callback is null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    /// <remarks>InternalLocator does not validate the parameter, so the null reaches the delegate invocation.</remarks>
    [Test]
    public async Task RegisterResolverCallbackChangedWithNullCallbackShouldThrowNullReferenceException() =>
        await Assert.That(() => Locator.RegisterResolverCallbackChanged(NullArgument.Of<Action>(null))).ThrowsExactly<NullReferenceException>();

    /// <summary>Verifies that RegisterResolverCallbackChanged invokes the callback immediately.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterResolverCallbackChangedShouldInvokeCallbackImmediately()
    {
        var callbackInvoked = false;

        _ = Locator.RegisterResolverCallbackChanged(() => callbackInvoked = true);

        await Assert.That(callbackInvoked).IsTrue();
    }

    /// <summary>Verifies that disposing the subscription removes the change callback.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterResolverCallbackChangedWhenDisposedShouldRemoveCallback()
    {
        var callCount = 0;

        var subscription = Locator.RegisterResolverCallbackChanged(() => callCount++);
        callCount = 0; // Reset after initial registration

        subscription.Dispose();

        var newResolver = new FuncDependencyResolver(
            static (_, _) => NullArgument.Of<IEnumerable<object>>(null),
            static (_, _, _) => { },
            static (_, _) => { },
            static (_, _) => { });
        Locator.SetLocator(newResolver);

        await Assert.That(callCount).IsEqualTo(0);
    }

    /// <summary>Verifies that all registered change callbacks are invoked.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterResolverCallbackChangedWithMultipleCallbacksShouldInvokeAll()
    {
        var callback1Invoked = false;
        var callback2Invoked = false;

        _ = Locator.RegisterResolverCallbackChanged(() => callback1Invoked = true);
        _ = Locator.RegisterResolverCallbackChanged(() => callback2Invoked = true);

        callback1Invoked = false;
        callback2Invoked = false;

        var newResolver = new FuncDependencyResolver(
            static (_, _) => NullArgument.Of<IEnumerable<object>>(null),
            static (_, _, _) => { },
            static (_, _) => { },
            static (_, _) => { });
        Locator.SetLocator(newResolver);

        await Assert.That(callback1Invoked).IsTrue();
        await Assert.That(callback2Invoked).IsTrue();
    }

    /// <summary>Verifies that SuppressResolverCallbackChangedNotifications disables callbacks within the scope.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SuppressResolverCallbackChangedNotificationsShouldDisableCallbacks()
    {
        await Assert.That(Locator.AreResolverCallbackChangedNotificationsEnabled()).IsTrue();

        using (Locator.SuppressResolverCallbackChangedNotifications())
        {
            await Assert.That(Locator.AreResolverCallbackChangedNotificationsEnabled()).IsFalse();
        }

        await Assert.That(Locator.AreResolverCallbackChangedNotificationsEnabled()).IsTrue();
    }

    /// <summary>Verifies that suppression scopes can be nested.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SuppressResolverCallbackChangedNotificationsCanBeNested()
    {
        using (Locator.SuppressResolverCallbackChangedNotifications())
        {
            await Assert.That(Locator.AreResolverCallbackChangedNotificationsEnabled()).IsFalse();

            using (Locator.SuppressResolverCallbackChangedNotifications())
            {
                await Assert.That(Locator.AreResolverCallbackChangedNotificationsEnabled()).IsFalse();
            }

            await Assert.That(Locator.AreResolverCallbackChangedNotificationsEnabled()).IsFalse();
        }

        await Assert.That(Locator.AreResolverCallbackChangedNotificationsEnabled()).IsTrue();
    }

    /// <summary>Verifies that a callback registered while suppressed is not invoked immediately.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterResolverCallbackChangedWithSuppressedNotificationsShouldNotInvokeImmediately()
    {
        var callbackInvoked = false;

        using (Locator.SuppressResolverCallbackChangedNotifications())
        {
            _ = Locator.RegisterResolverCallbackChanged(() => callbackInvoked = true);

            await Assert.That(callbackInvoked).IsFalse();
        }

        // After suppression is lifted, callback is not retroactively invoked
        await Assert.That(callbackInvoked).IsFalse();
    }

    /// <summary>Verifies that Dispose disposes the internal resolver.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeShouldDisposeInternal()
    {
        var locator = new InternalLocator();
        var resolver = locator.Internal;

        await Assert.That(resolver).IsTypeOf<InstanceGenericFirstDependencyResolver>();

        locator.Dispose();

        // The Internal resolver is disposed, subsequent operations should check the disposed state
        // For InstanceGenericFirstDependencyResolver, GetService on disposed resolver throws ObjectDisposedException
        var result = resolver.GetService(TestType.Erase(typeof(ITestService)));
        await Assert.That(result).IsNull();
    }

    /// <summary>Verifies that calling Dispose multiple times does not throw.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeCalledMultipleTimesShouldNotThrow()
    {
        var locator = new InternalLocator();

        locator.Dispose();

        await Assert.That(() => locator.Dispose()).ThrowsNothing();
    }

    /// <summary>Verifies the finalizer dispose path leaves the managed resolver usable.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeWithoutManagedResourcesKeepsResolverUsable()
    {
        using var locator = new FinalizerPathLocator();
        locator.Internal.Register<ITestService>(static () => new TestService());

        locator.DisposeUnmanagedOnly();

        await Assert.That(locator.Internal.GetService<ITestService>()).IsNotNull();
    }

    /// <summary>Verifies that a reentrant callback during SetLocator does not deadlock.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SetLocatorShouldNotCauseDeadlockWithReentrantCallback()
    {
        var callCount = 0;

        _ = Locator.RegisterResolverCallbackChanged(() =>
        {
            callCount++;
            if (callCount != 1)
            {
                return;
            }

            // This would cause a deadlock if the implementation doesn't handle it
            var anotherResolver = new FuncDependencyResolver(
                static (_, _) => NullArgument.Of<IEnumerable<object>>(null),
                static (_, _, _) => { },
                static (_, _) => { },
                static (_, _) => { });
            Locator.SetLocator(anotherResolver);
        });

        // Should complete without deadlock
        await Assert.That(callCount).IsGreaterThan(0);
    }

    /// <summary>Verifies that the constructor callback exits early when CurrentMutable is null.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ConstructorCallbackWhenCurrentMutableIsNullShouldExitEarly()
    {
        // This test covers the early return path in the constructor's callback
        // when CurrentMutable is null. This can happen during disposal or in edge cases.
        var locator = new InternalLocator { Internal = NullArgument.Of<IDependencyResolver>(null) };

        // Now trigger a resolver change which will invoke the constructor's callback
        // The callback should handle CurrentMutable being null gracefully
        var newResolver = new FuncDependencyResolver(
            static (_, _) => NullArgument.Of<IEnumerable<object>>(null),
            static (_, _, _) => { },
            static (_, _) => { },
            static (_, _) => { });

        // This should not throw even though CurrentMutable is now null
        await Assert.That(() => locator.SetLocator(newResolver)).ThrowsNothing();

        locator.Dispose();
    }

    /// <summary>Service implementation registered by the dispose tests.</summary>
    private sealed class TestService : ITestService
    {
        /// <inheritdoc/>
        public string Name => nameof(TestService);
    }

    /// <summary>Exposes the finalizer path of <see cref="InternalLocator.Dispose(bool)"/>.</summary>
    private sealed class FinalizerPathLocator : InternalLocator
    {
        /// <summary>Runs the dispose path a finalizer takes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void DisposeUnmanagedOnly() => Dispose(false);
    }
}
