using Microsoft.EntityFrameworkCore;
using TrueRate.FinanceService.Application.Models;

namespace TrueRate.FinanceService.Infrastructure.Persistence;
public class CurrencyReadDbContext : DbContext
{
    public CurrencyReadDbContext(DbContextOptions<CurrencyReadDbContext> options) : base(options)
    {
    }

    public DbSet<Currency> Currencies { get; set; }
}
