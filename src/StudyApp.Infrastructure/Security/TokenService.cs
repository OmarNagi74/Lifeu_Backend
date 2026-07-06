using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StudyApp.Application.Interfaces;
using StudyApp.Domain.Entities;

namespace StudyApp.Infrastructure.Security;

public class TokenService : ITokenService
{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config)
    {
        _config = config;
    }

    public string GenerateJwtToken(ApplicationUser user)
    {
        var secretKey = _config["JwtSettings:Secret"] ?? "SuperSecretKeyEnsureItsAtLeast32BytesLongForSecurityReasons!!";
        var issuer = _config["JwtSettings:Issuer"] ?? "StudyAppAPI";
        var audience = _config["JwtSettings:Audience"] ?? "StudyAppUsers";
        var expiryMinutes = double.Parse(_config["JwtSettings:ExpiryMinutes"] ?? "1440"); // Default 1 day (24 hours)

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
