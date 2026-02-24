using TrueRate.UserService.Domain.Entities;
using TrueRate.UserService.Infrastructure.Repositories;

public class UserRepositoryTests
{
    [Fact]
    public async Task Add_Then_GetByEmail_ReturnsUser()
    {
        using var factory = new TestDbFactory();
        using var ctx = factory.CreateContext();

        var repo = new UserRepository(ctx);

        var user = new User
        {
            Email = "test@example.com",
            PasswordHash = new byte[] { 1, 2 },
            PasswordSalt = new byte[] { 3, 4 }
        };

        await repo.AddAsync(user, CancellationToken.None);
        await repo.SaveChangesAsync(CancellationToken.None);

        var loaded = await repo.GetByEmailAsync("test@example.com", CancellationToken.None);

        Assert.NotNull(loaded);
        Assert.Equal("test@example.com", loaded!.Email);
        Assert.NotEqual(0, loaded.Id);
    }

    [Fact]
    public async Task EmailExists_ReturnsTrue_WhenUserExists()
    {
        using var factory = new TestDbFactory();
        using var ctx = factory.CreateContext();

        var repo = new UserRepository(ctx);

        await repo.AddAsync(new User
        {
            Email = "exists@example.com",
            PasswordHash = new byte[] { 1 },
            PasswordSalt = new byte[] { 2 }
        }, CancellationToken.None);

        await repo.SaveChangesAsync(CancellationToken.None);

        var exists = await repo.EmailExistsAsync("exists@example.com", CancellationToken.None);

        Assert.True(exists);
    }

    [Fact]
    public async Task EmailExists_ReturnsFalse_WhenUserDoesNotExist()
    {
        using var factory = new TestDbFactory();
        using var ctx = factory.CreateContext();

        var repo = new UserRepository(ctx);

        var exists = await repo.EmailExistsAsync("none@example.com", CancellationToken.None);

        Assert.False(exists);
    }

    [Fact]
    public async Task GetByEmailAsync_IsNoTracking()
    {
        using var factory = new TestDbFactory();
        using var ctx = factory.CreateContext();

        var repo = new UserRepository(ctx);

        var user = new User
        {
            Email = "track@test.com",
            PasswordHash = new byte[] { 1 },
            PasswordSalt = new byte[] { 2 }
        };

        await repo.AddAsync(user, CancellationToken.None);
        await repo.SaveChangesAsync(CancellationToken.None);

        var loaded = await repo.GetByEmailAsync("track@test.com", CancellationToken.None);

        var entry = ctx.Entry(loaded!);
        Assert.Equal(Microsoft.EntityFrameworkCore.EntityState.Detached, entry.State);
    }

    [Fact]
    public async Task GetById_ReturnsTrackedEntity()
    {
        using var factory = new TestDbFactory();
        using var ctx = factory.CreateContext();

        var repo = new UserRepository(ctx);

        var user = new User
        {
            Email = "id@test.com",
            PasswordHash = new byte[] { 1 },
            PasswordSalt = new byte[] { 2 }
        };

        await repo.AddAsync(user, CancellationToken.None);
        await repo.SaveChangesAsync(CancellationToken.None);

        var loaded = await repo.GetByIdAsync(user.Id, CancellationToken.None);

        Assert.NotNull(loaded);

        var entry = ctx.Entry(loaded!);
        Assert.NotEqual(Microsoft.EntityFrameworkCore.EntityState.Detached, entry.State);
    }
}