using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TrueRate.CurrencyService.Persistence.Contexts;

namespace TrueRate.CurrencyService.Persistence.Extensions;
public static class DependencyInjection
{
    public static IServiceCollection AddCurrencyPersistence(this IServiceCollection services, IConfiguration configuration)
    {

        services.AddDbContext<CurrencyDBContext>(opt =>
            opt.UseNpgsql(configuration.GetConnectionString("CurrencyDb")));

        return services;
    }
}
