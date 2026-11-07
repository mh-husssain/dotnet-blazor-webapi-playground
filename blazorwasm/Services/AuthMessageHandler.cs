using System.Net.Http.Headers;

namespace blazorwasm.Services;

/// <summary>
/// Attaches the bearer token, when one is held, to every outgoing API request.
/// </summary>
public class AuthMessageHandler : DelegatingHandler
{
    private readonly AuthState _authState;

    public AuthMessageHandler(AuthState authState)
    {
        _authState = authState;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (_authState.IsAuthenticated)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _authState.AccessToken);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
