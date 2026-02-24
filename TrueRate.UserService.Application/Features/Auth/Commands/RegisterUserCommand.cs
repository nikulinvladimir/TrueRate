using MediatR;
using TrueRate.Common.Exceptions;
using TrueRate.Common.Models;
using TrueRate.UserService.Application.DTOs.Authorization;
using TrueRate.UserService.Application.Interfaces.Repositories;
using TrueRate.UserService.Application.Interfaces.Security;
using TrueRate.UserService.Domain.Entities;

namespace TrueRate.UserService.Application.Features.Auth.Commands;
public record RegisterUserCommand(string Email, string Password) : IRequest<ResponseData<AuthResponseDto>>;

public class RegisterUserHandler : IRequestHandler<RegisterUserCommand, ResponseData<AuthResponseDto>>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwt;
    private readonly IRefreshTokenRepository _refresh;

    public RegisterUserHandler(IUserRepository users, IPasswordHasher hasher, IJwtTokenService jwt, IRefreshTokenRepository refresh)
    {
        _users = users;
        _hasher = hasher;
        _jwt = jwt;
        _refresh = refresh;
    }

    public async Task<ResponseData<AuthResponseDto>> Handle(RegisterUserCommand request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _users.EmailExistsAsync(email, ct))
            throw new AlreadyExistException("Email already exists.");

        var (hash, salt) = _hasher.Hash(request.Password);

        var user = new User
        {
            Email = email,
            PasswordHash = hash,
            PasswordSalt = salt
        };

        await _users.AddAsync(user, ct);
        await _users.SaveChangesAsync(ct);

        var (accessToken, accessExp, _) = _jwt.CreateAccessToken(user.Id, user.Email);
        var refreshRaw = _jwt.CreateRefreshToken();
        var refreshHash = _jwt.HashRefreshToken(refreshRaw);
        var refreshExp = DateTime.UtcNow.AddDays(14);

        await _refresh.AddAsync(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshHash,
            ExpiresAtUtc = refreshExp
        }, ct);

        await _refresh.SaveChangesAsync(ct);

        return ResponseData<AuthResponseDto>.Ok(new AuthResponseDto(accessToken, accessExp, refreshRaw, refreshExp));
    }
}
