using Microsoft.EntityFrameworkCore;
using TrueRate.CurrencyService.Domain.Entities;

namespace TrueRate.CurrencyService.Persistence.Contexts;

public class CurrencyDBContext : DbContext
{
    public CurrencyDBContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Currency> Currencies { get; set; }

}
