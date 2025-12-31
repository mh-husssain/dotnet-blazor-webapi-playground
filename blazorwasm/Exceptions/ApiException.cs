using Shared.Contracts;

namespace blazorwasm.Exceptions;

/// <summary>
/// Client-side exception wrapping API error responses.
/// This is NOT a domain exception - it's a transport-layer error handler.
/// </summary>
public class ApiException : Exception
{
    public ApiError Error { get; }

    public ApiException(ApiError error) 
        : base(error.Detail ?? error.Title ?? "API error occurred")
    {
        Error = error;
    }
}
