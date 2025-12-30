using System.Net.Http.Json;
using Shared.Contracts;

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

        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<HelloResponse>())!;
    }
}