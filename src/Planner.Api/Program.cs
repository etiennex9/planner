using Planner.Api;
using Planner.Api.Endpoints;
using Planner.Data;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Planner");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("ConnectionStrings:Planner is not configured.");
}

// Connects as the read-only planner_reader role.
builder.Services.AddPlannerDbContext(connectionString, o => o.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking));
builder.Services.TryAddSingleton(TimeProvider.System);
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("database");
builder.Services.AddPerIpRateLimiting(builder.Configuration);
// The Android app's newest release, read from GitHub in the background (AndroidReleases.cs): off without AndroidUpdates:Repository.
builder.Services.AddAndroidReleases(builder.Configuration);
// Who uses the apps (docs/usage.md), written as the planner_usage role, the API's only writes: off without its connection string.
if (builder.Configuration.GetConnectionString("Usage") is { Length: > 0 } usageConnectionString)
{
    builder.Services.AddUsageCounting(usageConnectionString);
}

// How it behaves under load (docs/monitoring.md): /metrics for Prometheus and /health/load for Uptime Kuma, on a port of
// their own (Metrics:Port, 9464) that the web container doesn't forward. 0: off.
builder.Services.AddLoadMetrics(builder.Configuration);

// Planner.Web's nginx forwards /api/ here with the client's address (for the rate limit) and the public scheme, host and
// /api prefix (for the OpenAPI document and Scalar). Trusted only from private networks, where that container lives.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedPrefix;
    foreach (var network in (string[])["10.0.0.0/8", "172.16.0.0/12", "192.168.0.0/16", "fc00::/7"])
    {
        options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse(network));
    }
});

var corsOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(cors => cors.AddDefaultPolicy(policy =>
{
    if (corsOrigins.Contains("*"))
    {
        policy.AllowAnyOrigin();
    }
    else
    {
        policy.WithOrigins(corsOrigins);
    }

    policy.WithMethods("GET").AllowAnyHeader();
}));

var app = builder.Build();

// First, so that the metrics port answers nothing else and none of it is rate limited or counted.
app.UseLoadMetrics(builder.Configuration);
app.UseForwardedHeaders();
// After the forwarded headers, so that a browser is told apart by its own address rather than the web container's.
app.UseUsageCounting();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors();
app.UseRateLimiter();

app.MapOpenApi();
app.MapScalarApiReference();
app.MapGet("/", (HttpRequest request) => TypedResults.Redirect($"{request.PathBase}/scalar")).ExcludeFromDescription();
// The monitors' endpoints are left out of the load's figures (docs/monitoring.md): asking them isn't the load.
app.MapHealthChecks("/health", DatabaseHealthCheck.EndpointOptions).DisableHttpMetrics();
// Liveness only, whatever the database says: the web container's healthcheck asks for it through its /api/ proxy.
app.MapHealthChecks("/alive", new HealthCheckOptions { Predicate = _ => false }).DisableHttpMetrics();

app.MapClientConfigEndpoints();
app.MapAndroidReleaseEndpoints();

app.Run();

/// <summary>The API's entry point, public for Planner.Api.Tests' WebApplicationFactory.</summary>
public partial class Program;
