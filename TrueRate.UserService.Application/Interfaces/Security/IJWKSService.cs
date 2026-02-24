using Microsoft.IdentityModel.Tokens;

namespace TrueRate.UserService.Application.Interfaces.Security;
public interface IJWKSService
{
    JsonWebKey CreateSingleKeyJwks();
}