using System.Net;
using System.Net.Http.Json;
using Shared.Contracts;
using blazorwasm.Exceptions;

namespace blazorwasm.ApiClients;

/// <summary>
/// Typed client for the Hello endpoints. Converts the API's JSON error body into
/// <see cref="ApiException"/> so pages deal with one exception type.
/// </summary>
public class HelloApiClient : IHelloApiClient
{
    private readonly HttpClient _http;

    public HelloApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<HelloResponse> GetWorldAsync()
    {
        var response = await _http.GetFromJsonAsync<HelloResponse>("api/hello/world");
        return response ?? throw new InvalidOperationException("Response was null");
    }

    public async Task<HelloResponse> GreetAsync(HelloRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/hello/greet", request);

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<HelloResponse>()
                ?? throw new InvalidOperationException("Response was null");
        }

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new ApiException(new ApiError { Title = "Unauthorised", Detail = "Log in to use this endpoint." });
        }

        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            var error = await response.Content.ReadFromJsonAsync<ApiError>();
            throw new ApiException(error ?? new ApiError { Detail = "Business rule violation" });
        }

        response.EnsureSuccessStatusCode();
        throw new InvalidOperationException("Unreachable");
    }
}
