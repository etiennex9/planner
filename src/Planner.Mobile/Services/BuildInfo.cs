using System.Reflection;

namespace Planner.Mobile.Services;

/// <summary>
/// What the build was given (Planner.Mobile.csproj, docs/versions.md → Android app releases): nothing of it is in the source.
/// </summary>
/// <param name="DefaultServer">Prefills the server screen at first launch; null in a fork's build.</param>
/// <param name="Repository">owner/name on GitHub, whose releases are checked for a newer build; null when not built by CI.</param>
/// <param name="UpdateCheck">
/// Whether to look for newer builds and install them (a Google Play build wouldn't). Without it, the permissions to install
/// aren't in the manifest at all (PLANNER_SELF_UPDATE).
/// </param>
/// <param name="UpdateFeed">
/// Where to read the latest release instead of GitHub's <c>releases/latest</c> for <paramref name="Repository"/>: only to try
/// the update on a phone (PlannerUpdateFeed, src/Planner.Mobile/README.md).
/// </param>
public sealed record BuildInfo(string? DefaultServer, string? Repository, bool UpdateCheck, string? UpdateFeed = null)
{
    public static BuildInfo Current { get; } = Read();

    private static BuildInfo Read()
    {
        var metadata = typeof(BuildInfo).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .Where(a => a.Value is { Length: > 0 })
            .ToDictionary(a => a.Key, a => a.Value!);
        return new BuildInfo(
            metadata.GetValueOrDefault("Planner.DefaultServer"),
            metadata.GetValueOrDefault("Planner.Repository"),
            !string.Equals(metadata.GetValueOrDefault("Planner.UpdateCheck"), "false", StringComparison.OrdinalIgnoreCase),
            metadata.GetValueOrDefault("Planner.UpdateFeed"));
    }
}
