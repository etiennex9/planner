using System.Globalization;
using Planner.UI.App;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Planner.UI.Services;

/// <summary>The app's language: the device's (or the browser's), or one chosen in Settings that overrides it.</summary>
public enum LanguageChoice
{
    System,
    English,
    French,
}

/// <summary>
/// The language chosen in Settings → App → Language. A running page can't change its language, so a choice applies by
/// starting the page again. On the web, the choice is kept through <see cref="IPreferenceStore"/> (localStorage), which
/// Planner.Web's Program.cs reads before the app starts, and a change reloads the page. In the Android app, it's Android's
/// own per-app language (<see cref="IAppHost.Language"/>), so one chosen in Android's settings shows here too, and a change
/// restarts the app in it.
/// </summary>
public sealed class LanguageSetting(IPreferenceStore preferences, IServiceProvider services)
{
    public const string StorageKey = "planner.language";

    private Task? _loading;

    /// <summary>Raised after the language changes, including the saved one coming in.</summary>
    public event Action? Changed;

    /// <summary>The language chosen; <see cref="LanguageChoice.System"/> until one is, and until <see cref="LoadAsync"/> is done.</summary>
    public LanguageChoice Current { get; private set; }

    /// <summary>Reads the language chosen, once.</summary>
    public Task LoadAsync() => _loading ??= LoadNowAsync();

    private async Task LoadNowAsync()
    {
        Current = services.GetService<IAppHost>() is { } host ? host.Language : Parse(await preferences.GetAsync(StorageKey));
        Changed?.Invoke();
    }

    /// <summary>Keeps <paramref name="language"/>, then starts the page again in it.</summary>
    public async Task SetAsync(LanguageChoice language)
    {
        await LoadAsync();
        if (language == Current)
        {
            return;
        }

        Current = language;
        Changed?.Invoke();
        if (services.GetService<IAppHost>() is { } host)
        {
            await host.SetLanguageAsync(language);
            return;
        }

        await preferences.SetAsync(StorageKey, Format(language));
        services.GetService<NavigationManager>()?.Refresh(forceReload: true);
    }

    /// <summary>The language as saved: <c>en</c>, <c>fr</c>, and anything else (<c>system</c>) follows the device.</summary>
    public static LanguageChoice Parse(string? value) => value switch
    {
        "en" => LanguageChoice.English,
        "fr" => LanguageChoice.French,
        _ => LanguageChoice.System,
    };

    public static string Format(LanguageChoice language) => language switch
    {
        LanguageChoice.English => "en",
        LanguageChoice.French => "fr",
        _ => "system",
    };

    /// <summary>The culture the page starts in for <paramref name="language"/>; null for the device's own.</summary>
    public static CultureInfo? CultureOf(LanguageChoice language) => language switch
    {
        LanguageChoice.English => CultureInfo.GetCultureInfo("en-CA"),
        LanguageChoice.French => CultureInfo.GetCultureInfo("fr-CA"),
        _ => null,
    };
}
