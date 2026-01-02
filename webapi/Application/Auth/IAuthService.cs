using Shared.Contracts;

namespace webapi.Application.Auth;
public interface IAuthService
{
    Task<LoginResponse> Login(LoginRequest request);
}