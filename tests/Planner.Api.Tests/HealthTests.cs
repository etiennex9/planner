using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Planner.Api.Tests;

/// <summary>The API's plumbing: liveness and health for the monitors, its description and Scalar, and its settings.</summary>
public sealed class HealthTests
{
    [Fact]
    public async Task Alive_answers_whatever_the_database_says()
    {
        using var factory = Factory();

        var response = await factory.CreateClient().GetAsync("/alive", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Health_is_unhealthy_without_the_database_and_names_its_check()
    {
        using var factory = Factory();

        var response = await factory.CreateClient().GetAsync("/health", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Equal("Unhealthy", body.RootElement.GetProperty("status").GetString());
        var check = Assert.Single(body.RootElement.GetProperty("checks").EnumerateArray());
        Assert.Equal("database", check.GetProperty("name").GetString());
        Assert.Equal("Unhealthy", check.GetProperty("status").GetString());
    }

    [Fact]
    public async Task The_root_leads_to_Scalar()
    {
        using var factory = Factory();
        var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var root = await client.GetAsync("/", TestContext.Current.CancellationToken);
        // Scalar sends /scalar on to its own page.
        var scalar = await factory.CreateClient().GetAsync("/scalar", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Redirect, root.StatusCode);
        Assert.Equal("/scalar", root.Headers.Location?.OriginalString);
        Assert.Equal(HttpStatusCode.OK, scalar.StatusCode);
    }

    [Fact]
    public async Task The_description_lists_the_apps_endpoints_but_not_the_monitors()
    {
        using var factory = Factory();

        var document = await factory.CreateClient().GetStringAsync("/openapi/v1.json", TestContext.Current.CancellationToken);

        Assert.Contains("\"/client-config\"", document);
        Assert.Contains("\"/app-updates/android\"", document);
        Assert.DoesNotContain("\"/health\"", document);
        Assert.DoesNotContain("\"/alive\"", document);
    }

    [Fact]
    public void It_doesn_t_start_without_its_connection_string()
    {
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("ConnectionStrings:Planner", ""));

        var error = Assert.Throws<InvalidOperationException>(() => factory.CreateClient());

        Assert.Contains("ConnectionStrings:Planner", error.Message);
    }

    /// <summary>A database nothing answers at, which gives up within a second.</summary>
    private static WebApplicationFactory<Program> Factory() =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("ConnectionStrings:Planner", "Host=127.0.0.1;Port=1;Database=unused;Timeout=1"));
}
