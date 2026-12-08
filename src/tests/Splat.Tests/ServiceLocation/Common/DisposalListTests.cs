// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat.Common.Test;

namespace Splat.Tests.ServiceLocation;

/// <summary>Tests for <see cref="DisposalList"/>.</summary>
public partial class DisposalListTests
{
    /// <summary>Verifies an empty list hands back no actions.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TakeAllWithNothingAddedReturnsNull() =>
        await Assert.That(new DisposalList().TakeAll()).IsNull();

    /// <summary>Verifies a disposable constant is disposed by the action the list records.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AddIfDisposableRecordsADisposalForADisposableValue()
    {
        var list = new DisposalList();
        var value = new TrackingDisposable();

        list.AddIfDisposable(value);
        var actions = list.TakeAll();
        RequiredValue.Of(actions)[0]();

        await Assert.That(actions.Length).IsEqualTo(1);
        await Assert.That(value.IsDisposed).IsTrue();
    }

    /// <summary>Verifies a value that is not disposable, and a null value, record nothing.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AddIfDisposableIgnoresNonDisposableAndNullValues()
    {
        var list = new DisposalList();

        list.AddIfDisposable(new object());
        list.AddIfDisposable<object>(null);

        await Assert.That(list.TakeAll()).IsNull();
    }

    /// <summary>Verifies a lazy singleton records an action that disposes its created value.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task AddLazyRecordsADisposalForTheCreatedValue()
    {
        var list = new DisposalList();
        var lazy = new Lazy<TrackingDisposable?>(static () => new TrackingDisposable());
        _ = lazy.Value;

        list.AddLazy(lazy);
        RequiredValue.Of(list.TakeAll())[0]();

        await Assert.That(RequiredValue.Of(lazy.Value).IsDisposed).IsTrue();
    }

    /// <summary>Verifies taking the actions clears the list.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task TakeAllClearsTheList()
    {
        var list = new DisposalList();
        list.AddIfDisposable(new TrackingDisposable());

        _ = list.TakeAll();

        await Assert.That(list.TakeAll()).IsNull();
    }

    /// <summary>A disposable that records whether it was disposed.</summary>
    private sealed class TrackingDisposable : IDisposable
    {
        /// <summary>Gets a value indicating whether <see cref="Dispose"/> ran.</summary>
        public bool IsDisposed { get; private set; }

        /// <inheritdoc/>
        public void Dispose() => IsDisposed = true;
    }
}
