using Microsoft.IdentityModel.Tokens;
using TrueRate.UserService.Application.Interfaces.Security;

namespace TrueRate.UserService.Infrastructure.Security;

public class JWKSService : IJWKSService
{

    RsaSecurityKey _rsa;

    public JWKSService(RsaSecurityKey rsa)
    {
        _rsa = rsa;
    }

    public JsonWebKey CreateSingleKeyJwks()
    {
        var jwk = JsonWebKeyConverter.ConvertFromRSASecurityKey(_rsa);
        jwk.Use = "sig";
        jwk.Alg = SecurityAlgorithms.RsaSha256;
        jwk.Kid = _rsa.KeyId;
        return jwk;
    }

}
