using Microsoft.AspNetCore.Mvc;
using Shared.Contracts;

namespace webapi.Controllers;

[ApiController]
[Route("api/hello")]
public class HelloController : ControllerBase
{
    [HttpGet("world")]
    public ActionResult<HelloResponse> Get()
    {
        return Ok(new HelloResponse
        {
            Message = "Hello from the API"
        });
    }

    [HttpPost("greet")]
    public ActionResult<HelloResponse> Greet([FromBody] HelloRequest request)
    {
        // If invalid, automatic 400 BadRequest with error details
        return Ok(new HelloResponse
        {
            Message = $"Hello, {request.Name}!"
        });
    }
}