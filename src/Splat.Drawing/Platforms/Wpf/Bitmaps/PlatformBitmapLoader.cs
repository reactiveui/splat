// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Packaging;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Splat;

/// <summary>Provides methods for loading and creating bitmap images from streams and resources on the current platform.</summary>
/// <remarks>This class implements the IBitmapLoader interface to support platform-specific bitmap loading and
/// creation. It enables loading bitmaps from data streams or resource identifiers, with optional resizing. All methods
/// are thread-safe and return bitmaps suitable for use in platform graphics APIs.</remarks>
public class PlatformBitmapLoader : IBitmapLoader
{
    /// <summary>The default screen DPI used when creating a blank writeable bitmap.</summary>
    private const double DefaultDpi = 96;

    /// <summary>The message reported when a resource name could reach outside the application and the local disk.</summary>
    private const string ResourceSourceMessage = "The source must be a relative application resource, a pack://application URI or a local file.";

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<IBitmap?> Load(Stream sourceStream, float? desiredWidth, float? desiredHeight) =>
        Task.Run<IBitmap?>(() =>
        {
            var sourceSize = ReadPixelSize(sourceStream);
            var ret = new BitmapImage();

            WithInit(ret, source =>
            {
                ApplyDecodeSize(source, sourceSize, desiredWidth, desiredHeight);

                source.StreamSource = sourceStream;
                source.CacheOption = BitmapCacheOption.OnLoad;
            });

            return new BitmapSourceBitmap(ret);
        });

    /// <inheritdoc />
    /// <exception cref="ArgumentException">Thrown when <paramref name="source"/> names something other than an application resource or a local file.</exception>
    /// <remarks>
    /// The source may be a relative application resource, a <c>pack://application:,,,/</c> URI or a local file. Anything
    /// that could reach the network - HTTP, FTP, a UNC share or a site-of-origin pack URI - is rejected.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task<IBitmap?> LoadFromResource(string source, float? desiredWidth, float? desiredHeight) =>
        Task.Run<IBitmap?>(() =>
        {
            var uri = ParseResourceUri(source);
            var sourceSize = ReadPixelSize(uri);
            var ret = new BitmapImage();

            WithInit(ret, x =>
            {
                ApplyDecodeSize(x, sourceSize, desiredWidth, desiredHeight);

                // This has to precede the source: without it the image is fetched on demand and the source is held
                // open, which keeps a lock on the file the caller named for as long as the bitmap lives.
                x.CacheOption = BitmapCacheOption.OnLoad;

                x.UriSource = uri;
            });

            return new BitmapSourceBitmap(ret);
        });

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IBitmap Create(float width, float height) =>
        /*
         * Taken from MSDN:
         *
         * The preferred values for pixelFormat are Bgr32 and Pbgra32.
         * These formats are natively supported and do not require a format conversion.
         * Other pixelFormat values require a format conversion for each frame update, which reduces performance.
         */
        new BitmapSourceBitmap(new WriteableBitmap((int)width, (int)height, DefaultDpi, DefaultDpi, PixelFormats.Pbgra32, null));

    /// <summary>Determines which single decode dimension reproduces the requested size without distorting the image.</summary>
    /// <param name="sourceSize">The pixel dimensions of the source image, or <see langword="null"/> when they could not be read.</param>
    /// <param name="desiredWidth">The requested width, or <see langword="null"/> when the caller did not constrain it.</param>
    /// <param name="desiredHeight">The requested height, or <see langword="null"/> when the caller did not constrain it.</param>
    /// <returns>The width and height to decode at, at most one of which is non-zero; zero means "derive from the other".</returns>
    /// <remarks>
    /// The imaging layer preserves the aspect ratio when exactly one of the decode dimensions is set, and stretches
    /// the image to fit when both are. Requesting both therefore has to be expressed as the one dimension that binds:
    /// whichever produces the smaller scale factor fits the whole image inside the requested box.
    /// </remarks>
    internal static (int Width, int Height) ChooseDecodeSize((int Width, int Height)? sourceSize, float? desiredWidth, float? desiredHeight)
    {
        var width = desiredWidth is null ? 0 : Math.Max(1, (int)desiredWidth.Value);
        var height = desiredHeight is null ? 0 : Math.Max(1, (int)desiredHeight.Value);

        if (width == 0 || height == 0)
        {
            return (width, height);
        }

        // Without the source dimensions there is no way to tell which constraint binds, so honour the width and
        // let the height follow rather than stretching to both.
        if (sourceSize is not { Width: > 0, Height: > 0 } source)
        {
            return (width, 0);
        }

        return (double)width / source.Width <= (double)height / source.Height
            ? (width, 0)
            : (0, height);
    }

