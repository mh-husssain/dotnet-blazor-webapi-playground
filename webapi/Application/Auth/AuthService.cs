using Microsoft.EntityFrameworkCore;
using Shared.Contracts;
using webapi.Domain.Exceptions;
using webapi.Domain.Users;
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
        // Find user in database
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user == null)
        {
            throw new DomainException("Invalid username or password.");
        }

        // Verify password
        if (!_hasher.Verify(request.Password, user.PasswordHash))
        {
            throw new DomainException("Invalid username or password.");
        }

        // Generate JWT token
        var token = _jwt.GenerateToken(user.Username, "User");

        return new LoginResponse
        {
            AccessToken = token
        };
    }
}
// using Shared.Contracts;
// using webapi.Domain.Exceptions;
// using System.IdentityModel.Tokens.Jwt;
// using System.Security.Claims;
// using Microsoft.IdentityModel.Tokens;
// using System.Text;

// namespace webapi.Application.Auth;

// public class AuthService : IAuthService
// {
//     public LoginResponse Login(LoginRequest request)
//     {
//         // Hardcoded user for learning purposes
//         if (request.Username != "user" || request.Password != "password")
//         {
//             throw new DomainException("Invalid username or password.");
//         }

//         var claims = new[]
//         {
//             new Claim(ClaimTypes.Name, request.Username),
//             new Claim(ClaimTypes.Role, "User")
//         };

//         var key = new SymmetricSecurityKey(
//             Encoding.UTF8.GetBytes("THIS_IS_A_VERY_LONG_EXAMPLE_SECRET_KEY_FOR_JWT_TOKENS")
//         );

//         var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

//         var token = new JwtSecurityToken(
//             issuer: "webapi",
//             audience: "blazor",
//             claims: claims,
//             expires: DateTime.UtcNow.AddHours(1),
//             signingCredentials: creds
//         );

//         return new LoginResponse
//         {
//             AccessToken = new JwtSecurityTokenHandler().WriteToken(token)
//         };
//     }
// }