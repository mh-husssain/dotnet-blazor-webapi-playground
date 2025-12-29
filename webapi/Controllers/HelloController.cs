using Microsoft.AspNetCore.Mvc;
using webapi.Models;

namespace webapi.Controllers
{
    [ApiController]
    [Route("api/hello")]
    public class HelloController : ControllerBase
    {
        [HttpGet("{name}")]
        public IActionResult Get(string name)
        {
            var response = new HelloResponse
            {
                Message = $"Hello {name}!",
                Timestamp = DateTime.UtcNow
            };

            return Ok(response);
        }
    }
}
