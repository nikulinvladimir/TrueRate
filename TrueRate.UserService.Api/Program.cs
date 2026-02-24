using TrueRate.Common.Extansions;
using TrueRate.Common.Middlewaries;
using TrueRate.UserService.Api.Extansions;
using TrueRate.UserService.Application.Extansions;
using TrueRate.UserService.Infrastructure.Extansions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddUserInfrastraction(builder.Configuration);
builder.Services.AddUserApplication();

builder.Services.AddTransient<GlobalExceptionMiddleware>();

builder.Services.AddControllers();
builder.Services.AddHealthChecks();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddBearerToSwagger("User service");


var app = builder.Build();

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

app.MapWellKnownEndpoints();

app.Run();
