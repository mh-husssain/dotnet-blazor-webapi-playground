using Shared.Contracts;

namespace webapi.Application.Hello;

public class HelloService : IHelloService
{
    public HelloResponse Greet(HelloRequest request)
    {
        // Business logic
        return new HelloResponse
        {
            Message = $"Hello, {request.Name}!"
        };
    }
}