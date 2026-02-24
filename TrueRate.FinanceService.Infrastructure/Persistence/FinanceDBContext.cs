using Microsoft.EntityFrameworkCore;
using TrueRate.FinanceService.Domain.Entities;

namespace TrueRate.FinanceService.Infrastructure.Persistence;
public class FinanceDBContext : DbContext
{
    public FinanceDBContext(DbContextOptions<FinanceDBContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<FavoriteCurrency> FavoriteCurrencies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FinanceDBContext).Assembly);
    }
}
