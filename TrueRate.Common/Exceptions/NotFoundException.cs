using Microsoft.AspNetCore.Http;

namespace TrueRate.Common.Exceptions;

public sealed class NotFoundException : CustomeException
{
    public NotFoundException(string message = "Resource not found")
        : base(message, StatusCodes.Status404NotFound) { }
}

