using TrueRate.Common.Extansions;
using TrueRate.Common.Middlewaries;
using TrueRate.FinanceService.Application.Extensions;
using TrueRate.FinanceService.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddHealthChecks();
builder.Services.AddOIDCDiscoveryAuthorization();

builder.Services.AddTransient<GlobalExceptionMiddleware>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddBearerToSwagger("Finance service");

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{ }

app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.MapControllers();

app.MapHealthChecks("/health");

app.Run();
