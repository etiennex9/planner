using System.Globalization;
using Planner.UI.App;
using Planner.UI.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Planner.UI.Tests;

/// <summary>Settings → App → Language: on the web, kept for the next start; in the Android app, Android's own setting.</summary>
public class LanguageSettingTests
{
    [Fact]
    public async Task On_the_web_nothing_chosen_follows_the_browser()
    {
        var language = new LanguageSetting(new MemoryPreferences(), new ServiceCollection().BuildServiceProvider());

        await language.LoadAsync();

        Assert.Equal(LanguageChoice.System, language.Current);
    }

    [Fact]
    public async Task On_the_web_the_choice_is_kept_for_the_page_s_next_start()
    {
        var preferences = new MemoryPreferences();
        var language = new LanguageSetting(preferences, new ServiceCollection().BuildServiceProvider());
        var changed = 0;
        language.Changed += () => changed++;

        await language.SetAsync(LanguageChoice.French);

        Assert.Equal(LanguageChoice.French, language.Current);
        Assert.Equal("fr", preferences.Values[LanguageSetting.StorageKey]);
        Assert.Equal(2, changed);
    }

    [Fact]
    public async Task On_the_web_the_saved_choice_comes_back()
    {
        var preferences = new MemoryPreferences();
        await preferences.SetAsync(LanguageSetting.StorageKey, "en");
        var language = new LanguageSetting(preferences, new ServiceCollection().BuildServiceProvider());

        await language.LoadAsync();

        Assert.Equal(LanguageChoice.English, language.Current);
    }

    [Fact]
    public async Task In_the_app_it_is_Android_s_and_is_set_there_not_kept_here()
    {
        var host = new TestAppHost { Language = LanguageChoice.French };
        var preferences = new MemoryPreferences();
        var language = new LanguageSetting(preferences, new ServiceCollection().AddSingleton<IAppHost>(host).BuildServiceProvider());

        await language.LoadAsync();
        Assert.Equal(LanguageChoice.French, language.Current);

        await language.SetAsync(LanguageChoice.System);

        Assert.Equal([LanguageChoice.System], host.LanguagesSet);
        Assert.Empty(preferences.Values);
    }

    [Fact]
    public async Task The_same_choice_again_changes_nothing()
    {
        var host = new TestAppHost { Language = LanguageChoice.English };
        var language = new LanguageSetting(new MemoryPreferences(), new ServiceCollection().AddSingleton<IAppHost>(host).BuildServiceProvider());

        await language.SetAsync(LanguageChoice.English);

        Assert.Empty(host.LanguagesSet);
    }

    [Theory]
    [InlineData("en", LanguageChoice.English)]
    [InlineData("fr", LanguageChoice.French)]
    [InlineData("system", LanguageChoice.System)]
    [InlineData(null, LanguageChoice.System)]
    [InlineData("de", LanguageChoice.System)]
    public void Saved_values_read_back(string? saved, LanguageChoice expected) =>
        Assert.Equal(expected, LanguageSetting.Parse(saved));

    [Theory]
    [InlineData(LanguageChoice.English)]
    [InlineData(LanguageChoice.French)]
    [InlineData(LanguageChoice.System)]
    public void Each_choice_is_saved_as_it_reads_back(LanguageChoice choice) =>
        Assert.Equal(choice, LanguageSetting.Parse(LanguageSetting.Format(choice)));

    [Fact]
    public void A_choice_starts_the_page_in_Canada_s_English_or_French_and_Automatic_in_none()
    {
        Assert.Equal(CultureInfo.GetCultureInfo("en-CA"), LanguageSetting.CultureOf(LanguageChoice.English));
        Assert.Equal(CultureInfo.GetCultureInfo("fr-CA"), LanguageSetting.CultureOf(LanguageChoice.French));
        Assert.Null(LanguageSetting.CultureOf(LanguageChoice.System));
    }
}
