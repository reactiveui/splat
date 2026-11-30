// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace Splat;

/// <summary>Provides extension methods for converting between SplatColor and XAML color types such as Color and SolidColorBrush.</summary>
/// <remarks>These methods enable seamless interoperability between SplatColor and XAML color representations,
/// allowing for easy conversion when working with different UI frameworks. All methods are static and can be called as
/// extension methods on the relevant types.</remarks>
public static class SplatColorExtensions
{
    /// <summary>Extension methods for the <see cref="Color"/>.</summary>
    /// <param name="value">The color to convert.</param>
    extension(Color value)
    {
        /// <summary>Converts a <see cref="Color"/> into the XAML <see cref="SplatColor"/>.</summary>
        /// <returns>The <see cref="SplatColor"/> generated.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SplatColor FromNative() => SplatColor.FromArgb(value.A, value.R, value.G, value.B);
    }

    /// <summary>Extension methods for the <see cref="SplatColor"/>.</summary>
    /// <param name="value">The color to convert.</param>
    extension(SplatColor value)
    {
        /// <summary>Converts a <see cref="SplatColor"/> into the XAML <see cref="Color"/>.</summary>
        /// <returns>The <see cref="Color"/> generated.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Color ToNative() => Color.FromArgb(value.A, value.R, value.G, value.B);

        /// <summary>Converts a <see cref="SplatColor"/> into the XAML <see cref="SolidColorBrush"/>.</summary>
        /// <returns>The <see cref="SolidColorBrush"/> generated.</returns>
        public SolidColorBrush ToNativeBrush()
        {
            var ret = new SolidColorBrush(value.ToNative());
            ret.Freeze();
            return ret;
        }
    }
}
