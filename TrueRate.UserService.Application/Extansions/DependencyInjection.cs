using Microsoft.Extensions.DependencyInjection;
using TrueRate.UserService.Application.Features.Auth.Commands;

namespace TrueRate.UserService.Application.Extansions;
public static class DependencyInjection
{
    public static IServiceCollection AddUserApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        return services;
    }
}
