using System.Globalization;
using Planner.UI.App;
using Planner.UI.Resources;
using Planner.UI.Services;
using AndroidX.AppCompat.App;
using AndroidX.Core.OS;
using Microsoft.Extensions.Localization;

namespace Planner.Mobile.Services;

/// <summary>
/// What the app adds to Planner.UI's page (<see cref="IAppHost"/>): its version name, the server, newer builds and installing
/// them, the theme and the language.
/// </summary>
public sealed class MobileAppHost : IAppHost
{
    private readonly ServerSettings _servers;
    private readonly AppUpdateCheck _updates;
    private readonly Updates.AppUpdater _updater;
    private readonly BuildInfo _build;
    private readonly IStringLocalizer<Strings> _l;
    private int _toldTooOld;

    public MobileAppHost(
        ServerSettings servers, AppUpdateCheck updates, Updates.AppUpdater updater, BuildInfo build, AppHttpHandler http, IStringLocalizer<Strings> l)
    {
        _servers = servers;
        _updates = updates;
        _updater = updater;
        _build = build;
        _l = l;
        http.TooOld += OnTooOld;
        _updates.Changed += OnChanged;
        _updates.StateChanged += OnChanged;
        _updater.Changed += OnChanged;
    }

    // CI's builds have a version code above 1 (docs/versions.md → Android app releases); a local or pull request build has
    // 1, and version 0.0.0.
    public string? VersionName { get; } =
        long.TryParse(AppInfo.Current.BuildString, NumberStyles.Integer, CultureInfo.InvariantCulture, out var code) && code > 1
            ? AppInfo.Current.VersionString
            : null;

    public string ServerName => _servers.ServerId ?? "";

    public AppRelease? NewerRelease => _updates.Newer;

    public AppInstallState? UpdateInstall => _updater.State;

    public Task InstallUpdateAsync() => _updater.InstallAsync();

    public AppUpdateCheckState? UpdateCheck => _updates.Enabled ? _updates.State : null;

    public Task CheckForUpdateAsync() => _updates.CheckAsync(asked: true);

    public event Action? Changed;

    public Task ChangeServerAsync() => MainThread.InvokeOnMainThreadAsync(() => App.Current.OpenServerPageAsync());

    /// <summary>The theme the page was set to: the app's own screens and the system bars follow it.</summary>
    public void ThemeChanged(ColorTheme theme) => MainThread.BeginInvokeOnMainThread(() => App.ApplyTheme(theme));

    /// <summary>
    /// Android's per-app language (AppCompat's, which also keeps it before Android 13: AndroidManifest.xml's
    /// AppLocalesMetadataHolderService). Android's own settings change it too.
    /// </summary>
    public LanguageChoice Language => AppCompatDelegate.ApplicationLocales is { IsEmpty: false } locales
        ? locales.Get(0)?.Language switch
        {
            "en" => LanguageChoice.English,
            "fr" => LanguageChoice.French,
            _ => LanguageChoice.System,
        }
        : LanguageChoice.System;

    /// <summary>
    /// Sets Android's per-app language: Android then recreates the activity in it, and the app restarts its WebView in the new
    /// language (<see cref="WebViewLanguage"/>).
    /// </summary>
    public Task SetLanguageAsync(LanguageChoice language) => MainThread.InvokeOnMainThreadAsync(() =>
        AppCompatDelegate.ApplicationLocales = LanguageSetting.CultureOf(language) is { } culture
            ? LocaleListCompat.ForLanguageTags(culture.Name)!
            : LocaleListCompat.EmptyLocaleList!);

    /// <summary>The app came back: Android's settings may have changed what the page shows meanwhile.</summary>
    public void OnResumed() => OnChanged();

    private void OnChanged() => Changed?.Invoke();

    /// <summary>The server refused this build (426): says so once while the app runs, with where to get a newer one.</summary>
    private void OnTooOld()
    {
        if (Volatile.Read(ref _toldTooOld) == 1)
        {
            return;
        }

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            // Without a window (a background job's call), the next 426 seen with one says it.
            if (Application.Current?.Windows.FirstOrDefault()?.Page is not { } page || Interlocked.Exchange(ref _toldTooOld, 1) == 1)
            {
                return;
            }

            var releases = string.IsNullOrEmpty(_build.Repository) ? null : new Uri($"https://github.com/{_build.Repository}/releases/latest");
            if (releases is null)
            {
                await page.DisplayAlertAsync(_l["AppTooOldTitle"], _l["AppTooOldMessage"], _l["Close"]);
                return;
            }

            if (await page.DisplayAlertAsync(_l["AppTooOldTitle"], _l["AppTooOldMessage"], _l["AppUpdateDownload"], _l["AppTooOldLater"]))
            {
                await Launcher.Default.OpenAsync(releases);
            }
        });
    }
}
