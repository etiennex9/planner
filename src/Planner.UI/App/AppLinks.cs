namespace Planner.UI.App;

/// <summary>
/// The Android app's own links (<c>planner://open/settings?tab=about</c>), which a widget or a notification opens the page
/// with (Planner.Mobile's DeepLinks), and the page address the app restores after Android stopped it. Pure, so the tests
/// read them as the app does.
/// </summary>
public static class AppLinks
{
    public const string Scheme = "planner";

    /// <summary>The page's links: <c>planner://open/&lt;page&gt;?…</c>.</summary>
    public const string OpenHost = "open";

    /// <summary>
    /// The app's pages and the query parameters each reads. A new page adds itself here, or its links and the restored
    /// address are refused.
    /// </summary>
    private static readonly Dictionary<string, HashSet<string>> Pages = new(StringComparer.Ordinal)
    {
        ["/"] = [],
        ["/settings"] = ["tab"],
    };

    /// <summary>The page's URL relative to the app's, from <c>planner://open/…</c>; null for anything else.</summary>
    public static string? PathOf(Uri? link)
    {
        if (link is null || link.Scheme != Scheme || link.Host != OpenHost)
        {
            return null;
        }

        var path = link.AbsolutePath is "" ? "/" : link.AbsolutePath;
        var relative = path + link.Query;
        return IsAppPath(relative) ? relative : null;
    }

    /// <summary>Whether a relative URL (<c>/settings?tab=about</c>) is one of the app's pages with only its own parameters.</summary>
    public static bool IsAppPath(string relativeUrl)
    {
        var query = relativeUrl.IndexOf('?', StringComparison.Ordinal);
        var path = query < 0 ? relativeUrl : relativeUrl[..query];
        if (path.Length == 0)
        {
            path = "/";
        }

        if (!Pages.TryGetValue(path, out var parameters))
        {
            return false;
        }

        var parts = query < 0 ? "" : relativeUrl[(query + 1)..];
        return parts.Length == 0
               || parts.Split('&').All(p => p.Split('=', 2) is [var name, _] && parameters.Contains(Uri.UnescapeDataString(name)));
    }
}
