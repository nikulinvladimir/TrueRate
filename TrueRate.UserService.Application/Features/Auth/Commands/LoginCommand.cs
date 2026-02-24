using MediatR;
using TrueRate.Common.Exceptions;
using TrueRate.Common.Models;
using TrueRate.UserService.Application.DTOs.Authorization;
using TrueRate.UserService.Application.Interfaces.Repositories;
using TrueRate.UserService.Application.Interfaces.Security;

namespace TrueRate.UserService.Application.Features.Auth.Commands;
public record LoginCommand(string Email, string Password) : IRequest<ResponseData<AuthResponseDto>>;

public class LoginHandler : IRequestHandler<LoginCommand, ResponseData<AuthResponseDto>>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwt;
    private readonly IRefreshTokenRepository _refresh;

    public LoginHandler(IUserRepository users, IPasswordHasher hasher, IJwtTokenService jwt, IRefreshTokenRepository refresh)
    {
        _users = users;
        _hasher = hasher;
        _jwt = jwt;
        _refresh = refresh;
    }

    public async Task<ResponseData<AuthResponseDto>> Handle(LoginCommand request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email, ct);

        if (user is null)
            throw new UnauthorizedException("Invalid credentials.");

        if (!_hasher.Verify(request.Password, user.PasswordHash, user.PasswordSalt))
            throw new UnauthorizedException("Invalid credentials.");

        var (accessToken, accessExp, _) = _jwt.CreateAccessToken(user.Id, user.Email);

        var refreshRaw = _jwt.CreateRefreshToken();
        var refreshHash = _jwt.HashRefreshToken(refreshRaw);
        var refreshExp = DateTime.UtcNow.AddDays(14);

        await _refresh.AddAsync(new Domain.Entities.RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshHash,
            ExpiresAtUtc = refreshExp
        }, ct);

        await _refresh.SaveChangesAsync(ct);

        return ResponseData<AuthResponseDto>.Ok(new AuthResponseDto(accessToken, accessExp, refreshRaw, refreshExp));
    }
}
