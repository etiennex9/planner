using System.Globalization;
using Planner.UI;
using Planner.UI.Services;
using Planner.Web;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// wwwroot/appsettings.json; in Docker it's written at container start from PLANNER_API_BASE_URL.
// A relative address (the container's default, /api/) is resolved against the page's. It's tried first because outside
// Windows, an absolute parse reads "/api/" as a file path.
var apiBaseUrl = builder.Configuration["Api:BaseUrl"];
var apiUri = Uri.TryCreate(apiBaseUrl, UriKind.Relative, out var relativeApiUri)
    ? new Uri(new Uri(builder.HostEnvironment.BaseAddress), relativeApiUri)
    : Uri.TryCreate(apiBaseUrl, UriKind.Absolute, out var absoluteApiUri) ? absoluteApiUri : null;
if (apiUri is null)
{
    throw new InvalidOperationException($"Api:BaseUrl must be a URL or a path (got \"{apiBaseUrl}\").");
}

builder.Services.AddPlannerUI(new PlannerUIOptions
{
    ApiBaseUrl = apiUri,
    // The image's release notes (see its Dockerfile), next to the page.
    ReleaseNotesUrl = new Uri(new Uri(builder.HostEnvironment.BaseAddress), "release/"),
});

var host = builder.Build();

// The language chosen in Settings (LanguageSetting), set before the app starts: a running page can't change it, so choosing
// another reloads the page. Without a choice, the browser's language, which Blazor sets by itself.
string? language = null;
try
{
    language = await host.Services.GetRequiredService<IJSRuntime>().InvokeAsync<string?>("localStorage.getItem", LanguageSetting.StorageKey);
}
catch (JSException)
{
    // Storage blocked (a private window, site data turned off): the browser's language.
}

if (LanguageSetting.CultureOf(LanguageSetting.Parse(language)) is { } culture)
{
    CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = culture;
}

await host.RunAsync();
