namespace TrueRate.UserService.Application.DTOs.Authorization;
public record AuthResponseDto(
    string AccessToken,
    DateTime AccessExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshExpiresAtUtc
);
