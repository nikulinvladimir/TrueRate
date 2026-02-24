namespace TrueRate.UserService.Infrastructure.Models;

public record JwtOptions(
    string Issuer,
    string Audience,
    string Secret,
    string KeyId,
    string PrivetKey,
    string PublicKey,
    int AccessTokenMinutes
);
