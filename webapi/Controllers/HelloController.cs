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
}
