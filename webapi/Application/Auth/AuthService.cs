using Shared.Contracts;
using webapi.Domain.Exceptions;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace webapi.Application.Auth;

public class AuthService : IAuthService
{
    public LoginResponse Login(LoginRequest request)
    {
        // Hardcoded user for learning purposes
        if (request.Username != "user" || request.Password != "password")
        {
            throw new DomainException("Invalid username or password.");
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, request.Username),
            new Claim(ClaimTypes.Role, "User")
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("THIS_IS_A_VERY_LONG_EXAMPLE_SECRET_KEY_FOR_JWT_TOKENS")
        );

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "webapi",
            audience: "blazor",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds
        );

        return new LoginResponse
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token)
        };
    }
}