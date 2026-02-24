using Microsoft.EntityFrameworkCore;
using TrueRate.UserService.Application.Interfaces.Repositories;
using TrueRate.UserService.Domain.Entities;
using TrueRate.UserService.Infrastructure.Persistence;

namespace TrueRate.UserService.Infrastructure.Repositories;
public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly UserDBContext _db;
    public RefreshTokenRepository(UserDBContext db) => _db = db;

    public async Task AddAsync(RefreshToken token, CancellationToken ct) =>
        await _db.RefreshTokens.AddAsync(token, ct);

    public async Task<RefreshToken?> GetValidByHashAsync(string tokenHash, CancellationToken ct) =>
       await _db.RefreshTokens.FirstOrDefaultAsync(x =>
            x.TokenHash == tokenHash &&
            x.RevokedAtUtc == null &&
            x.ExpiresAtUtc > DateTime.UtcNow, ct);

    public Task RevokeAsync(RefreshToken token, DateTime revokedAtUtc, CancellationToken ct)
    {
        token.RevokedAtUtc = revokedAtUtc;
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(CancellationToken ct) => await _db.SaveChangesAsync(ct);
}
