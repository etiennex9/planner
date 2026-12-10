using Planner.UI.Services;

namespace Planner.UI.App;

/// <summary>
/// Keeps some preferences per server: what names a server's own records (an id that is a row in its database) means
/// nothing on another server. Such a preference's key gets the server in it (<c>planner.something@example.com</c>); the
/// rest, the theme and the language among them, is the person's own and stays shared. None is per server yet.
/// </summary>
/// <param name="serverId">The current server (<see cref="ServerAddress.DisplayName"/> of its API); null or empty before one is chosen.</param>
public sealed class ServerScopedPreferences(IPreferenceStore inner, Func<string?> serverId) : IPreferenceStore
{
    /// <summary>The keys kept per server.</summary>
    public static IReadOnlySet<string> ScopedKeys { get; } = new HashSet<string>(StringComparer.Ordinal);

    public ValueTask<string?> GetAsync(string key) => inner.GetAsync(KeyFor(key));

    public ValueTask SetAsync(string key, string value) => inner.SetAsync(KeyFor(key), value);

    /// <summary>The key as stored.</summary>
    public string KeyFor(string key) => KeyFor(key, ScopedKeys, serverId());

    /// <summary>The key as stored, when <paramref name="scoped"/> are the keys kept per server.</summary>
    public static string KeyFor(string key, IReadOnlySet<string> scoped, string? server) =>
        scoped.Contains(key) && server is { Length: > 0 } ? $"{key}@{server.ToLowerInvariant()}" : key;
}
