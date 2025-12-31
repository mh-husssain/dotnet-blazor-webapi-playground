using Microsoft.AspNetCore.Authorization;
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
        return Ok(_helloService.Hello());
    }

    [Authorize]
    [HttpPost("greet")]
    public ActionResult<HelloResponse> Greet([FromBody] HelloRequest request)
    {
        return Ok(_helloService.Greet(request));
    }
}