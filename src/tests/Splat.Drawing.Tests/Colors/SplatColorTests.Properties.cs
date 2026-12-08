// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

using Splat.Common.Test;

namespace Splat.Tests.Colors;

/// <summary>Tests the invariants of color values and conversions.</summary>
public partial class SplatColorTests
{
    /// <summary>The first hue that wraps to red.</summary>
    private const int FullTurn = 360;

    /// <summary>The largest sum of the two channels used for brightness.</summary>
    private const float BrightnessDivisor = 2F * byte.MaxValue;

    /// <summary>Allows for float rounding in the brightness calculation.</summary>
    private const float BrightnessTolerance = 0.000001F;

    /// <summary>Checks that equal channel values remain equal as dictionary keys, regardless of their source.</summary>
    /// <returns>A task that completes after sampling colors.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task EqualColorsHaveEqualHashes() =>
        Gen.Select(Gen.UInt, Gen.OneOf(Enum.GetValues<KnownColor>()), Gen.Short).SampleAsync(static async sample =>
        {
            var (argb, known, index) = sample;
            var colors = new[]
            {
                SplatColor.FromArgb(argb), SplatColor.FromKnownColor(known), SplatColor.FromKnownColor((KnownColor)index),
                SplatColor.FromKnownColor(KnownColor.Aqua), SplatColor.FromKnownColor(KnownColor.Cyan), SplatColor.Empty,
            };

            foreach (var color in colors)
            {
                var roundTrip = SplatColor.FromArgb(color.ToArgb());
                await Assert.That(color.Equals((object)color)).IsTrue();
                await Assert.That(color.Equals((object)argb)).IsFalse();
                await Assert.That(roundTrip.Equals(color)).IsTrue();
                await Assert.That(color.GetHashCode()).IsEqualTo(roundTrip.GetHashCode());
            }

            var equals = colors[0].ToArgb() == colors[1].ToArgb();
            await Assert.That(colors[0] == colors[1]).IsEqualTo(equals);
            await Assert.That(colors[0] != colors[1]).IsEqualTo(!equals);
            await Assert.That(SplatColor.Empty.ToString()).IsEqualTo("SplatColor [Empty]");
        });

    /// <summary>Checks packed and component conversions, canonical names, and the HSL ranges.</summary>
    /// <returns>A task that completes after sampling colors.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task ChannelsRoundTripAndDefineBrightness() =>
        Gen.Select(Gen.UInt, Gen.Int[1, KnownColors.ArgbValueCount - 1], Gen.Byte).SampleAsync(static async sample =>
        {
            var (argb, index, gray) = sample;
            var known = (KnownColor)index;
            var color = SplatColor.FromArgb(argb);
            var fromChannels = SplatColor.FromArgb((byte)(argb >> 24), (byte)(argb >> 16), (byte)(argb >> 8), (byte)argb);
            var min = Math.Min(color.R, Math.Min(color.G, color.B));
            var max = Math.Max(color.R, Math.Max(color.G, color.B));
            var grayscale = SplatColor.FromArgb(gray, gray, gray);
            var named = SplatColor.FromName(known.ToString().ToLowerInvariant());
            var canonicalIndex = KnownColors.IndexOfArgb(KnownColors.GetArgb(known));

            await Assert.That(color.ToArgb()).IsEqualTo(argb);
            await Assert.That((color.A, color.R, color.G, color.B)).IsEqualTo(((byte)(argb >> 24), (byte)(argb >> 16), (byte)(argb >> 8), (byte)argb));
            await Assert.That(fromChannels).IsEqualTo(color);
            await Assert.That(color.IsKnownColor).IsEqualTo(KnownColors.IndexOfArgb(argb) > 0);
            await Assert.That(SplatColor.FromArgb(named.ToArgb()).ToKnownColor()).IsEqualTo((KnownColor)canonicalIndex);
            await Assert.That(named.Name).IsEqualTo(known.ToString());
            await Assert.That(SplatColor.FromArgb(gray, color).ToArgb()).IsEqualTo(((uint)gray << 24) | (argb & 0xffffff));
            await Assert.That(color.GetHue() is >= 0 and < FullTurn).IsTrue();
            await Assert.That(color.GetSaturation() is >= 0 and <= 1).IsTrue();
            await Assert.That(Math.Abs(color.GetBrightness() - ((max + min) / BrightnessDivisor))).IsLessThan(BrightnessTolerance);
            await Assert.That(grayscale.GetHue()).IsEqualTo(0F);
            await Assert.That(grayscale.GetSaturation()).IsEqualTo(0F);
        });

    /// <summary>Checks that a red-dominant color with equal green and blue channels has a hue of zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetHueWithEqualGreenAndBlueReturnsZero() =>
        await Assert.That(SplatColor.FromArgb(0x01965353U).GetHue()).IsEqualTo(0F);

    /// <summary>Checks that parsing names does not depend on an application logger, even for malformed names.</summary>
    /// <returns>A task that completes after sampling names.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task UnknownNamesDoNotRequireLogging() =>
        Gen.String.Null().SampleAsync(static async name =>
        {
            string?[] names = [name, null, " ", "5", "-1", "Red, Blue", "\u2603"];
            foreach (var candidate in names)
            {
                var color = SplatColor.FromName(NullArgument.Of(candidate));
                await Assert.That(color.Name).IsNotNull();
                await Assert.That(color.ToString()).IsNotEmpty();
            }
        });

    /// <summary>Checks the rejected channel is identified, including integer extremes.</summary>
    /// <returns>A task that completes after sampling invalid channels.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task InvalidChannelsIdentifyTheComponent() =>
        Gen.Select(Gen.Int[0, 3], Gen.OneOf(Gen.Int[int.MinValue, -1], Gen.Int[256, int.MaxValue]), Gen.Byte)
            .SampleAsync(static async sample =>
            {
                var (component, invalid, valid) = sample;
                int[] channels = [valid, valid, valid, valid];
                string[] names = ["alpha", "red", "green", "blue"];
                channels[component] = invalid;
                var exception = await Assert.That(() => SplatColor.FromArgb(channels[0], channels[1], channels[2], channels[3])).Throws<ArgumentException>();
                await Assert.That(exception?.Message ?? string.Empty).Contains(names[component]);
            });
}
