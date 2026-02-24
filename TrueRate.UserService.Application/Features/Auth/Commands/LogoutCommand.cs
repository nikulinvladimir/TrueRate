using MediatR;
using TrueRate.UserService.Application.Interfaces.Repositories;
using TrueRate.UserService.Application.Interfaces.Security;

namespace TrueRate.UserService.Application.Features.Auth.Commands;
public record LogoutCommand(int UserId, string RefreshToken) : IRequest;

public class LogoutHandler : IRequestHandler<LogoutCommand>
{
    private readonly IRefreshTokenRepository _refresh;
    private readonly IJwtTokenService _jwt;

    public LogoutHandler(IRefreshTokenRepository refresh, IJwtTokenService jwt)
    {
        _refresh = refresh;
        _jwt = jwt;
    }

    public async Task Handle(LogoutCommand request, CancellationToken ct)
    {
        var hash = _jwt.HashRefreshToken(request.RefreshToken);
        var token = await _refresh.GetValidByHashAsync(hash, ct);

        if (token is null || token.UserId != request.UserId)
            return;

        await _refresh.RevokeAsync(token, DateTime.UtcNow, ct);
        await _refresh.SaveChangesAsync(ct);
    }
}
