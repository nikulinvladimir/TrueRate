namespace TrueRate.UserService.Application.Interfaces.Security;
public interface IJwtTokenService
{
    (string token, DateTime expiresAtUtc, string jti) CreateAccessToken(int userId, string email);
    string CreateRefreshToken();
    string HashRefreshToken(string refreshTokenRaw);
}
