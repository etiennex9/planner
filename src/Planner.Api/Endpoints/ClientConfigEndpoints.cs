using Planner.Contracts;

namespace Planner.Api.Endpoints;

/// <summary>
/// <c>/client-config</c>: what the apps need of this deployment's settings. The Android app's server screen also asks it
/// to check that an address is a Planner server, and each page asks it once when it opens.
/// </summary>
public static class ClientConfigEndpoints
{
    private static readonly ClientConfig Config = new(ClientConfig.Name);

    public static IEndpointRouteBuilder MapClientConfigEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/client-config", () => TypedResults.Ok(Config))
            .WithTags("Client")
            .WithSummary("What the apps need of this server's settings")
            .WithDescription("`app` is always `planner`: the Android app checks it before it takes a server's address.")
            .RequireRateLimiting(RateLimiting.PolicyName);
        return app;
    }
}
