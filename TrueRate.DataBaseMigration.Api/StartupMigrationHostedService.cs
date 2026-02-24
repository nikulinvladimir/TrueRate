using Microsoft.EntityFrameworkCore;
using TrueRate.CurrencyService.Persistence.Contexts;
using TrueRate.FinanceService.Infrastructure.Persistence;
using TrueRate.UserService.Infrastructure.Persistence;

namespace TrueRate.DataBaseMigration.Api;

public sealed class StartupMigrationHostedService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;
    private readonly ILogger<StartupMigrationHostedService> _logger;
    MigrationState _state;
    public StartupMigrationHostedService(
        IServiceProvider serviceProvider,
        IConfiguration configuration,
        ILogger<StartupMigrationHostedService> logger,
        MigrationState state)
    {
        _serviceProvider = serviceProvider;
        _configuration = configuration;
        _logger = logger;
        _state = state;
    }

    public async Task StartAsync(CancellationToken ct)
    {
        var retryCount = _configuration.GetValue("Migrator:RetryCount", 30);
        var retryDelaySeconds = _configuration.GetValue("Migrator:RetryDelaySeconds", 2);
        var delay = TimeSpan.FromSeconds(retryDelaySeconds);

        _logger.LogInformation("Starting migrations for 3 databases...");

        try
        {
            await ExecuteWithRetry(async () =>
            {
                using var scope = _serviceProvider.CreateScope();

                var usersDb = scope.ServiceProvider.GetRequiredService<UserDBContext>();
                var financeDb = scope.ServiceProvider.GetRequiredService<FinanceDBContext>();
                var currencyDb = scope.ServiceProvider.GetRequiredService<CurrencyDBContext>();

                _logger.LogInformation("Migrating UsersDb...");
                await usersDb.Database.MigrateAsync(ct);

                _logger.LogInformation("Migrating FinanceDb...");
                await financeDb.Database.MigrateAsync(ct);

                _logger.LogInformation("Migrating CurrencyRateDb...");
                await currencyDb.Database.MigrateAsync(ct);

            }, retryCount, delay, ct);

            _state.IsReady = true;
            _logger.LogInformation("All migrations applied successfully. Migrator is READY.");

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Migration failed. Migrator will stay NOT READY.");
        }
    }

    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;

    private async Task ExecuteWithRetry(Func<Task> action, int retryCount, TimeSpan delay, CancellationToken ct)
    {
        Exception? last = null;

        for (var attempt = 1; attempt <= retryCount; attempt++)
        {
            try
            {
                await action();
                return;
            }
            catch (Exception ex) when (!ct.IsCancellationRequested)
            {
                last = ex;
                _logger.LogWarning(ex, "Attempt {Attempt}/{RetryCount} failed. Retry in {Delay}...", attempt, retryCount, delay);
                await Task.Delay(delay, ct);
            }
        }

        throw new InvalidOperationException("All retry attempts failed.", last);
    }
}
