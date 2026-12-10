using Planner.UI.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Planner.UI;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers what the pages need. The device's storage defaults to the browser's; a host with its own (the Android app's
    /// native preferences) registers its <see cref="IPreferenceStore"/> or <see cref="ISessionStore"/> first, and likewise its
    /// own <see cref="TimeProvider"/> and <see cref="IReleaseNotesSource"/> (release notes bundled with the app). A host whose
    /// API address isn't known at startup registers its own <see cref="PlannerApiClient"/> and leaves
    /// <see cref="PlannerUIOptions.ApiBaseUrl"/> out.
    /// </summary>
    public static IServiceCollection AddPlannerUI(this IServiceCollection services, PlannerUIOptions options)
    {
        services.AddSingleton(options);
        if (options.ApiBaseUrl is { } apiUrl)
        {
            var apiBaseUrl = WithTrailingSlash(apiUrl);
            services.TryAddSingleton(_ => new PlannerApiClient(new HttpClient { BaseAddress = apiBaseUrl, Timeout = TimeSpan.FromSeconds(20) }));
        }
        else if (!services.Any(s => s.ServiceType == typeof(PlannerApiClient)))
        {
            throw new InvalidOperationException(
                $"Give {nameof(PlannerUIOptions)}.{nameof(PlannerUIOptions.ApiBaseUrl)}, or register a {nameof(PlannerApiClient)} first.");
        }

        services.AddLocalization();
        services.TryAddSingleton(TimeProvider.System);
        services.AddScoped<ThemeSetting>();
        services.AddScoped<LanguageSetting>();
        services.TryAddScoped<BrowserStorage>();
        services.TryAddScoped<IPreferenceStore>(sp => sp.GetRequiredService<BrowserStorage>());
        services.TryAddScoped<ISessionStore>(sp => sp.GetRequiredService<BrowserStorage>().Session);
        if (options.ReleaseNotesUrl is { } notesUrl)
        {
            var notesBaseUrl = WithTrailingSlash(notesUrl);
            services.TryAddSingleton<IReleaseNotesSource>(
                _ => new HttpReleaseNotesSource(new HttpClient { BaseAddress = notesBaseUrl, Timeout = TimeSpan.FromSeconds(20) }));
        }

        services.TryAddSingleton<IReleaseNotesSource, NoReleaseNotes>();
        services.AddScoped<ReleaseNotes>();
        services.AddScoped<UpdateCheck>();
        return services;
    }

    // API paths are relative to its root, so the base address must end with a slash.
    private static Uri WithTrailingSlash(Uri url) => url.AbsoluteUri.EndsWith('/') ? url : new Uri(url.AbsoluteUri + "/");
}
