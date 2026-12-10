using Planner.UI.App;
using Planner.UI.Services;

namespace Planner.UI.Tests;

/// <summary>An <see cref="IAppHost"/>, as the Android app is, recording what the page tells it.</summary>
internal sealed class TestAppHost : IAppHost
{
    public List<ColorTheme> Told { get; } = [];

    public List<LanguageChoice> LanguagesSet { get; } = [];

    public string? VersionName => null;

    public string ServerName => "example.com";

    public AppRelease? NewerRelease => null;

    public AppInstallState? UpdateInstall => null;

    public AppUpdateCheckState? UpdateCheck => null;

    public LanguageChoice Language { get; set; }

    public event Action? Changed
    {
        add { }
        remove { }
    }

    public Task InstallUpdateAsync() => Task.CompletedTask;

    public Task CheckForUpdateAsync() => Task.CompletedTask;

    public Task ChangeServerAsync() => Task.CompletedTask;

    public void ThemeChanged(ColorTheme theme) => Told.Add(theme);

    public Task SetLanguageAsync(LanguageChoice language)
    {
        LanguagesSet.Add(language);
        Language = language;
        return Task.CompletedTask;
    }
}
