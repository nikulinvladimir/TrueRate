using TrueRate.FinanceService.Domain.Entities;

namespace TrueRate.FinanceService.Application.Abstractions.Repositories;
public interface IUserRepository
{
    void AddOrUpdateUser(User user);
    Task<User?> GetUserWithFavoritesAsync(int userId, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
