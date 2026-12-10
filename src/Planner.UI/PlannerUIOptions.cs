namespace Planner.UI;

/// <summary>Settings the host passes to <see cref="ServiceCollectionExtensions.AddPlannerUI"/>.</summary>
public sealed class PlannerUIOptions
{
    /// <summary>
    /// Root of Planner.Api, e.g. <c>http://localhost:8090/</c>. Required unless the host registers its own
    /// <see cref="Services.PlannerApiClient"/> first, as the Android app does: its server is chosen at first launch and can
    /// change while it runs.
    /// </summary>
    public Uri? ApiBaseUrl { get; init; }

    /// <summary>
    /// Where release.json and the changelog files are, e.g. the web app's <c>release/</c>. A host that registers its own
    /// <see cref="Services.IReleaseNotesSource"/> first doesn't need it; with neither, Settings → About says it's a development
    /// version.
    /// </summary>
    public Uri? ReleaseNotesUrl { get; init; }
}
