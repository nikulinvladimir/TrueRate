using Microsoft.Extensions.DependencyInjection;

namespace TrueRate.Common.Extansions;
public static class AuthorizationExtansion
{
    public static IServiceCollection AddOIDCDiscoveryAuthorization(this IServiceCollection services)
    {
        services.AddAuthentication("Bearer")
          .AddJwtBearer("Bearer", o =>
          {
              o.Authority = "http://users.api:8080";
              o.RequireHttpsMetadata = false;

              o.TokenValidationParameters = new()
              {
                  ValidateIssuer = true,
                  ValidIssuer = "http://users.api:8080",
                  ValidateAudience = true,
                  ValidAudience = "UserServiceClients",
                  ValidateLifetime = true,
                  ClockSkew = TimeSpan.FromSeconds(60),
                  ValidateIssuerSigningKey = true,

                  
              };

          });

        services.AddAuthorization();

        return services;
    }
}
