using Microsoft.AspNetCore.Http;

namespace TrueRate.Common.Exceptions;

public sealed class UnauthorizedException : CustomeException
{
    public UnauthorizedException(string message = "Unauthorized")
        : base(message, StatusCodes.Status401Unauthorized) { }
}

