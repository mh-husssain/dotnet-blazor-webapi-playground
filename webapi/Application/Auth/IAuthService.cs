using Shared.Contracts;

namespace webapi.Application.Auth;
public interface IAuthService
{
    LoginResponse Login(LoginRequest request);
}