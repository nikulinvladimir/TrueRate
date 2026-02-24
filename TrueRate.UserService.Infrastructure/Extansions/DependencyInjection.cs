using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;
using System.Text;
using TrueRate.UserService.Application.Interfaces.Repositories;
using TrueRate.UserService.Application.Interfaces.Security;
using TrueRate.UserService.Infrastructure.Models;
using TrueRate.UserService.Infrastructure.Persistence;
using TrueRate.UserService.Infrastructure.Repositories;
using TrueRate.UserService.Infrastructure.Security;

namespace TrueRate.UserService.Infrastructure.Extansions;
public static class DependencyInjection
{
    public static IServiceCollection AddUserInfrastraction(this IServiceCollection services, IConfiguration configuration)
    {

        services.AddDbContext<UserDBContext>(opt =>
            opt.UseNpgsql(configuration.GetConnectionString("UserDb")));


        services.AddRepository();

        services.AddSecurity(configuration);

        return services;
    }



    private static IServiceCollection AddRepository(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddTransient<IJWKSService, JWKSService>();


        return services;

    }

    private static IServiceCollection AddSecurity(this IServiceCollection services, IConfiguration configuration)
    {

        RSA rsa = RSA.Create();

        var opt = configuration.GetSection("Jwt").Get<JwtOptions>()!;

        rsa.ImportFromPem(opt.PrivetKey.ToCharArray());
        var rsaKey = new RsaSecurityKey(rsa) { KeyId = opt.KeyId };

        services.AddSingleton(rsaKey);


        var jwt = configuration.GetSection("Jwt").Get<JwtOptions>()!;
        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opt =>
            {
                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = rsaKey,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        services.AddAuthorization();


        services.AddTransient<IJWKSService, JWKSService>();
        services.AddSingleton<IPasswordHasher, PasswoedHaser>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();

        return services;

    }
}
