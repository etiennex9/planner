namespace Planner.Mobile.Services;

/// <summary>
/// A random id made on this installation's first run and kept with its preferences, which every call to the Planner server
/// carries (<see cref="Header"/>, from <see cref="ServerSettings.CreateApiClient"/>), so that the server can count how many
/// installations use each version (docs/usage.md). It says nothing about the phone or its user, goes to no other server
/// (GitHub), and a reinstall, or clearing the app's storage, makes a new one.
/// </summary>
public sealed class InstallId
{
    /// <summary>The request header the id goes in.</summary>
    public const string Header = "Planner-Install";

    private const string StorageKey = "planner.install-id";

    public InstallId()
    {
        if (Preferences.Default.Get<string?>(StorageKey, null) is { } kept && Guid.TryParseExact(kept, "N", out _))
        {
            Value = kept;
            return;
        }

        Value = Guid.NewGuid().ToString("N");
        Preferences.Default.Set(StorageKey, Value);
    }

    /// <summary>32 lowercase hex digits.</summary>
    public string Value { get; }
}
