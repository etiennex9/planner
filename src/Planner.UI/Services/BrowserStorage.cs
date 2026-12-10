using Microsoft.JSInterop;

namespace Planner.UI.Services;

/// <summary>Small per-device settings, such as the theme.</summary>
public interface IPreferenceStore
{
    ValueTask<string?> GetAsync(string key);

    ValueTask SetAsync(string key, string value);
}

/// <summary>
/// What lasts as long as the tab: through a reload, and when the browser discards the tab in the background and restores
/// it, but not into another tab.
/// </summary>
public interface ISessionStore
{
    ValueTask<string?> GetAsync(string key);

    ValueTask SetAsync(string key, string value);

    ValueTask RemoveAsync(string key);
}

/// <summary>localStorage and sessionStorage through <c>plannerStorage.js</c>.</summary>
public sealed class BrowserStorage(IJSRuntime js) : IPreferenceStore, IAsyncDisposable
{
    private const string ModulePath = "./_content/Planner.UI/js/plannerStorage.js";

    private Task<IJSObjectReference>? _module;

    public async ValueTask<string?> GetAsync(string key) => await (await GetModuleAsync()).InvokeAsync<string?>("getItem", key);

    public async ValueTask SetAsync(string key, string value) => await (await GetModuleAsync()).InvokeVoidAsync("setItem", key, value);

    /// <summary>The tab's own storage (<see cref="ISessionStore"/>), through <see cref="Session"/>.</summary>
    public ISessionStore Session => new BrowserSession(this);

    public async ValueTask DisposeAsync()
    {
        if (_module is null)
        {
            return;
        }

        try
        {
            await (await _module).DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The page is going away; nothing to release.
        }
    }

    private Task<IJSObjectReference> GetModuleAsync() =>
        _module ??= js.InvokeAsync<IJSObjectReference>("import", ModulePath).AsTask();

    private sealed class BrowserSession(BrowserStorage storage) : ISessionStore
    {
        public async ValueTask<string?> GetAsync(string key) =>
            await (await storage.GetModuleAsync()).InvokeAsync<string?>("getSessionItem", key);

        public async ValueTask SetAsync(string key, string value) =>
            await (await storage.GetModuleAsync()).InvokeVoidAsync("setSessionItem", key, value);

        public async ValueTask RemoveAsync(string key) =>
            await (await storage.GetModuleAsync()).InvokeVoidAsync("removeSessionItem", key);
    }
}
