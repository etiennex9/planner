using Planner.UI.App;

namespace Planner.UI.Tests;

/// <summary>What's kept per server, and what's the person's own wherever they connect.</summary>
public class ServerScopedPreferencesTests
{
    private static readonly HashSet<string> Scoped = ["planner.records"];

    [Fact]
    public void A_scoped_key_gets_the_server_in_lowercase() =>
        Assert.Equal("planner.records@example.com:8443", ServerScopedPreferences.KeyFor("planner.records", Scoped, "Example.com:8443"));

    [Fact]
    public void Other_keys_are_shared() =>
        Assert.Equal("planner.theme", ServerScopedPreferences.KeyFor("planner.theme", Scoped, "example.com"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Before_a_server_is_chosen_a_scoped_key_is_as_it_is(string? server) =>
        Assert.Equal("planner.records", ServerScopedPreferences.KeyFor("planner.records", Scoped, server));

    [Fact]
    public async Task For_now_nothing_is_kept_per_server()
    {
        var inner = new MemoryPreferences();
        var preferences = new ServerScopedPreferences(inner, () => "example.com");

        await preferences.SetAsync("planner.theme", "dark");

        Assert.Empty(ServerScopedPreferences.ScopedKeys);
        Assert.Equal("dark", inner.Values["planner.theme"]);
    }
}
