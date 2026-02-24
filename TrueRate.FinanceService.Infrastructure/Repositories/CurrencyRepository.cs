using Microsoft.EntityFrameworkCore;
using TrueRate.FinanceService.Application.Abstractions.Repositories;
using TrueRate.FinanceService.Application.Models;
using TrueRate.FinanceService.Infrastructure.Persistence;

namespace TrueRate.FinanceService.Infrastructure.Repositories;
public sealed class CurrencyRepository : ICurrencyRepository
{
    private readonly CurrencyReadDbContext _db;

    public CurrencyRepository(CurrencyReadDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Currency>> GetAllAsync(CancellationToken ct)
    {
        return await _db.Currencies
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(ct);
    }

    public async Task<Currency?> GetByIdAsync(int id,CancellationToken ct)
    {
        return await _db.Currencies
            .AsNoTracking()
            .FirstOrDefaultAsync(x=>x.Id == id, ct);
    }
}
