using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Planner.Contracts;

namespace Planner.UI.Services;

public enum ApiError
{
    None,
    NotFound,
    RateLimited,

    /// <summary>The API refused the request as it was asked (400): a value out of range, say.</summary>
    Invalid,

    /// <summary>The API understood the request but can't answer it (422).</summary>
    Unprocessable,

    /// <summary>A service the API relies on is down (503): it may answer again shortly.</summary>
    Unavailable,

    Failed,
}

/// <param name="RetryAfter">With <see cref="ApiError.RateLimited"/>: how long the API asked to wait.</param>
/// <param name="LastModified">The response's <c>Last-Modified</c>, on the endpoints that say it.</param>
public sealed record ApiResult<T>(T? Value, ApiError Error = ApiError.None, TimeSpan? RetryAfter = null, DateTimeOffset? LastModified = null)
{
    public bool IsSuccess => Error == ApiError.None;
}

/// <summary>Read calls to Planner.Api. Failures come back as <see cref="ApiResult{T}"/>; only cancellation throws.</summary>
public sealed class PlannerApiClient(HttpClient http)
{
    private static readonly TimeSpan DefaultRetryAfter = TimeSpan.FromSeconds(10);

    /// <summary>
    /// What the app needs of the server's settings (<c>/client-config</c>). Each page asks it once as it opens, which is
    /// also how the server counts its visits (docs/usage.md) and how the page knows it can reach it.
    /// </summary>
    public Task<ApiResult<ClientConfig>> GetClientConfigAsync(CancellationToken cancellationToken) =>
        GetAsync("client-config", PlannerJsonContext.Default.ClientConfig, cancellationToken);

    private Task<ApiResult<T>> GetAsync<T>(string path, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken) =>
        GetAsync(http, path, typeInfo, cancellationToken);

    /// <summary>A GET of JSON as an <see cref="ApiResult{T}"/>; also used for the release notes (<see cref="HttpReleaseNotesSource"/>).</summary>
    internal static async Task<ApiResult<T>> GetAsync<T>(HttpClient http, string path, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await http.GetAsync(path, cancellationToken);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return new ApiResult<T>(default, ApiError.NotFound);
            }

            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                return new ApiResult<T>(default, ApiError.RateLimited, response.Headers.RetryAfter?.Delta ?? DefaultRetryAfter);
            }

            if (!response.IsSuccessStatusCode)
            {
                return new ApiResult<T>(default, response.StatusCode switch
                {
                    HttpStatusCode.BadRequest => ApiError.Invalid,
                    HttpStatusCode.UnprocessableEntity => ApiError.Unprocessable,
                    HttpStatusCode.ServiceUnavailable => ApiError.Unavailable,
                    _ => ApiError.Failed,
                });
            }

            var value = await response.Content.ReadFromJsonAsync(typeInfo, cancellationToken);
            return value is null
                ? new ApiResult<T>(default, ApiError.Failed)
                : new ApiResult<T>(value, LastModified: response.Content.Headers.LastModified);
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException
                                       || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            // A timeout surfaces as TaskCanceledException without our token being cancelled.
            return new ApiResult<T>(default, ApiError.Failed);
        }
    }
}

/// <summary>Source-generated (trim-safe) serialization of the API's responses, with the API's web defaults (camelCase).</summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(ClientConfig))]
public sealed partial class PlannerJsonContext : JsonSerializerContext;
