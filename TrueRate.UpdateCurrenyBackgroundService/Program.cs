using TrueRate.CurrencyService.Persistence.Extensions;
using TrueRate.UpdateCurrenyBackgroundService.BackgroundWorkers;
using TrueRate.UpdateCurrenyBackgroundService.Extensions;
using TrueRate.UpdateCurrenyBackgroundService.Tools;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCurrencyPersistence(builder.Configuration);

builder.Services.AddClientForCBR();

builder.Services.AddHostedService<StartupDelayHostedService>();

builder.Services.AddHostedService<UpdateCurrencyRateWorker>();


var app = builder.Build();

app.Run();
