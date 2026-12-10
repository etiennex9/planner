using Planner.UI.App;
using Microsoft.AspNetCore.Components;

namespace Planner.Mobile.Services;

/// <summary>
/// Paths into the page from outside it: a widget's or a notification's tap (<c>planner://open/settings?tab=about</c>), or
/// the page the app was on when Android restores it. Only the app's pages with their own query parameters are accepted
/// (<see cref="AppLinks"/>).
/// </summary>
public sealed class DeepLinks
{
    public const string Scheme = AppLinks.Scheme;
    public const string Host = AppLinks.OpenHost;

    private string? _pending;

    /// <inheritdoc cref="AppLinks.PathOf"/>
    public static string? PathOf(Uri? link) => AppLinks.PathOf(link);

    /// <inheritdoc cref="AppLinks.IsAppPath"/>
    public static bool IsAppPath(string relativeUrl) => AppLinks.IsAppPath(relativeUrl);

    /// <summary>
    /// Opens <paramref name="path"/> in the running page, or keeps it for the page that's starting. Back from there returns to
    /// where the link was tapped: the WebView, as Chrome, skips history entries added without a tap.
    /// </summary>
    public async Task OpenAsync(string path)
    {
        if (MainPage.Current is { } page && await page.TryNavigateAsync(path))
        {
            return;
        }

        _pending = path;
    }

    /// <summary>The app is starting from a link: the page it creates starts there.</summary>
    public void StartWith(string path) => _pending = path;

    /// <summary>
    /// A link that came while the page was still starting (TryDispatchAsync had no page yet): the page takes it as it starts
    /// (Routes.razor).
    /// </summary>
    public string? TakePending()
    {
        var path = _pending;
        _pending = null;
        return path;
    }

    /// <summary>The server changed: a link kept for the old one's records is dropped.</summary>
    public void Clear() => _pending = null;

    /// <summary>Where a new page starts: a path kept by <see cref="OpenAsync"/> or <see cref="StartWith"/>, else <paramref name="fallback"/>.</summary>
    public string TakeStartPath(string fallback)
    {
        var path = _pending ?? fallback;
        _pending = null;
        return path;
    }
}

/// <summary>Navigation from native code, inside the page's own scope.</summary>
internal static class NavigationExtensions
{
    public static void Open(this NavigationManager navigation, string path) => navigation.NavigateTo(path.TrimStart('/'));
}
