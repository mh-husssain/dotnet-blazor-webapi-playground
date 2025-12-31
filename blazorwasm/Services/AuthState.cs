public class AuthState
{
    public string? AccessToken { get; private set; }

    public bool IsAuthenticated => !string.IsNullOrEmpty(AccessToken);

    public void SetToken(string token)
    {
        AccessToken = token;
        Console.WriteLine($"[AuthState] Token set. IsAuthenticated: {IsAuthenticated}");
        Console.WriteLine($"[AuthState] Token: {token?.Substring(0, Math.Min(20, token?.Length ?? 0))}...");
    }

    public void Clear()
    {
        AccessToken = null;
        Console.WriteLine("[AuthState] Token cleared");
    }
}