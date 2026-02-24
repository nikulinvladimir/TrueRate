using Microsoft.EntityFrameworkCore;
using TrueRate.CurrencyService.Persistence.Contexts;
using TrueRate.DataBaseMigration.Api;
using TrueRate.FinanceService.Infrastructure.Persistence;
using TrueRate.UserService.Infrastructure.Persistence;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();

builder.Services.AddSingleton<MigrationState>();

builder.Services.AddDbContext<UserDBContext>(opt =>
opt.UseNpgsql(builder.Configuration.GetConnectionString("UserDb"),
    npgsql => npgsql.MigrationsAssembly(typeof(UserDBContext).Assembly.FullName)));

builder.Services.AddDbContext<FinanceDBContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("FinanceDb"),
        npgsql => npgsql.MigrationsAssembly(typeof(FinanceDBContext).Assembly.FullName)));

builder.Services.AddDbContext<CurrencyDBContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("CurrencyDb"),
        npgsql => npgsql.MigrationsAssembly(typeof(CurrencyDBContext).Assembly.FullName)));


builder.Services.AddHostedService<StartupMigrationHostedService>();

var app = builder.Build();


app.MapGet("/health", (MigrationState state) =>
{
    return state.IsReady ? Results.Ok("OK") : Results.StatusCode(503);
});

app.Run();



public sealed class MigrationState
{
    public volatile bool IsReady;
}