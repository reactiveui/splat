// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
#if !IS_SHARED_NET
namespace Splat.Tests;

/// <summary>Verifies the WPF loader only accepts resource names that stay inside the application or on the local disk.</summary>
public sealed class PlatformBitmapLoaderResourceUriTests
{
    /// <summary>Verifies application resources and local files are accepted.</summary>
    /// <param name="source">The resource name to parse.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Arguments("Images/icon.png")]
    [Arguments("/Images/icon.png")]
    [Arguments("pack://application:,,,/Images/icon.png")]
    [Arguments("pack://application:,,,/MyAssembly;component/Images/icon.png")]
    [Arguments("file:///C:/Images/icon.png")]
    [Arguments(@"C:\Images\icon.png")]
    public async Task ParseResourceUriAcceptsApplicationResourcesAndLocalFiles(string source) =>
        await Assert.That(PlatformBitmapLoader.ParseResourceUri(source)).IsNotNull();

    /// <summary>Verifies sources that could reach the network are rejected before any request is made.</summary>
    /// <param name="source">The resource name to parse.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [Arguments("http://internal.example/icon.png")]
    [Arguments("https://internal.example/icon.png")]
    [Arguments("ftp://internal.example/icon.png")]
    [Arguments(@"\\server\share\icon.png")]
    [Arguments("file://server/share/icon.png")]
    [Arguments("pack://siteoforigin:,,,/icon.png")]
    public async Task ParseResourceUriRejectsNetworkSources(string source) =>
        await Assert.That(() => PlatformBitmapLoader.ParseResourceUri(source)).Throws<ArgumentException>();

    /// <summary>Verifies a source that is not a valid URI is reported as a bad argument.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task ParseResourceUriRejectsMalformedSource() =>
        await Assert.That(static () => PlatformBitmapLoader.ParseResourceUri("http://host:99999/icon.png"))
            .Throws<ArgumentException>();

    /// <summary>Verifies loading a network source fails without fetching it.</summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    public async Task LoadFromResourceRejectsHttpSource()
    {
        var loader = new PlatformBitmapLoader();

        await Assert.That(async () => await loader.LoadFromResource("http://internal.example/icon.png", null, null))
            .Throws<ArgumentException>();
    }
}
#endif
