using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TrueRate.FinanceService.Application.Abstractions.Security;

namespace TrueRate.FinanceService.Infrastructure.Security;
internal class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _http;

    public CurrentUserService(IHttpContextAccessor http)
    {
        _http = http;
    }

    public int UserId
    {
        get
        {
            var user = _http.HttpContext?.User;
            if (user?.Identity?.IsAuthenticated != true)
                throw new UnauthorizedAccessException("User is not authenticated.");

            // поддерживаем разные варианты
            var raw =
                user.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                user.FindFirst("sub")?.Value;

            if (string.IsNullOrWhiteSpace(raw) || !int.TryParse(raw, out var id))
                throw new UnauthorizedAccessException("Invalid user id claim.");

            return id;
        }
    }
}

