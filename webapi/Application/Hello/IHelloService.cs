using Shared.Contracts;

namespace webapi.Application.Hello;

public interface IHelloService
{
    HelloResponse Greet(HelloRequest request);

    HelloResponse Hello()
    {
        return new HelloResponse
        {
            Message = "Hello, World!"
        };
    }
}