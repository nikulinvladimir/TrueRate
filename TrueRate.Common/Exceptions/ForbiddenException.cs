using Microsoft.AspNetCore.Http;

namespace TrueRate.Common.Exceptions;

public sealed class ForbiddenException : CustomeException
{
    public ForbiddenException(string message = "Forbidden")
        : base(message, StatusCodes.Status403Forbidden) { }
}

