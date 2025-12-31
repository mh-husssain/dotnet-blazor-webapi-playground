using System.Net.Http.Json;
using Shared.Contracts;
using blazorwasm.Exceptions;

public class HelloApiClient : IHelloApiClient
{
    private readonly HttpClient _http;

    public HelloApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<HelloResponse> GetWorldAsync()
    {
        var response = await _http.GetFromJsonAsync<HelloResponse>(
            "http://localhost:5234/api/hello/world"
        );
        return response ?? throw new InvalidOperationException("Response was null");
    }

    public async Task<HelloResponse> GreetAsync(HelloRequest request)
    {
        var response = await _http.PostAsJsonAsync(
            "http://localhost:5234/api/hello/greet",
            request
        );

        if (response.IsSuccessStatusCode)
        {
            return (await response.Content.ReadFromJsonAsync<HelloResponse>())!;
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            var error = await response.Content.ReadFromJsonAsync<ApiError>();
            throw new ApiException(error ?? new ApiError { Detail = "Business rule violation" });
        }

        // For other non-success status codes, throw HttpRequestException
        response.EnsureSuccessStatusCode();
        return null!; // Never reached
    }
}