using Microsoft.AspNetCore.Mvc;
using Shared.Contracts;
using webapi.Application.Auth;

namespace webapi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public ActionResult<LoginResponse> Login(LoginRequest request)
    {
        return Ok(_authService.Login(request));
    }
}
