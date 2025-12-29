namespace Shared.Contracts;

public sealed record HelloResponse
{
    public string Message { get; init; } = string.Empty;
}
