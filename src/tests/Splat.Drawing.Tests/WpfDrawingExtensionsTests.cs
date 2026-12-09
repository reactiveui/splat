// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
#if !IS_SHARED_NET
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Media.Imaging;

using Splat.Common.Test;

using DrawingColor = System.Drawing.Color;
using DrawingPoint = System.Drawing.Point;
using DrawingPointF = System.Drawing.PointF;
using DrawingRectangle = System.Drawing.Rectangle;
using DrawingRectangleF = System.Drawing.RectangleF;
using DrawingSize = System.Drawing.Size;
using DrawingSizeF = System.Drawing.SizeF;
using WpfColor = System.Windows.Media.Color;
using WpfPixelFormats = System.Windows.Media.PixelFormats;
using WpfPoint = System.Windows.Point;
using WpfRect = System.Windows.Rect;
using WpfSize = System.Windows.Size;

namespace Splat.Tests;

/// <summary>Verifies the conversions between the WPF drawing types and the cross-platform ones.</summary>
public sealed class WpfDrawingExtensionsTests
{
    /// <summary>The alpha channel used by the colour conversions.</summary>
    private const byte Alpha = 0x80;

    /// <summary>The red channel used by the colour conversions.</summary>
    private const byte Red = 0x10;

    /// <summary>The green channel used by the colour conversions.</summary>
    private const byte Green = 0x20;

    /// <summary>The blue channel used by the colour conversions.</summary>
    private const byte Blue = 0x30;

    /// <summary>The X coordinate used by the point and rectangle conversions.</summary>
    private const int X = 3;

    /// <summary>The Y coordinate used by the point and rectangle conversions.</summary>
    private const int Y = 4;

    /// <summary>The width used by the size and rectangle conversions.</summary>
    private const int ShapeWidth = 5;

    /// <summary>The height used by the size and rectangle conversions.</summary>
    private const int ShapeHeight = 6;

    /// <summary>The edge, in pixels, of the bitmap the save tests encode.</summary>
    private const int BitmapEdge = 2;

    /// <summary>The dots-per-inch the saved bitmap is authored at.</summary>
    private const double BitmapDpi = 96;

    /// <summary>The bytes per pixel of the Pbgra32 bitmap the save tests encode.</summary>
    private const int BytesPerPixel = 4;

    /// <summary>The first byte of every PNG file.</summary>
    private const byte PngSignatureStart = 0x89;

    /// <summary>The first byte of every JPEG file.</summary>
    private const byte JpegSignatureStart = 0xFF;

    /// <summary>Verifies a WPF colour becomes the matching <see cref="DrawingColor"/>.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ColorFromNativeKeepsEveryChannel() =>
        await Assert.That(ColorExtensions.FromNative(WpfColor.FromArgb(Alpha, Red, Green, Blue)))
            .IsEqualTo(DrawingColor.FromArgb(Alpha, Red, Green, Blue));

    /// <summary>Verifies a <see cref="DrawingColor"/> becomes the matching WPF colour.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ColorToNativeKeepsEveryChannel() =>
        await Assert.That(ColorExtensions.ToNative(DrawingColor.FromArgb(Alpha, Red, Green, Blue)))
            .IsEqualTo(WpfColor.FromArgb(Alpha, Red, Green, Blue));

    /// <summary>Verifies a <see cref="DrawingColor"/> becomes a frozen brush of the matching colour.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ColorToNativeBrushIsFrozenWithTheColor()
    {
        var brush = ColorExtensions.ToNativeBrush(DrawingColor.FromArgb(Alpha, Red, Green, Blue));

        using (Assert.Multiple())
        {
            await Assert.That(brush.IsFrozen).IsTrue();
            await Assert.That(brush.Color).IsEqualTo(WpfColor.FromArgb(Alpha, Red, Green, Blue));
        }
    }

    /// <summary>Verifies a WPF colour becomes the matching <see cref="SplatColor"/>.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SplatColorFromNativeKeepsEveryChannel()
    {
        var color = SplatColorExtensions.FromNative(WpfColor.FromArgb(Alpha, Red, Green, Blue));

        using (Assert.Multiple())
        {
            await Assert.That(color.A).IsEqualTo(Alpha);
            await Assert.That(color.R).IsEqualTo(Red);
            await Assert.That(color.G).IsEqualTo(Green);
            await Assert.That(color.B).IsEqualTo(Blue);
        }
    }

    /// <summary>Verifies a <see cref="SplatColor"/> becomes the matching WPF colour.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SplatColorToNativeKeepsEveryChannel() =>
        await Assert.That(SplatColorExtensions.ToNative(SplatColor.FromArgb(Alpha, Red, Green, Blue)))
            .IsEqualTo(WpfColor.FromArgb(Alpha, Red, Green, Blue));

    /// <summary>Verifies a <see cref="SplatColor"/> becomes a frozen brush of the matching colour.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SplatColorToNativeBrushIsFrozenWithTheColor()
    {
        var brush = SplatColorExtensions.ToNativeBrush(SplatColor.FromArgb(Alpha, Red, Green, Blue));

        using (Assert.Multiple())
        {
            await Assert.That(brush.IsFrozen).IsTrue();
            await Assert.That(brush.Color).IsEqualTo(WpfColor.FromArgb(Alpha, Red, Green, Blue));
        }
    }

