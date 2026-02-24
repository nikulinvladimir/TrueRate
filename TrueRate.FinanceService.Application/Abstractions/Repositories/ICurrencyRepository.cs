using TrueRate.FinanceService.Application.Models;

namespace TrueRate.FinanceService.Application.Abstractions.Repositories;
public interface ICurrencyRepository
{
    Task<IReadOnlyList<Currency>> GetAllAsync(CancellationToken ct);
    Task<Currency?> GetByIdAsync(int id, CancellationToken ct);
}
