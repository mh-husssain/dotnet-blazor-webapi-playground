namespace blazorwasm.Services;

/// <summary>
/// Holds the current access token in memory for the lifetime of the browser tab.
/// </summary>
public class AuthState
{
    public string? AccessToken { get; private set; }

    public bool IsAuthenticated => !string.IsNullOrEmpty(AccessToken);

    public void SetToken(string token) => AccessToken = token;

    public void Clear() => AccessToken = null;
}
