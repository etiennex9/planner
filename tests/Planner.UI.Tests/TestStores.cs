using Planner.UI.Services;

namespace Planner.UI.Tests;

/// <summary>An <see cref="IPreferenceStore"/> in memory.</summary>
internal sealed class MemoryPreferences : IPreferenceStore
{
    private readonly Dictionary<string, string> _values = [];

    public IReadOnlyDictionary<string, string> Values => _values;

    public ValueTask<string?> GetAsync(string key) => ValueTask.FromResult(_values.GetValueOrDefault(key));

    public ValueTask SetAsync(string key, string value)
    {
        _values[key] = value;
        return ValueTask.CompletedTask;
    }
}

/// <summary>An <see cref="ISessionStore"/> in memory.</summary>
internal sealed class MemorySession : ISessionStore
{
    private readonly Dictionary<string, string> _values = [];

    public ValueTask<string?> GetAsync(string key) => ValueTask.FromResult(_values.GetValueOrDefault(key));

    public ValueTask SetAsync(string key, string value)
    {
        _values[key] = value;
        return ValueTask.CompletedTask;
    }

    public ValueTask RemoveAsync(string key)
    {
        _values.Remove(key);
        return ValueTask.CompletedTask;
    }
}
