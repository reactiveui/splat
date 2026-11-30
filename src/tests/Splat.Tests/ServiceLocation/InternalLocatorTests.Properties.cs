// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Splat.Common.Test;

namespace Splat.Tests.ServiceLocation;

/// <summary>Compares nested resolver changes with a stack and notification count model.</summary>
public sealed partial class InternalLocatorTests
{
    /// <summary>Checks flow and process-wide suppression when scopes are entered, replaced and left.</summary>
    /// <returns>A task that completes after sampling nested scope sequences.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task NotificationsFollowTheActiveScopeStack() =>
        Gen.Select(Gen.Bool, Gen.Bool).Array[1, 12].SampleAsync(
        static async entries =>
        {
            using var isolation = new InternalLocatorScope();
            var locator = isolation.Locator;
            using var first = new ModernDependencyResolver();
            using var replacement = new ModernDependencyResolver();
            using var process = new ModernDependencyResolver();
            var calls = 0;
            var subscription = AppLocator.RegisterResolverCallbackChanged(() => calls++);
            using var cleanup = subscription;
            var expectedCalls = 1;
            var scopes = new Stack<(IDisposable Handle, bool Suppressed)>(entries.Length);
            try
            {
                foreach (var (suppress, global) in entries)
                {
                    var parentSuppressed = scopes.TryPeek(out var parent) && parent.Suppressed;
                    using var globalSuppression = global ? locator.SuppressResolverCallbackChangedNotifications() : null;
                    var handle = first.WithResolver(suppress);
                    var scopeSuppressed = parentSuppressed || suppress;
                    scopes.Push((handle, scopeSuppressed));

                    const int EnterAndReplaceNotifications = 2;
                    expectedCalls += scopeSuppressed || global ? 0 : EnterAndReplaceNotifications;
                    AppLocator.SetLocator(replacement);
                    locator.Internal = process;

                    await Assert.That(locator.Current).IsSameReferenceAs(replacement);
                    await Assert.That(AppLocator.Current).IsSameReferenceAs(replacement);
                    await Assert.That(locator.AreResolverCallbackChangedNotificationsEnabled()).IsEqualTo(!scopeSuppressed && !global);
                    await Assert.That(calls).IsEqualTo(expectedCalls);
                }

                for (var index = entries.Length - 1; index >= 0; index--)
                {
                    var (handle, _) = scopes.Pop();
                    var (suppress, global) = entries[index];
                    using var globalSuppression = global ? locator.SuppressResolverCallbackChangedNotifications() : null;
                    handle.Dispose();
                    handle.Dispose();
                    var parentSuppressed = scopes.TryPeek(out var parent) && parent.Suppressed;
                    expectedCalls += suppress || global || parentSuppressed ? 0 : 1;
                    await Assert.That(locator.Current).IsSameReferenceAs(scopes.Count == 0 ? process : replacement);
                    await Assert.That(locator.AreResolverCallbackChangedNotificationsEnabled()).IsEqualTo(!parentSuppressed && !global);
                    await Assert.That(calls).IsEqualTo(expectedCalls);
                }

                subscription.Dispose();
                AppLocator.SetLocator(process);
                await Assert.That(calls).IsEqualTo(expectedCalls);
            }
            finally
            {
                while (scopes.TryPop(out var scope))
                {
                    scope.Handle.Dispose();
                }
            }
        },
        threads: 1);

    /// <summary>Checks that ending an outer scope cannot replace a live inner scope or restore an ended one.</summary>
    /// <returns>A task that completes after sampling outer and inner suppression flags.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task EndingAnOlderScopeDoesNotRestoreItLater() =>
        Gen.Select(Gen.Bool, Gen.Bool).SampleAsync(
        static async flags =>
        {
            using var isolation = new InternalLocatorScope();
            using var outer = new ModernDependencyResolver();
            using var inner = new ModernDependencyResolver();
            var original = AppLocator.Current;
            var outside = outer.WithResolver(flags.Item1);
            var inside = inner.WithResolver(flags.Item2);
            try
            {
                outside.Dispose();
                await Assert.That(AppLocator.Current).IsSameReferenceAs(inner);
                await Assert.That(isolation.Locator.AreResolverCallbackChangedNotificationsEnabled()).IsEqualTo(!flags.Item2);
            }
            finally
            {
                inside.Dispose();
            }

            await Assert.That(AppLocator.Current).IsSameReferenceAs(original);
        },
        threads: 1);
}
