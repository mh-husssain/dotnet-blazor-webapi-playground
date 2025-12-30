using Shared.Contracts;

public interface IHelloApiClient
{
    Task<HelloResponse> GetWorldAsync();
    Task<HelloResponse> GreetAsync(HelloRequest request);
}
