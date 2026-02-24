using TrueRate.UserService.Application.Interfaces.Security;

namespace TrueRate.UserService.Api.Extansions;

public static class WellKnownEndpointsExtensions
{
    public static IEndpointRouteBuilder MapWellKnownEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/.well-known/openid-configuration",(IConfiguration configuration) =>
            {
                var issuer = configuration["Jwt:Issuer"];

                if (string.IsNullOrWhiteSpace(issuer))
                    return Results.Problem("Jwt:Issuer not configured");

                var jwksUri = $"{issuer}/.well-known/jwks.json";

                return Results.Ok(new
                {
                    jwks_uri = jwksUri
                });
            })
            .ExcludeFromDescription()
            .AllowAnonymous();


        app.MapGet("/.well-known/jwks.json",(IJWKSService jwk) =>
            {
                return Results.Ok(new
                {
                    keys = new[] { jwk.CreateSingleKeyJwks() }
                });
            })
             .ExcludeFromDescription()
            .AllowAnonymous();

        return app;
    }
}
