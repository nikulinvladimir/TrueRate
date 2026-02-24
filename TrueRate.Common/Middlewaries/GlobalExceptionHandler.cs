using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using TrueRate.Common.Exceptions;
using TrueRate.Common.Models;

namespace TrueRate.Common.Middlewaries;

public sealed class GlobalExceptionMiddleware : IMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(ILogger<GlobalExceptionMiddleware> logger)
    {
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception ex)
    {
        var traceId = context.TraceIdentifier;
        int statusCode = 500;
        string message = default!;

        if (ex is CustomeException)
        {
            statusCode = ((CustomeException)ex).StatusCode;
            message = ex.Message;
            _logger.LogWarning(ex, "Handled domain exception. TraceId={TraceId}", traceId);
        }
        else
        {
            message = "Internal server error";
            _logger.LogError(ex, "Unhandled exception. TraceId={TraceId}", traceId);
        }


        var payload = ResponseData<object>.Fail(message);


        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, JsonOptions));
    }


}
