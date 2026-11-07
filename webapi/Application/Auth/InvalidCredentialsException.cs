namespace webapi.Application.Auth;

/// <summary>
/// Raised when a login attempt fails. Mapped to HTTP 401 rather than to the
/// 409 used for domain rule violations.
/// </summary>
public sealed class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException()
        : base("Invalid username or password.")
    {
    }
}
