using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TrueRate.UserService.Infrastructure.Persistence;

public sealed class TestDbFactory : IDisposable
{
    private readonly SqliteConnection _connection;

    public TestDbFactory()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
    }

    public UserDBContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<UserDBContext>()
            .UseSqlite(_connection)
            .EnableSensitiveDataLogging()
            .Options;

        var ctx = new UserDBContext(options);
        ctx.Database.EnsureCreated();
        return ctx;
    }

    public void Dispose() => _connection.Dispose();
}