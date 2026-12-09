// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI.Primitives.Disposables;

using SimpleInjector;

using Splat.Common.Test;
using Splat.SimpleInjector;

namespace Splat.Simplnjector;

/// <summary>Tests that disposing the SimpleInjector adapter releases contract registrations and stops resolving them.</summary>
public class ContractDisposalTests
{
    /// <summary>The contract the tests register services under.</summary>
    private const string Contract = "contract";

    /// <summary>A disposed resolver must dispose a contract constant once and stop resolving it.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeReleasesContractConstantAndStopsResolvingIt()
    {
        var service = new CountingDisposable();
        var resolver = new SimpleInjectorDependencyResolver(new Container(), new());
        resolver.RegisterConstant(service, Contract);

        resolver.Dispose();
        resolver.Dispose();

        using (Assert.Multiple())
        {
            await Assert.That(service.DisposeCount).IsEqualTo(1);
            await Assert.That(resolver.HasRegistration<CountingDisposable>(Contract)).IsFalse();
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(CountingDisposable)), Contract)).IsFalse();
            await Assert.That(() => resolver.GetService<CountingDisposable>(Contract)).Throws<ObjectDisposedException>();
            await Assert.That(() => resolver.GetService(TestType.Erase(typeof(CountingDisposable)), Contract)).Throws<ObjectDisposedException>();
            await Assert.That(() => resolver.GetServices<CountingDisposable>(Contract).ToList()).Throws<ObjectDisposedException>();
            await Assert.That(() => resolver.GetServices(TestType.Erase(typeof(CountingDisposable)), Contract)).Throws<ObjectDisposedException>();
        }
    }

    /// <summary>A disposed resolver must never create a contract lazy singleton that was not resolved before disposal.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeDoesNotCreateUnresolvedContractLazySingleton()
    {
        var created = 0;
        var resolver = new SimpleInjectorDependencyResolver(new Container(), new());
        resolver.RegisterLazySingleton(
            () =>
            {
                created++;
                return new CountingDisposable();
            },
            Contract);

        resolver.Dispose();

        await Assert.That(() => resolver.GetService<CountingDisposable>(Contract)).Throws<ObjectDisposedException>();
        await Assert.That(created).IsEqualTo(0);
    }

    /// <summary>A disposed resolver must dispose a resolved contract lazy singleton exactly once.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeReleasesResolvedContractLazySingletonOnce()
    {
        var resolver = new SimpleInjectorDependencyResolver(new Container(), new());
        resolver.RegisterLazySingleton(static () => new CountingDisposable(), Contract);
        var service = resolver.GetService<CountingDisposable>(Contract);

        resolver.Dispose();
        resolver.Dispose();

        await Assert.That(service).IsNotNull();
        await Assert.That(RequiredValue.Of(service).DisposeCount).IsEqualTo(1);
    }

    /// <summary>Contract constants staged on the initializer must be released by the resolver they are copied into.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeReleasesContractConstantRegisteredOnInitializer()
    {
        var service = new CountingDisposable();
        using var initializer = new SimpleInjectorInitializer();
        initializer.RegisterConstant(service, Contract);
        var resolver = new SimpleInjectorDependencyResolver(new Container(), initializer);

        resolver.Dispose();

        await Assert.That(service.DisposeCount).IsEqualTo(1);
    }

    /// <summary>A disposed resolver must reject new contract registrations.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RegisterWithContractAfterDisposeThrows()
    {
        var resolver = new SimpleInjectorDependencyResolver(new Container(), new());
        resolver.Dispose();

        using (Assert.Multiple())
        {
            await Assert.That(() => resolver.RegisterConstant(new CountingDisposable(), Contract)).Throws<ObjectDisposedException>();
            await Assert.That(() => resolver.RegisterLazySingleton(static () => new CountingDisposable(), Contract)).Throws<ObjectDisposedException>();
            await Assert.That(() => resolver.Register(static () => new CountingDisposable(), Contract)).Throws<ObjectDisposedException>();
            await Assert.That(() => resolver.Register<IViewModelOne, ViewModelOne>(Contract)).Throws<ObjectDisposedException>();
        }
    }

    /// <summary>A disposed resolver must report no registrations, with or without a contract.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task HasRegistrationAfterDisposeReturnsFalse()
    {
        var resolver = new SimpleInjectorDependencyResolver(new Container(), new());
        resolver.Register<IViewModelOne, ViewModelOne>();

        resolver.Dispose();

        using (Assert.Multiple())
        {
            await Assert.That(resolver.HasRegistration(TestType.Erase(typeof(IViewModelOne)))).IsFalse();
            await Assert.That(resolver.HasRegistration<IViewModelOne>()).IsFalse();
        }
    }

    /// <summary>A contract service whose Dispose throws must not stop the others from being released.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task DisposeReleasesEveryContractServiceWhenOneThrows()
    {
        var first = new CountingDisposable();
        var last = new CountingDisposable();
        var resolver = new SimpleInjectorDependencyResolver(new Container(), new());
        resolver.RegisterConstant(first, Contract);

        // A caller-supplied dispose action that fails, the way a constant wrapping a broken resource would.
        resolver.RegisterConstant(new ActionDisposable(static () => throw new InvalidOperationException("Dispose failed.")), Contract);
        resolver.RegisterConstant(last, Contract);

        await Assert.That(resolver.Dispose).ThrowsNothing();

        using (Assert.Multiple())
        {
            await Assert.That(first.DisposeCount).IsEqualTo(1);
            await Assert.That(last.DisposeCount).IsEqualTo(1);
        }
    }

    /// <summary>A contract lazy singleton created while the resolver is being disposed must be released, not handed out.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    /// <remarks>The factory disposes the resolver itself, which reproduces a resolution racing with disposal.</remarks>
    [Test]
    public async Task LazySingletonCreatedDuringDisposeIsReleasedAndNotReturned()
    {
        var service = new CountingDisposable();
        var resolver = new SimpleInjectorDependencyResolver(new Container(), new());
        resolver.RegisterLazySingleton(
            () =>
            {
                resolver.Dispose();
                return service;
            },
            Contract);

        await Assert.That(() => resolver.GetService<CountingDisposable>(Contract)).Throws<ObjectDisposedException>();
        await Assert.That(service.DisposeCount).IsEqualTo(1);
    }

    /// <summary>A disposable service that counts how many times it was disposed.</summary>
    private sealed class CountingDisposable : IDisposable
    {
        /// <summary>Gets the number of times <see cref="Dispose"/> ran.</summary>
        public int DisposeCount { get; private set; }

        /// <inheritdoc />
        public void Dispose() => DisposeCount++;
    }
}
