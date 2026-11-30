// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;

namespace Splat.Drawing.Tests;

/// <summary>Unit tests covering the static <see cref="BitmapLoader"/> accessor and its state.</summary>
[NotInParallel] // Mutates the global BitmapLoader.Current static state.
public sealed class BitmapLoaderCoverageTests
{
    /// <summary>Verifies that setting the current loader and reading it back returns the same instance.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CurrentSetThenGetReturnsSameInstance()
    {
        var saved = BitmapLoader.GetState();
        try
        {
            var stub = new StubBitmapLoader();
            BitmapLoader.Current = stub;

            await Assert.That(BitmapLoader.Current).IsSameReferenceAs(stub);
        }
        finally
        {
            BitmapLoader.RestoreState(saved);
        }
    }

    /// <summary>Verifies that getting the current loader while the state is null throws.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task CurrentWhenNullThrows()
    {
        var saved = BitmapLoader.GetState();
        try
        {
            BitmapLoader.RestoreState(null);

            await Assert.That(static () => BitmapLoader.Current).Throws<BitmapLoaderException>();
        }
        finally
        {
            BitmapLoader.RestoreState(saved);
        }
    }

    /// <summary>Verifies that <see cref="BitmapLoader.GetState"/> reflects the value previously set.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task GetStateReflectsCurrentValue()
    {
        var saved = BitmapLoader.GetState();
        try
        {
            var stub = new StubBitmapLoader();
            BitmapLoader.Current = stub;

            await Assert.That(BitmapLoader.GetState()).IsSameReferenceAs(stub);
        }
        finally
        {
            BitmapLoader.RestoreState(saved);
        }
    }

    /// <summary>Verifies that <see cref="BitmapLoader.RestoreState"/> restores the supplied loader state.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RestoreStateRestoresProvidedValue()
    {
        var saved = BitmapLoader.GetState();
        try
        {
            var stub = new StubBitmapLoader();
            BitmapLoader.RestoreState(stub);

            await Assert.That(BitmapLoader.GetState()).IsSameReferenceAs(stub);
        }
        finally
        {
            BitmapLoader.RestoreState(saved);
        }
    }

    /// <summary>Verifies that <see cref="BitmapLoader.ResetState"/> re-resolves the loader from the current locator.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ResetStateResolvesLoaderFromLocator()
    {
        var saved = BitmapLoader.GetState();
        try
        {
            BitmapLoader.Current = new StubBitmapLoader();
            BitmapLoader.ResetState();

            await Assert.That(BitmapLoader.GetState()).IsEqualTo(AppLocator.Current.GetService<IBitmapLoader>());
        }
        finally
        {
            BitmapLoader.RestoreState(saved);
        }
    }

    /// <summary>A throwaway <see cref="IBitmapLoader"/> implementation used to verify the setter round-trip.</summary>
    private sealed class StubBitmapLoader : IBitmapLoader
    {
        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IBitmap? Create(float width, float height) => null;

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Task<IBitmap?> Load(Stream sourceStream, float? desiredWidth, float? desiredHeight) => Task.FromResult<IBitmap?>(null);

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Task<IBitmap?> LoadFromResource(string source, float? desiredWidth, float? desiredHeight) => Task.FromResult<IBitmap?>(null);
    }
}
