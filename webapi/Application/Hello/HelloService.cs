using Shared.Contracts;
using webapi.Domain.Exceptions;

namespace webapi.Application.Hello;

public class HelloService : IHelloService
{
    public HelloResponse Greet(HelloRequest request)
    {
        // Business logic
        if (request.Name.ToLowerInvariant() is "admin" or "system")
        {
            throw new DomainException("This name is reserved.");
        }

        return new HelloResponse
        {
            Message = $"Hello, {request.Name}!"
        };
    }
}