using Microsoft.EntityFrameworkCore;
using TrueRate.Common.Exceptions;
using TrueRate.FinanceService.Application.Abstractions.Repositories;
using TrueRate.FinanceService.Domain.Entities;
using TrueRate.FinanceService.Infrastructure.Persistence;

namespace TrueRate.FinanceService.Infrastructure.Repositories;
public sealed class UserRepository :IUserRepository
{
    private readonly FinanceDBContext _financeDBContext;

    public UserRepository(FinanceDBContext financeDBContext)
    {
        _financeDBContext = financeDBContext;
    }

    public Task<User?> GetUserWithFavoritesAsync(int userId, CancellationToken ct)
    {
        return _financeDBContext.Users
           .Include(x => x.FavoriteCurrencies)
           .FirstOrDefaultAsync(x => x.Id == userId, ct);
    }

    public Task SaveChangesAsync(CancellationToken ct) =>
       _financeDBContext.SaveChangesAsync(ct);

    public void AddOrUpdateUser(User user)
    { 
        if(user.Id == 0)
            _financeDBContext.Users.Add(user);
        else
            _financeDBContext.Update(user);
    
    }
}
