using Microsoft.EntityFrameworkCore;
using TrueRate.UserService.Domain.Entities;

namespace TrueRate.UserService.Infrastructure.Persistence;
public class UserDBContext : DbContext
{
    public UserDBContext(DbContextOptions<UserDBContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserDBContext).Assembly);
    }
}
