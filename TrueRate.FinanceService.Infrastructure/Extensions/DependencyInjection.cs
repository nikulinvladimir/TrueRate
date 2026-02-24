using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrueRate.FinanceService.Application.Abstractions.Repositories;
using TrueRate.FinanceService.Application.Abstractions.Security;
using TrueRate.FinanceService.Infrastructure.Persistence;
using TrueRate.FinanceService.Infrastructure.Repositories;
using TrueRate.FinanceService.Infrastructure.Security;

namespace TrueRate.FinanceService.Infrastructure.Extensions;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services.AddDbContext<FinanceDBContext>(opt =>
            opt.UseNpgsql(configuration.GetConnectionString("FinanceDb")));

        services.AddDbContext<CurrencyReadDbContext>(opt =>
            opt.UseNpgsql(configuration.GetConnectionString("CurrencyDb")));


        services.AddTransient<ICurrencyRepository, CurrencyRepository>();
        services.AddTransient<IUserRepository, UserRepository>();

        return services;
    }
}
