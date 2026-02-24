using Microsoft.EntityFrameworkCore;
using System.Text;
using TrueRate.CurrencyService.Domain.Entities;
using TrueRate.CurrencyService.Persistence.Contexts;
using TrueRate.UpdateCurrenyBackgroundService.Tools;

namespace TrueRate.UpdateCurrenyBackgroundService.BackgroundWorkers;

public class UpdateCurrencyRateWorker : BackgroundService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<UpdateCurrencyRateWorker> _logger;

    public UpdateCurrencyRateWorker(
        IHttpClientFactory httpClientFactory,
        IServiceScopeFactory scopeFactory,
        ILogger<UpdateCurrencyRateWorker> logger)
    {
        _httpClientFactory = httpClientFactory;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {

        await RunOnce(stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = GetDelayUntilNextRun(new TimeOnly(0, 5, 0));

            _logger.LogInformation("Next run in {Delay}", delay);

            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (TaskCanceledException)
            {
                break;
            }

            await RunOnce(stoppingToken);
        }
    }

    private static TimeSpan GetDelayUntilNextRun(TimeOnly runAt)
    {
        var now = DateTimeOffset.Now;
        var todayRun = now.Date + runAt.ToTimeSpan();
        var next = todayRun > now ? todayRun : todayRun.AddDays(1);
        return next - now;
    }


    private async Task RunOnce(CancellationToken ct)
    {
        try
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            var _ = Encoding.GetEncoding("windows-1251");

            var client = _httpClientFactory.CreateClient("cbr");
            var bytes = await client.GetByteArrayAsync("scripts/XML_daily.asp", ct);

            Encoding encoding = Encoding.GetEncoding("windows-1251");
            string responseString = encoding.GetString(bytes, 0, bytes.Length);

            var rates = CurrencyParser.Parse(responseString);

            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<CurrencyDBContext>();

            await UpsertRates(db, rates, ct);

            _logger.LogInformation("CBR rates saved. Count={Count}", rates.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CBR worker failed");
        }
    }

    private static async Task UpsertRates(CurrencyDBContext db, List<CurrencyRate> rates, CancellationToken ct)
    {

        if (rates.Count == 0) return;

        var existing = await db.Currencies
            .ToListAsync(ct);

        var map = existing.ToDictionary(x => x.CharCode, StringComparer.OrdinalIgnoreCase);

        foreach (var r in rates)
        {
            if (map.TryGetValue(r.CharCode, out var e))
            {
                e.ValuteId = r.ValuteId;
                e.NumCode = r.NumCode;
                e.Name = r.Name;
                e.Nominal = r.Nominal;
                e.ValueRub = r.ValueRub;
            }
            else
            {
                db.Currencies.Add(new Currency
                {
                    ValuteId = r.ValuteId,
                    CharCode = r.CharCode,
                    NumCode = r.NumCode,
                    Name = r.Name,
                    Nominal = r.Nominal,
                    ValueRub = r.ValueRub,
                });
            }
        }

        await db.SaveChangesAsync(ct);
    }
}
