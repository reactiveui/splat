// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests.Colors;

/// <summary>Tests the known-color forward and reverse indexes.</summary>
public sealed class KnownColorsTests
{
    /// <summary>Checks that removing the most recent match does not hide other entries with that ARGB.</summary>
    /// <returns>A task that completes after sampling index updates.</returns>
    [Test]
    [NotInParallel]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task UpdatingOneAliasDoesNotHideAnother() =>
        Gen.Select(Gen.UInt[0x01000000, 0x02ffffff], Gen.Bool).SampleAsync(
        static async sample =>
        {
            var (argb, blueFirst) = sample;
            KnownColor[] aliases = blueFirst ? [KnownColor.Blue, KnownColor.Red, KnownColor.Aqua] : [KnownColor.Red, KnownColor.Blue, KnownColor.Aqua];
            var original = aliases.Select(KnownColors.GetArgb).ToArray();
            var packed = SplatColor.FromArgb(argb);
            try
            {
                foreach (var alias in aliases)
                {
                    KnownColors.Update((int)alias, (int)argb);
                    await Assert.That(KnownColors.FindColorMatch(packed).ToKnownColor()).IsEqualTo(alias);
                }

                await Assert.That(KnownColors.FindColorMatch(SplatColor.FromArgb(original[^1])).ToKnownColor()).IsEqualTo(KnownColor.Cyan);
                for (var index = aliases.Length - 1; index > 0; index--)
                {
                    KnownColors.Update((int)aliases[index], (int)original[index]);
                    await Assert.That(KnownColors.FindColorMatch(packed).ToKnownColor()).IsEqualTo(aliases[index - 1]);
                }
            }
            finally
            {
                for (var index = 0; index < aliases.Length; index++)
                {
                    KnownColors.Update((int)aliases[index], (int)original[index]);
                }
            }
        },
        threads: 1);

    /// <summary>Checks index membership and rejects names outside the known-color table.</summary>
    /// <returns>A task that completes after sampling ARGB and name lookups.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task LookupTablesAgreeOnMembership() =>
        Gen.Select(Gen.UInt, Gen.Short, Gen.Int[1, KnownColors.ArgbValueCount - 1]).SampleAsync(static async sample =>
        {
            var (argb, index, known) = sample;
            var match = KnownColors.FindColorMatch(SplatColor.FromArgb(argb));
            await Assert.That(match.IsEmpty).IsEqualTo(KnownColors.IndexOfArgb(argb) < 0);
            await Assert.That(KnownColors.FindColorMatch(SplatColor.FromKnownColor((KnownColor)known)).IsKnownColor).IsTrue();
            await Assert.That(KnownColors.GetName(index)).IsEqualTo(index is >= 0 and <= (short)KnownColor.MenuHighlight ? ((KnownColor)index).ToString() : string.Empty);
        });
}
