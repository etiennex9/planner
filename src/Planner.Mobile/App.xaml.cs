using Planner.Mobile.Components;
using Planner.Mobile.Services;
using Planner.UI.Resources;
using Planner.UI.Services;
using Microsoft.Extensions.Localization;
// MainPage alone is Application.MainPage here.
using HostPage = Planner.Mobile.MainPage;

namespace Planner.Mobile;

/// <summary>
/// One window: the server screen until a server is chosen, then the page. Changing server opens the server screen over
/// the page, and a server that answers gets a new page, with a new scope and API client (MauiProgram).
/// </summary>
public partial class App : Application
{
    private readonly ServerSettings _servers;
    private readonly NativeSessionStore _session;
    private readonly DeepLinks _links;
    private readonly AppUpdateCheck _updates;
    private readonly Updates.AppUpdater _updater;
    private readonly IStringLocalizer<Strings> _l;
    private readonly MobileAppHost _host;

    /// <param name="host">Taken here so it listens for a server's 426 from the start, before Settings asks for it.</param>
    public App(
        ServerSettings servers, NativeSessionStore session, DeepLinks links, AppUpdateCheck updates, Updates.AppUpdater updater,
        IStringLocalizer<Strings> l, MobileAppHost host)
    {
        InitializeComponent();
        _servers = servers;
        _session = session;
        _links = links;
        _updates = updates;
        _updater = updater;
        _l = l;
        _host = host;
        RequestedThemeChanged += (_, _) => SystemBars.Update();
        // Before the first window: the splash, the system bars and the page's background already have the theme chosen.
        SetTheme(ThemeSetting.Parse(Preferences.Default.Get<string?>(ThemeSetting.StorageKey, null)));
    }

    public static new App Current => (App)Application.Current!;

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(_servers.Current is null ? NewServerPage(changing: false) : NewMainPage()) { Title = "Planner" };
        window.Created += (_, _) =>
        {
            _ = LookForUpdateAsync();
            // The background job that downloads and installs updates, and the APK of the update just installed.
            Updates.AppUpdates.Schedule(Platform.AppContext, _updates.Enabled);
            _ = Task.Run(_updater.CleanUp);
        };
        window.Stopped += (_, _) =>
        {
            HostPage.Current?.OnAppStopped();
            // An update waiting installs once the app has been away a while.
            if (_updater.State is not null)
            {
                Updates.AppUpdates.SoonAfterLeaving(Platform.AppContext);
            }
        };
        window.Resumed += (_, _) =>
        {
            HostPage.Current?.OnAppResumed();
            _ = LookForUpdateAsync();
            _host.OnResumed();
        };
        // Back on the page's first entry closes the activity, but not the process: the next launch makes a new window, and the
        // old page would keep its WebView and scope alive (and its timers) for as long as the process lives.
        window.Destroying += (_, _) => (window.Page as HostPage)?.Detach();
        return window;
    }

    /// <summary>
    /// The theme chosen in Settings (<see cref="ThemeSetting"/>), over the device's: the native screens and the system bars
    /// follow it. The page applies it itself (plannerTheme.js).
    /// </summary>
    public static void ApplyTheme(ColorTheme theme) => (Application.Current as App)?.SetTheme(theme);

    private void SetTheme(ColorTheme theme)
    {
        UserAppTheme = theme switch
        {
            ColorTheme.Light => AppTheme.Light,
            ColorTheme.Dark => AppTheme.Dark,
            _ => AppTheme.Unspecified,
        };
        // Back on Automatic, the page follows the device as Android says it, not as its WebView still does. Also as each
        // page starts (ThemeSetting.LoadAsync tells the host).
        HostPage.Current?.ShowDeviceTheme();
        SystemBars.Update();
    }

    /// <summary>The server screen over the page, from Settings → App → Server.</summary>
    public async Task OpenServerPageAsync()
    {
        if (Windows.FirstOrDefault()?.Page is { } page && page.Navigation.ModalStack.Count == 0)
        {
            await page.Navigation.PushModalAsync(NewServerPage(changing: true));
        }
    }

    /// <summary>After the server screen: back to the page, a new one if the server changed (or there was none yet).</summary>
    public async Task ShowPageAsync(bool newPage)
    {
        if (Windows.FirstOrDefault() is not { } window)
        {
            return;
        }

        if (window.Page is { } page && page.Navigation.ModalStack.Count > 0)
        {
            await page.Navigation.PopModalAsync(animated: !newPage);
        }

        if (newPage)
        {
            _links.Clear();
        }

        if (newPage || window.Page is not HostPage)
        {
            // Disposes the old page's scope: its timers and refreshes stop asking the old server.
            HostPage.Current?.Detach();
            window.Page = NewMainPage();
        }
    }

    private ServerPage NewServerPage(bool changing) => new(_servers, _l, changing);

    /// <summary>
    /// As the app opens and comes back. One that gets no answer, offline or before Android gives the network back to an app it
    /// kept in the background, is tried again by a job as soon as there's a network, rather than at the next return.
    /// </summary>
    private async Task LookForUpdateAsync()
    {
        if (!await _updates.CheckAsync())
        {
            Updates.AppUpdates.LookSoon(Platform.AppContext);
        }
    }

    /// <summary>
    /// Starts where a link asked, else where the page was when Android last stopped the app (a browser restoring its tab),
    /// else the home page.
    /// </summary>
    private HostPage NewMainPage()
    {
        var saved = _session.Get(Routes.UrlKey) is { } url ? "/" + url.TrimStart('/') : null;
        var restored = saved is not null && DeepLinks.IsAppPath(saved) ? saved : "/";
        return new HostPage(_links.TakeStartPath(restored));
    }
}
