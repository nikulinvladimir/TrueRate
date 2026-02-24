using Microsoft.AspNetCore.Http;

namespace TrueRate.Common.Exceptions;

public sealed class AlreadyExistException : CustomeException
{
    public AlreadyExistException(string message = "Resource already exist") : 
        base(message, StatusCodes.Status400BadRequest)
    {
    }
}

