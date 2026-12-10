using System.Net;
using Planner.Contracts;
using Planner.UI.Services;

namespace Planner.UI.Tests;

public class PlannerApiClientTests
{
    [Fact]
    public async Task The_server_s_settings_name_the_app()
    {
        var (client, requests) = Client(_ => TestHttp.Json("""{"app":"planner"}"""));

        var result = await client.GetClientConfigAsync(TestContext.Current.CancellationToken);

        Assert.Equal(new ClientConfig("planner"), result.Value);
        Assert.Equal("/client-config", Assert.Single(requests).RequestUri!.AbsolutePath);
    }

    [Fact]
    public async Task Last_modified_is_kept_when_the_API_says_it()
    {
        var at = new DateTimeOffset(2026, 10, 16, 12, 5, 41, TimeSpan.Zero);
        var (client, _) = Client(_ =>
        {
            var response = TestHttp.Json("""{"app":"planner"}""");
            response.Content.Headers.LastModified = at;
            return response;
        });

        var result = await client.GetClientConfigAsync(TestContext.Current.CancellationToken);

        Assert.Equal(at, result.LastModified);
    }

    [Fact]
    public async Task Rate_limit_carries_retry_after()
    {
        var (client, _) = Client(_ =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
            response.Headers.RetryAfter = new System.Net.Http.Headers.RetryConditionHeaderValue(TimeSpan.FromSeconds(17));
            return response;
        });

        var result = await client.GetClientConfigAsync(TestContext.Current.CancellationToken);

        Assert.Equal(ApiError.RateLimited, result.Error);
        Assert.Equal(TimeSpan.FromSeconds(17), result.RetryAfter);
    }

    [Theory]
    [InlineData(HttpStatusCode.NotFound, ApiError.NotFound)]
    [InlineData(HttpStatusCode.BadRequest, ApiError.Invalid)]
    [InlineData(HttpStatusCode.UnprocessableEntity, ApiError.Unprocessable)]
    [InlineData(HttpStatusCode.ServiceUnavailable, ApiError.Unavailable)]
    [InlineData(HttpStatusCode.InternalServerError, ApiError.Failed)]
    [InlineData(HttpStatusCode.BadGateway, ApiError.Failed)]
    public async Task Error_statuses_map_to_errors(HttpStatusCode status, ApiError expected)
    {
        var (client, _) = Client(_ => new HttpResponseMessage(status));

        var result = await client.GetClientConfigAsync(TestContext.Current.CancellationToken);

        Assert.Equal(expected, result.Error);
    }

    [Fact]
    public async Task Network_failure_is_an_error_not_an_exception()
    {
        var (client, _) = Client(_ => throw new HttpRequestException("connection refused"));

        var result = await client.GetClientConfigAsync(TestContext.Current.CancellationToken);

        Assert.Equal(ApiError.Failed, result.Error);
    }

    [Fact]
    public async Task An_answer_that_isn_t_JSON_is_an_error()
    {
        var (client, _) = Client(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("<html></html>") });

        var result = await client.GetClientConfigAsync(TestContext.Current.CancellationToken);

        Assert.Equal(ApiError.Failed, result.Error);
    }

    private static (PlannerApiClient Client, List<HttpRequestMessage> Requests) Client(Func<HttpRequestMessage, HttpResponseMessage> respond)
    {
        var http = new TestHttp(respond);
        return (new PlannerApiClient(new HttpClient(http) { BaseAddress = new Uri("http://api.test/") }), http.Requests);
    }
}
