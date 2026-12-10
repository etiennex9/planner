using System.Net;
using System.Net.Http.Json;
using Planner.Contracts;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Planner.Api.Tests;

/// <summary>
/// <c>/client-config</c>, which tells the apps they've reached a Planner server (the Android app's server screen checks it)
/// and which each page asks once as it opens.
/// </summary>
public sealed class ClientConfigTests
{
    [Fact]
    public async Task It_names_the_app()
    {
        using var factory = Factory();

        var response = await factory.CreateClient().GetAsync("/client-config", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("""{"app":"planner"}""", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task It_reads_as_the_contract_the_apps_share()
    {
        using var factory = Factory();

        var config = await factory.CreateClient().GetFromJsonAsync<ClientConfig>("/client-config", TestContext.Current.CancellationToken);

        Assert.Equal(new ClientConfig(ClientConfig.Name), config);
    }

    [Fact]
    public async Task It_is_rate_limited()
    {
        using var factory = Factory(("RateLimiting:PermitLimit", "2"));
        var client = factory.CreateClient();
        var cancellationToken = TestContext.Current.CancellationToken;

        await client.GetAsync("/client-config", cancellationToken);
        await client.GetAsync("/client-config", cancellationToken);
        var third = await client.GetAsync("/client-config", cancellationToken);

        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
        Assert.NotNull(third.Headers.RetryAfter);
    }

    [Fact]
    public async Task It_is_in_the_API_s_description()
    {
        using var factory = Factory();

        var document = await factory.CreateClient().GetStringAsync("/openapi/v1.json", TestContext.Current.CancellationToken);

        Assert.Contains("\"/client-config\"", document);
    }

    private static WebApplicationFactory<Program> Factory(params (string Key, string Value)[] settings) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:Planner", "Host=localhost;Database=unused");
            foreach (var (key, value) in settings)
            {
                builder.UseSetting(key, value);
            }
        });
}
