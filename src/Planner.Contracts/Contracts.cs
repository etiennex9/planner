using System.Text.Json.Serialization;

namespace Planner.Contracts;

/// <summary>What the apps need of this server (<c>/client-config</c>), which also tells them it's a Planner server.</summary>
/// <param name="App">Always <c>planner</c>: the server screen checks it before it takes an address.</param>
public sealed record ClientConfig(string App)
{
    /// <summary>The <see cref="App"/> every Planner server answers.</summary>
    public const string Name = "planner";
}

/// <summary>
/// The Android app's release this server offers (<c>/app-updates/android</c>): one of GitHub's releases, in GitHub's own
/// names, with only what the app reads, so that the app reads it as it reads GitHub's <c>releases/latest</c>.
/// </summary>
/// <param name="TagName"><c>android-2026.12.05</c>: the version name, after <c>android-</c>.</param>
/// <param name="HtmlUrl">The release's page.</param>
/// <param name="PublishedAt">When it was published on GitHub.</param>
/// <param name="Assets">Its APK alone, <c>planner-{version code}.apk</c>.</param>
public sealed record AndroidRelease(
    [property: JsonPropertyName("tag_name")] string TagName,
    [property: JsonPropertyName("html_url")] string HtmlUrl,
    [property: JsonPropertyName("published_at")] DateTimeOffset PublishedAt,
    [property: JsonPropertyName("assets")] IReadOnlyList<AndroidReleaseAsset> Assets);

/// <summary>A release's APK, as GitHub lists it.</summary>
/// <param name="BrowserDownloadUrl">Where it's downloaded from: GitHub's, never this server.</param>
/// <param name="Size">In bytes.</param>
/// <param name="Digest">GitHub's <c>sha256:&lt;hex&gt;</c> of the file; null for a file uploaded before GitHub gave them.</param>
public sealed record AndroidReleaseAsset(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("browser_download_url")] string BrowserDownloadUrl,
    [property: JsonPropertyName("size")] long Size,
    [property: JsonPropertyName("digest")] string? Digest);
