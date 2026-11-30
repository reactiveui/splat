// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Splat.Common.Test;

namespace Splat.Builder.Tests;

/// <summary>Checks the application order and target of mixed builder registrations.</summary>
public partial class AppBuilderTests
{
    /// <summary>Checks that applying a module registers immediately with the active locator.</summary>
    /// <returns>A task that completes after sampling registration values.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ApplyRegistersImmediatelyWithTheCurrentLocator() =>
        Gen.String.SampleAsync(
            static async value =>
            {
                using var locator = new AppLocatorScope();
                var module = new RegistrationAction(resolver => resolver.RegisterConstant(value));

                module.Apply();

                await Assert.That(AppLocator.Current.GetService<string>()).IsEqualTo(value);
            },
            threads: 1);

    /// <summary>Checks registration insertion order, target selection and one-time build behavior.</summary>
    /// <returns>A task that completes after sampling builder operations.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ModulesAndActionsApplyInOrderOnlyOnce() =>
        Gen.Select(Gen.Bool.Array[1, 20], Gen.Int[0, 20], Gen.Bool).SampleAsync(
        static async sample =>
        {
            var (moduleFlags, index, redirect) = sample;
            using var locator = new AppLocatorScope();
            AppBuilder.ResetBuilderStateForTests();
            using var configured = new ModernDependencyResolver();
            var builder = new AppBuilder(configured, configured);
            var redirectAt = index % (moduleFlags.Length + 1);
            var target = redirect ? AppLocator.CurrentMutable : configured;
            var observations = new List<(int Position, IMutableDependencyResolver Resolver)>();
            for (var position = 0; position <= moduleFlags.Length; position++)
            {
                if (redirect && position == redirectAt)
                {
                    _ = builder.UseCurrentSplatLocator();
                }

                if (position == moduleFlags.Length)
                {
                    break;
                }

                var capturedPosition = position;
                var module = new RegistrationAction(resolver => observations.Add((capturedPosition, resolver)));
                _ = moduleFlags[position] ? builder.UsingModule(module) : builder.WithCustomRegistration(module.Configure);
            }

            await Assert.That(AppBuilder.UsingBuilder).IsTrue();
            await Assert.That(observations).IsEmpty();
            await Assert.That(builder.Build()).IsSameReferenceAs(builder);
            await Assert.That(builder.Build()).IsSameReferenceAs(builder);
            var other = new AppBuilder(configured);
            _ = other.WithCustomRegistration(resolver => observations.Add((-1, resolver)));
            await Assert.That(other.Build()).IsSameReferenceAs(other);

            await Assert.That(observations.SequenceEqual(Enumerable.Range(0, moduleFlags.Length).Select(position => (position, target)))).IsTrue();
            await Assert.That(builder.Current).IsSameReferenceAs(redirect ? AppLocator.Current : configured);
            await Assert.That(AppBuilder.HasBeenBuilt).IsTrue();
        },
        threads: 1);

    /// <summary>Records the resolver which received a module registration.</summary>
    /// <param name="configure">The operation to apply.</param>
    private sealed class RegistrationAction(Action<IMutableDependencyResolver> configure) : IModule
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Configure(IMutableDependencyResolver resolver) => configure(resolver);
    }
}
