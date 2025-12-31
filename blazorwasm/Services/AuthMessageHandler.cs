using System.Net.Http.Headers;

public class AuthMessageHandler : DelegatingHandler
{
    private readonly AuthState _authState;

    public AuthMessageHandler(AuthState authState)
    {
        _authState = authState;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        Console.WriteLine($"[AuthMessageHandler] Request to: {request.RequestUri}");
        Console.WriteLine($"[AuthMessageHandler] IsAuthenticated: {_authState.IsAuthenticated}");
        
        if (_authState.IsAuthenticated)
        {
            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", _authState.AccessToken);
            Console.WriteLine($"[AuthMessageHandler] Token attached: {_authState.AccessToken?.Substring(0, Math.Min(20, _authState.AccessToken?.Length ?? 0))}...");
        }
        else
        {
            Console.WriteLine("[AuthMessageHandler] No token - not authenticated");
        }

        return base.SendAsync(request, cancellationToken);
    }
}