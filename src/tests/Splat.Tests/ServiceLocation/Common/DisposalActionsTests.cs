// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

using Splat.Common.Test;

namespace Splat.Tests.ServiceLocation;

/// <summary>Tests for <see cref="DisposalActions"/>.</summary>
public class DisposalActionsTests
{
    /// <summary>Verifies the action disposes a created disposable value.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ForLazyDisposesACreatedValue()
    {
        var lazy = new Lazy<TrackingDisposable?>(static () => new TrackingDisposable());
        _ = lazy.Value;

        DisposalActions.ForLazy(lazy).Invoke();

        await Assert.That(RequiredValue.Of(lazy.Value).IsDisposed).IsTrue();
    }

    /// <summary>Verifies the action leaves a value that was never created uncreated.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ForLazyDoesNotCreateAnUncreatedValue()
    {
        var lazy = new Lazy<TrackingDisposable?>(static () => new TrackingDisposable());

        DisposalActions.ForLazy(lazy).Invoke();

        await Assert.That(lazy.IsValueCreated).IsFalse();
    }

    /// <summary>Verifies the action ignores a created value that is not disposable.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ForLazyIgnoresANonDisposableValue()
    {
        var lazy = new Lazy<object?>(static () => new object());
        _ = lazy.Value;

        await Assert.That(DisposalActions.ForLazy(lazy)).ThrowsNothing();
    }

    /// <summary>Verifies the action swallows an exception the disposal throws.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ForLazySwallowsADisposalException()
    {
        var lazy = new Lazy<CallbackDisposable?>(static () => new CallbackDisposable(static () => throw new InvalidOperationException("Disposal failed.")));
        _ = lazy.Value;

        await Assert.That(DisposalActions.ForLazy(lazy)).ThrowsNothing();
    }

    /// <summary>Verifies a null lazy wrapper is rejected.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ForLazyWithNullLazyThrows() =>
        await Assert.That(static () => DisposalActions.ForLazy(NullArgument.Of<Lazy<object?>>(null))).Throws<ArgumentNullException>();

    /// <summary>A disposable that records whether it was disposed.</summary>
    private sealed class TrackingDisposable : IDisposable
    {
        /// <summary>Gets a value indicating whether <see cref="Dispose"/> ran.</summary>
        public bool IsDisposed { get; private set; }

        /// <inheritdoc/>
        public void Dispose() => IsDisposed = true;
    }

    /// <summary>A disposable that runs a callback when disposed, so a test decides what disposal does.</summary>
    /// <param name="onDispose">The callback disposal runs.</param>
    private sealed class CallbackDisposable(Action onDispose) : IDisposable
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => onDispose();
    }
}
