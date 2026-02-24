using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using TrueRate.UserService.Infrastructure.Security;
using Xunit;

public class JwtTokenServiceTests
{
    private static (JwtTokenService sut, RsaSecurityKey rsaKey) CreateSut(int accessMinutes = 15)
    {
        var configData = new Dictionary<string, string?>
        {
            ["Jwt:Issuer"] = "TrueRateIssuer",
            ["Jwt:Audience"] = "TrueRateAudience",
            ["Jwt:AccessTokenMinutes"] = accessMinutes.ToString()
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configData)
            .Build();

        using var rsa = RSA.Create(2048);
        var rsaKey = new RsaSecurityKey(rsa)
        {
            KeyId = Guid.NewGuid().ToString("N")
        };

        var sut = new JwtTokenService(configuration, rsaKey);
        return (sut, rsaKey);
    }

    [Fact]
    public void CreateAccessToken_ReturnsTokenWithExpectedClaims_AndValidSignature()
    {
        // Arrange
        var (sut, rsaKey) = CreateSut(accessMinutes: 10);
        var userId = 42;
        var email = "user@example.com";

        var before = DateTime.UtcNow;

        // Act
        var (token, exp, jti) = sut.CreateAccessToken(userId, email);

        var after = DateTime.UtcNow;

        // Assert 
        Assert.False(string.IsNullOrWhiteSpace(token));
        Assert.False(string.IsNullOrWhiteSpace(jti));

        Assert.InRange(exp, before.AddMinutes(10).AddSeconds(-2), after.AddMinutes(10).AddSeconds(2));

        var handler = new JwtSecurityTokenHandler();
        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "TrueRateIssuer",
            ValidateAudience = true,
            ValidAudience = "TrueRateAudience",
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = rsaKey,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero // чтобы тест был строгий
        };

        var principal = handler.ValidateToken(token, parameters, out var validatedToken);
        Assert.NotNull(principal);
        Assert.IsType<JwtSecurityToken>(validatedToken);


        var sub = principal.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var mail = principal.FindFirstValue(JwtRegisteredClaimNames.Email);
        var jtiClaim = principal.FindFirstValue(JwtRegisteredClaimNames.Jti);

        Assert.Equal(userId.ToString(), sub);
        Assert.Equal(email, mail);
        Assert.Equal(jti, jtiClaim);


        var jwt = handler.ReadJwtToken(token);
        Assert.Equal("TrueRateIssuer", jwt.Issuer);
        Assert.Contains("TrueRateAudience", jwt.Audiences);
    }

    [Fact]
    public void CreateAccessToken_GeneratesDifferentJti_EachTime()
    {
        // Arrange
        var (sut, _) = CreateSut();
        var userId = 1;
        var email = "a@b.com";

        // Act
        var (_, _, jti1) = sut.CreateAccessToken(userId, email);
        var (_, _, jti2) = sut.CreateAccessToken(userId, email);

        // Assert
        Assert.NotEqual(jti1, jti2);
    }

    [Fact]
    public void CreateRefreshToken_ReturnsBase64UrlLikeString_AndIsRandom()
    {
        // Arrange
        var (sut, _) = CreateSut();

        // Act
        var t1 = sut.CreateRefreshToken();
        var t2 = sut.CreateRefreshToken();

        // Assert
        Assert.False(string.IsNullOrWhiteSpace(t1));
        Assert.False(string.IsNullOrWhiteSpace(t2));
        Assert.NotEqual(t1, t2);


        Assert.All(t1, ch =>
        {
            Assert.True(char.IsLetterOrDigit(ch) || ch == '-' || ch == '_');
        });


        Assert.InRange(t1.Length, 40, 60);
    }

    [Fact]
    public void HashRefreshToken_IsDeterministic_AndHexLengthIs64()
    {
        // Arrange
        var (sut, _) = CreateSut();

        // Act
        var h1 = sut.HashRefreshToken("abc");
        var h2 = sut.HashRefreshToken("abc");
        var h3 = sut.HashRefreshToken("abcd");

        // Assert
        Assert.Equal(h1, h2);
        Assert.NotEqual(h1, h3);

        Assert.Equal(64, h1.Length);

        Assert.All(h1, c => Assert.Contains(char.ToUpperInvariant(c), "0123456789ABCDEF"));
    }
}