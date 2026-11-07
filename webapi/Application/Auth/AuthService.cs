using Microsoft.EntityFrameworkCore;
using Shared.Contracts;
using webapi.Application.Security;
using webapi.Infrastructure;

namespace webapi.Application.Auth;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly PasswordHasher _hasher;
    private readonly JwtTokenGenerator _jwt;

    public AuthService(AppDbContext db, PasswordHasher hasher, JwtTokenGenerator jwt)
    {
        _db = db;
        _hasher = hasher;
        _jwt = jwt;
    }

    public async Task<LoginResponse> Login(LoginRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

        // The same exception is thrown for an unknown user and a wrong password,
        // so the response does not reveal which usernames exist.
        if (user is null || !_hasher.Verify(request.Password, user.PasswordHash))
        {
            throw new InvalidCredentialsException();
        }

        return new LoginResponse
        {
            AccessToken = _jwt.GenerateToken(user.Username, user.Role)
        };
    }
}
