using Shared.Contracts;

namespace blazorwasm.ApiClients;

public interface IHelloApiClient
{
    Task<HelloResponse> GetWorldAsync();
    Task<HelloResponse> GreetAsync(HelloRequest request);
}
