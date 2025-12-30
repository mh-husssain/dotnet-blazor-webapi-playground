using Microsoft.AspNetCore.Mvc;
using Shared.Contracts;
using webapi.Application.Hello;

namespace webapi.Controllers;

[ApiController]
[Route("api/hello")]
public class HelloController : ControllerBase
{
    private readonly IHelloService _helloService;

    public HelloController(IHelloService helloService)
    {
        _helloService = helloService;
    }


    [HttpGet("world")]
    public ActionResult<HelloResponse> Get()
    {
        var response = _helloService.Hello();
        return Ok(response);
    }

    [HttpPost("greet")]
    public ActionResult<HelloResponse> Greet([FromBody] HelloRequest request)
    {
        var response = _helloService.Greet(request);
        return Ok(response);
    }
}