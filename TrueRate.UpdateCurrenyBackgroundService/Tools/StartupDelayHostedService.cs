namespace TrueRate.UpdateCurrenyBackgroundService.Tools;

public class StartupDelayHostedService : IHostedService
{
    public async Task StartAsync(CancellationToken ct)
    {
        await Task.Delay(TimeSpan.FromSeconds(5), ct);
    }

    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
}