    /// <summary>Verifies points convert both ways without moving.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task PointConversionsKeepTheCoordinates()
    {
        WpfPoint native = new(X, Y);
        DrawingPoint point = new(X, Y);
        DrawingPointF pointF = new(X, Y);

        using (Assert.Multiple())
        {
            await Assert.That(PointExtensions.FromNative(native)).IsEqualTo(pointF);
            await Assert.That(PointExtensions.ToNative(point)).IsEqualTo(native);
            await Assert.That(PointExtensions.ToNative(pointF)).IsEqualTo(native);
        }
    }

    /// <summary>Verifies rectangles convert both ways without moving or resizing.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task RectConversionsKeepTheBounds()
    {
        WpfRect native = new(X, Y, ShapeWidth, ShapeHeight);
        DrawingRectangle rectangle = new(X, Y, ShapeWidth, ShapeHeight);
        DrawingRectangleF rectangleF = new(X, Y, ShapeWidth, ShapeHeight);

        using (Assert.Multiple())
        {
            await Assert.That(RectExtensions.FromNative(native)).IsEqualTo(rectangleF);
            await Assert.That(RectExtensions.ToNative(rectangle)).IsEqualTo(native);
            await Assert.That(RectExtensions.ToNative(rectangleF)).IsEqualTo(native);
        }
    }

    /// <summary>Verifies sizes convert both ways without resizing.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SizeConversionsKeepTheDimensions()
    {
        WpfSize native = new(ShapeWidth, ShapeHeight);
        DrawingSize size = new(ShapeWidth, ShapeHeight);
        DrawingSizeF sizeF = new(ShapeWidth, ShapeHeight);

        using (Assert.Multiple())
        {
            await Assert.That(SizeExtensions.FromNative(native)).IsEqualTo(sizeF);
            await Assert.That(SizeExtensions.ToNative(size)).IsEqualTo(native);
            await Assert.That(SizeExtensions.ToNative(sizeF)).IsEqualTo(native);
        }
    }

    /// <summary>Verifies a wrapped bitmap hands back the very source it wraps.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task BitmapToNativeReturnsTheWrappedSource()
    {
        var source = CreateFrozenSource();
        using var bitmap = BitmapMixins.FromNative(source);

        await Assert.That(BitmapMixins.ToNative(bitmap)).IsSameReferenceAs(source);
    }

    /// <summary>Verifies a released bitmap says so rather than handing out a stale source.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task BitmapToNativeAfterDisposeThrows()
    {
        var bitmap = BitmapMixins.FromNative(CreateFrozenSource());
        bitmap.Dispose();

        await Assert.That(() => BitmapMixins.ToNative(bitmap)).Throws<InvalidOperationException>();
    }

    /// <summary>Verifies a bitmap has to be supplied.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task BitmapToNativeWithoutABitmapThrows() =>
        await Assert.That(static () => BitmapMixins.ToNative(NullArgument.Of<IBitmap>(null))).Throws<ArgumentNullException>();

    /// <summary>Verifies a bitmap from a different loader is rejected rather than reinterpreted.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task BitmapToNativeWithAForeignBitmapThrows()
    {
        using var bitmap = new ForeignBitmap();

        await Assert.That(() => BitmapMixins.ToNative(bitmap)).Throws<InvalidCastException>();
    }

    /// <summary>Verifies a bitmap saves in the format asked for.</summary>
    /// <param name="format">The format to save in.</param>
    /// <param name="signatureStart">The first byte every file of that format starts with.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Arguments(CompressedBitmapFormat.Png, PngSignatureStart)]
    [Arguments(CompressedBitmapFormat.Jpeg, JpegSignatureStart)]
    public async Task SaveWritesTheRequestedFormat(CompressedBitmapFormat format, byte signatureStart)
    {
        using var bitmap = BitmapMixins.FromNative(CreateFrozenSource());
        await using var target = new MemoryStream();

        await bitmap.Save(format, 1F, target);

        var bytes = target.ToArray();
        await Assert.That(bytes.Length).IsGreaterThan(0);
        await Assert.That(bytes[0]).IsEqualTo(signatureStart);
    }

    /// <summary>Verifies saving needs a stream to write to.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task SaveWithoutATargetThrows()
    {
        using var bitmap = BitmapMixins.FromNative(CreateFrozenSource());

        await Assert.That(() => bitmap.Save(CompressedBitmapFormat.Png, 1F, NullArgument.Of<Stream>(null))).Throws<ArgumentNullException>();
    }

    /// <summary>Creates a small frozen bitmap, which any thread may read, so the save on the thread pool can encode it.</summary>
    /// <returns>The frozen bitmap.</returns>
    private static BitmapSource CreateFrozenSource()
    {
        const int stride = BitmapEdge * BytesPerPixel;
        var source = BitmapSource.Create(
            BitmapEdge,
            BitmapEdge,
            BitmapDpi,
            BitmapDpi,
            WpfPixelFormats.Pbgra32,
            null,
            new byte[stride * BitmapEdge],
            stride);
        source.Freeze();
        return source;
    }

    /// <summary>An <see cref="IBitmap"/> from somewhere other than the WPF loader.</summary>
    private sealed class ForeignBitmap : IBitmap
    {
        /// <inheritdoc />
        public float Width => 0;

        /// <inheritdoc />
        public float Height => 0;

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Task Save(CompressedBitmapFormat format, float quality, Stream target) => Task.CompletedTask;

        /// <inheritdoc />
        public void Dispose()
        {
        }
    }
}
#endif
