using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using TrueRate.UserService.Application.Interfaces.Security;
using TrueRate.UserService.Infrastructure.Models;

namespace TrueRate.UserService.Infrastructure.Security;

public class JwtTokenService : IJwtTokenService
{
    IConfiguration _configuration;
    private readonly RsaSecurityKey _rsaKey;
    public JwtTokenService(IConfiguration configuration, RsaSecurityKey rsaKey)
    {
        _configuration = configuration;
        _rsaKey = rsaKey;
    }

    public (string token, DateTime expiresAtUtc, string jti) CreateAccessToken(int userId, string email)
    {
        var opt = _configuration.GetSection("Jwt").Get<JwtOptions>()!;

       var creds = new SigningCredentials(_rsaKey, SecurityAlgorithms.RsaSha256);

        var jti = Guid.NewGuid().ToString("N");
        var now = DateTime.UtcNow;
        var exp = now.AddMinutes(opt.AccessTokenMinutes);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, email),
            new Claim(JwtRegisteredClaimNames.Jti, jti)
        };

        var token = new JwtSecurityToken(
            issuer: opt.Issuer,
            audience: opt.Audience,
            claims: claims,
            notBefore: now,
            expires: exp,
            signingCredentials: creds
        );

        return (new JwtSecurityTokenHandler().WriteToken(token), exp, jti);
    }

    public string CreateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Base64UrlEncoder.Encode(bytes);
    }

    public string HashRefreshToken(string refreshTokenRaw)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(refreshTokenRaw));
        return Convert.ToHexString(bytes);
    }
}
