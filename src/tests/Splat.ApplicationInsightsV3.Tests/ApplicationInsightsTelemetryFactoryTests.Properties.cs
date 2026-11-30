// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests.ApplicationPerformanceMonitoring;

/// <summary>Checks the metadata emitted for root, child, exception and navigation events.</summary>
public sealed partial class ApplicationInsightsTelemetryFactoryTests
{
    /// <summary>Checks the exact properties shared by feature events and exceptions, plus the navigation shape.</summary>
    /// <returns>A task that completes after sampling names and references.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task EventPropertiesMatchTheFeatureGraph() =>
        Gen.Select(Gen.String, Gen.Byte.Array[16, 16], Gen.Byte.Array[16, 16], Gen.Bool).SampleAsync(static async sample =>
        {
            var (name, referenceBytes, parentBytes, isRoot) = sample;
            var reference = new Guid(referenceBytes);
            var parent = isRoot ? Guid.Empty : new Guid(parentBytes);
            var feature = ApplicationInsightsTelemetryFactory.CreateFeatureUsageEvent("feature", name, reference, parent);
            var exception = ApplicationInsightsTelemetryFactory.CreateExceptionTelemetry(new InvalidOperationException(name), name, reference, parent);
            var view = ApplicationInsightsTelemetryFactory.CreateViewNavigationEvent(name);

            await Assert.That(feature.Name).IsEqualTo("feature");
            await Assert.That(view.Name).IsEqualTo("PageView");
            await Assert.That(view.Properties.Count).IsEqualTo(1);
            await Assert.That(view.Properties[NamePropertyName]).IsEqualTo(name);
            foreach (var properties in new[] { feature.Properties, exception.Properties })
            {
                await Assert.That(properties[NamePropertyName]).IsEqualTo(name);
                await Assert.That(properties[ReferencePropertyName]).IsEqualTo(reference.ToString());
                var hasParent = properties.TryGetValue(ParentReferencePropertyName, out var parentValue);
                await Assert.That(hasParent).IsEqualTo(parent != Guid.Empty);
                await Assert.That(parentValue).IsEqualTo(parent == Guid.Empty ? null : parent.ToString());
            }
        });
}
