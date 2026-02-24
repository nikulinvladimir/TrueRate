using TrueRate.UserService.Domain.Entities;

namespace TrueRate.UserService.Application.Interfaces.Repositories;
public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken token, CancellationToken ct);
    Task<RefreshToken?> GetValidByHashAsync(string tokenHash, CancellationToken ct);
    Task RevokeAsync(RefreshToken token, DateTime revokedAtUtc, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
