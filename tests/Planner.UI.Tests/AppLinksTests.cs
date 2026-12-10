using Planner.UI.App;

namespace Planner.UI.Tests;

/// <summary>The Android app's planner:// links, as its DeepLinks read them, and the page it restores after Android stopped it.</summary>
public class AppLinksTests
{
    [Theory]
    [InlineData("planner://open/", "/")]
    [InlineData("planner://open", "/")]
    [InlineData("planner://open/settings", "/settings")]
    [InlineData("planner://open/settings?tab=about", "/settings?tab=about")]
    public void A_link_opens_one_of_the_app_s_pages_on_its_parameters(string link, string path) =>
        Assert.Equal(path, AppLinks.PathOf(new Uri(link)));

    [Theory]
    [InlineData("planner://open/?view=best")]
    [InlineData("planner://open/settings?code=abc")]
    [InlineData("planner://open/other")]
    [InlineData("planner://elsewhere/settings")]
    [InlineData("https://open/settings")]
    public void Anything_else_isn_t_a_path_into_the_page(string link) =>
        Assert.Null(AppLinks.PathOf(new Uri(link)));

    /// <summary>What the app saves as the page goes (Routes.razor) and opens again after Android restarted it.</summary>
    [Theory]
    [InlineData("/")]
    [InlineData("")]
    [InlineData("/settings")]
    [InlineData("/settings?tab=about")]
    [InlineData("/settings?tab=app")]
    public void The_app_s_pages_are_restored(string relativeUrl) =>
        Assert.True(AppLinks.IsAppPath(relativeUrl));

    [Theory]
    [InlineData("/not-a-page")]
    [InlineData("/settings?view=best")]
    [InlineData("/?tab=about")]
    public void A_page_it_doesn_t_have_or_a_parameter_its_page_doesn_t_read_isn_t(string relativeUrl) =>
        Assert.False(AppLinks.IsAppPath(relativeUrl));
}
