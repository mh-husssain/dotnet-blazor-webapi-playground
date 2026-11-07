using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Shared.Contracts;

namespace webapi.Tests;

public class AuthApiTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public AuthApiTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetWorld_IsPublic()
    {
        var response = await _client.GetFromJsonAsync<HelloResponse>("api/hello/world");

        Assert.Equal("Hello, World!", response?.Message);
    }

    [Fact]
    public async Task Greet_WithoutToken_Returns401()
    {
        var response = await _client.PostAsJsonAsync("api/hello/greet", new HelloRequest { Name = "Sam" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("user", "wrong-password")]
    [InlineData("no-such-user", "password")]
    public async Task Login_WithBadCredentials_Returns401WithErrorBody(string username, string password)
    {
        var response = await _client.PostAsJsonAsync("api/auth/login", new LoginRequest { Username = username, Password = password });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ApiError>();
        Assert.Equal("authentication_error", error?.Type);
    }

    [Fact]
    public async Task Login_WithMissingFields_Returns400()
    {
        var response = await _client.PostAsJsonAsync("api/auth/login", new LoginRequest());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithSeededUser_IssuesTokenCarryingStoredRole()
    {
        var token = await LoginAsync();

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        Assert.Equal("webapi", jwt.Issuer);
        Assert.Contains("blazor", jwt.Audiences);
        Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.Name && c.Value == "user");
        Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.Role && c.Value == "User");
        Assert.InRange(jwt.ValidTo, DateTime.UtcNow.AddMinutes(55), DateTime.UtcNow.AddMinutes(65));
    }

    [Fact]
    public async Task Greet_WithToken_ReturnsGreeting()
    {
        var response = await SendGreetAsync("Sam", await LoginAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<HelloResponse>();
        Assert.Equal("Hello, Sam!", body?.Message);
    }

    [Theory]
    [InlineData("admin")]
    [InlineData("SYSTEM")]
    public async Task Greet_WithReservedName_Returns409(string name)
    {
        var response = await SendGreetAsync(name, await LoginAsync());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ApiError>();
        Assert.Equal("domain_error", error?.Type);
    }

    [Fact]
    public async Task Greet_WithTooShortName_Returns400WithFieldError()
    {
        var response = await SendGreetAsync("S", await LoginAsync());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(body.RootElement.GetProperty("errors").TryGetProperty("Name", out _));
    }

    [Fact]
    public async Task Greet_WithTamperedToken_Returns401()
    {
        var token = await LoginAsync();
        var tampered = token[..^4] + (token.EndsWith("AAAA") ? "BBBB" : "AAAA");

        var response = await SendGreetAsync("Sam", tampered);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private async Task<string> LoginAsync()
    {
        var response = await _client.PostAsJsonAsync("api/auth/login", new LoginRequest { Username = "user", Password = "password" });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        return body!.AccessToken;
    }

    private Task<HttpResponseMessage> SendGreetAsync(string name, string token)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "api/hello/greet")
        {
            Content = JsonContent.Create(new HelloRequest { Name = name })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return _client.SendAsync(request);
    }
}
