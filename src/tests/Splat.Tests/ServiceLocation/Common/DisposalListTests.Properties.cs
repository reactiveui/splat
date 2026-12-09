// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

using Splat.Common.Test;

namespace Splat.Tests.ServiceLocation;

/// <summary>Property-based tests for <see cref="DisposalList"/>.</summary>
public partial class DisposalListTests
{
    /// <summary>The kind for a disposable value.</summary>
    private const int DisposableKind = 0;

    /// <summary>The kind for a value that is not disposable.</summary>
    private const int PlainKind = 1;

    /// <summary>The kind for a lazy whose value has been created.</summary>
    private const int CreatedLazyKind = 2;

    /// <summary>The kind for a lazy whose value has not been created.</summary>
    private const int PendingLazyKind = 3;

    /// <summary>The longest item list generated.</summary>
    private const int LongestItemList = 20;

    /// <summary>Verifies TakeAll returns one action per recorded disposal in order, runs them without throwing and then reports empty.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task TakeAllReturnsOneActionPerDisposalAndNeverForcesALazy(CancellationToken cancellationToken) =>
        Gen.Select(Gen.Int[DisposableKind, PendingLazyKind], Gen.Bool).Array[0, LongestItemList].SampleAsync(async items =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var list = new DisposalList();
            var disposables = new List<PropertyDisposable>();
            var pendingFactoryRuns = 0;

            foreach (var (kind, throws) in items)
            {
                if (kind == PlainKind)
                {
                    list.AddIfDisposable(new object());
                }
                else if (kind == DisposableKind)
                {
                    var disposable = new PropertyDisposable(throws);
                    disposables.Add(disposable);
                    list.AddIfDisposable(disposable);
                }
                else if (kind == CreatedLazyKind)
                {
                    var created = new PropertyDisposable(throws);
                    disposables.Add(created);
                    var createdLazy = new Lazy<PropertyDisposable?>(() => created);
                    _ = createdLazy.Value;
                    list.AddLazy(createdLazy);
                }
                else
                {
                    list.AddLazy(new Lazy<PropertyDisposable?>(() =>
                    {
                        pendingFactoryRuns++;
                        return new PropertyDisposable(throws);
                    }));
                }
            }

            var expectedActions = items.Count(static item => item.Item1 != PlainKind);
            var actions = list.TakeAll();

            if (expectedActions == 0)
            {
                await Assert.That(actions).IsNull();
            }
            else
            {
                await Assert.That(RequiredValue.Of(actions).Length).IsEqualTo(expectedActions);
                foreach (var action in actions)
                {
                    action();
                }
            }

            await Assert.That(disposables.TrueForAll(static item => item.DisposeCount == 1)).IsTrue();
            await Assert.That(pendingFactoryRuns).IsEqualTo(0);
            await Assert.That(list.TakeAll()).IsNull();
        });

    /// <summary>A disposable that counts its disposals and can be told to fail through a callback.</summary>
    private sealed class PropertyDisposable : IDisposable
    {
        /// <summary>The callback run after the disposal is counted; fails when the disposable is meant to throw.</summary>
        private readonly Action _afterDispose;

        /// <summary>Initializes a new instance of the <see cref="PropertyDisposable"/> class that does not throw.</summary>
        public PropertyDisposable()
            : this(false)
        {
        }

        /// <summary>Initializes a new instance of the <see cref="PropertyDisposable"/> class.</summary>
        /// <param name="throws">Whether disposal fails after it is counted.</param>
        public PropertyDisposable(bool throws) =>
            _afterDispose = throws ? static () => throw new InvalidOperationException("dispose failed") : static () => { };

        /// <summary>Gets how many times <see cref="Dispose"/> ran.</summary>
        public int DisposeCount { get; private set; }

        /// <inheritdoc/>
        public void Dispose()
        {
            DisposeCount++;
            _afterDispose();
        }
    }
}