    /// <summary>Parses a resource name, accepting only sources that stay inside the application or on the local disk.</summary>
    /// <param name="source">The resource name the caller supplied.</param>
    /// <returns>The parsed resource identifier.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="source"/> is empty or names a source that could reach the network.</exception>
    /// <remarks>
    /// <see cref="BitmapImage.UriSource"/> fetches any URI it is given, including HTTP and UNC shares, so a resource
    /// name taken from a less trusted place could otherwise make the application send network requests.
    /// </remarks>
    internal static Uri ParseResourceUri(string source)
    {
        ArgumentExceptionHelper.ThrowIfNullOrWhiteSpace(source);

        // Reading the scheme name runs PackUriHelper's static constructor, which registers the pack URI parser.
        var applicationPackPrefix = $"{PackUriHelper.UriSchemePack}://application:,,,/";

        if (!Uri.TryCreate(source, UriKind.RelativeOrAbsolute, out var uri))
        {
            throw new ArgumentException(ResourceSourceMessage, nameof(source));
        }

        if (!uri.IsAbsoluteUri
            || (uri.IsFile && !uri.IsUnc)
            || source.StartsWith(applicationPackPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return uri;
        }

        throw new ArgumentException(ResourceSourceMessage, nameof(source));
    }

    /// <summary>Reads the pixel dimensions from an image stream without decoding its pixels, restoring the position.</summary>
    /// <param name="sourceStream">The stream to inspect.</param>
    /// <returns>The source dimensions, or <see langword="null"/> when the stream cannot be inspected.</returns>
    internal static (int Width, int Height)? ReadPixelSize(Stream sourceStream)
    {
        if (!sourceStream.CanSeek)
        {
            return null;
        }

        var origin = sourceStream.Position;
        try
        {
            var decoder = BitmapDecoder.Create(sourceStream, BitmapCreateOptions.DelayCreation, BitmapCacheOption.None);
            return ReadFirstFrameSize(decoder);
        }
        catch (NotSupportedException)
        {
            // The codec could not read a header it will also reject during the real decode; let that path report it.
            return null;
        }
        catch (FileFormatException)
        {
            return null;
        }
        finally
        {
            sourceStream.Position = origin;
        }
    }

    /// <summary>Reads the pixel dimensions from an image resource without decoding its pixels.</summary>
    /// <param name="source">The resource to inspect.</param>
    /// <returns>The source dimensions, or <see langword="null"/> when the resource cannot be inspected.</returns>
    /// <remarks>
    /// Only a file is measured, and through a stream this method owns and closes. Handing the resource identifier
    /// straight to a decoder leaves it holding the file open, which would lock whatever the caller named. A resource
    /// that is not a file reports no size, and the caller then constrains the decode by width alone, which still
    /// preserves the proportions.
    /// </remarks>
    internal static (int Width, int Height)? ReadPixelSize(Uri source)
    {
        if (!source.IsAbsoluteUri || !source.IsFile)
        {
            return null;
        }

        try
        {
            using var stream = File.OpenRead(source.LocalPath);
            return ReadPixelSize(stream);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            // Unreadable for any reason is the same answer: leave it unmeasured and let the decode report it.
            return null;
        }
    }

    /// <summary>Applies the chosen decode dimension to the bitmap being initialized.</summary>
    /// <param name="target">The bitmap image to configure.</param>
    /// <param name="sourceSize">The pixel dimensions of the source image, or <see langword="null"/> when they could not be read.</param>
    /// <param name="desiredWidth">The requested width, or <see langword="null"/> when the caller did not constrain it.</param>
    /// <param name="desiredHeight">The requested height, or <see langword="null"/> when the caller did not constrain it.</param>
    private static void ApplyDecodeSize(BitmapImage target, (int Width, int Height)? sourceSize, float? desiredWidth, float? desiredHeight)
    {
        var (width, height) = ChooseDecodeSize(sourceSize, desiredWidth, desiredHeight);

        if (width > 0)
        {
            target.DecodePixelWidth = width;
            return;
        }

        if (height <= 0)
        {
            return;
        }

        target.DecodePixelHeight = height;
    }

    /// <summary>Reads the pixel dimensions of a decoder's first frame.</summary>
    /// <param name="decoder">The decoder to read from.</param>
    /// <returns>The first frame's dimensions.</returns>
    /// <remarks>
    /// A decoder that was created successfully always carries a frame; anything malformed enough to produce none
    /// fails in <see cref="BitmapDecoder.Create(Uri, BitmapCreateOptions, BitmapCacheOption)"/> or when the frames are
    /// first touched, which the callers already treat as an unreadable header.
    /// </remarks>
    private static (int Width, int Height) ReadFirstFrameSize(BitmapDecoder decoder)
    {
        var frame = decoder.Frames[0];
        return (frame.PixelWidth, frame.PixelHeight);
    }

    /// <summary>Runs the supplied initialization block on a <see cref="BitmapImage"/> between <c>BeginInit</c> and <c>EndInit</c>.</summary>
    /// <param name="source">The bitmap image to initialize.</param>
    /// <param name="block">The initialization actions to apply to <paramref name="source"/>.</param>
    private static void WithInit(BitmapImage source, Action<BitmapImage> block)
    {
        source.BeginInit();
        block(source);
        source.EndInit();

        FreezeIfPossible(source);
    }

    /// <summary>Makes the bitmap cross-thread usable when it is in a state that allows it.</summary>
    /// <param name="source">The bitmap to freeze.</param>
    /// <remarks>
    /// Both callers load the image up front, which leaves it freezable; the guard only matters for a source still
    /// being fetched, which neither of them produces.
    /// </remarks>
    [ExcludeFromCodeCoverage]
    private static void FreezeIfPossible(BitmapImage source)
    {
        if (!source.CanFreeze)
        {
            return;
        }

        source.Freeze();
    }
}
