namespace TrueRate.Common.Exceptions;
public abstract class CustomeException : Exception
{
    public int StatusCode { get; }

    protected CustomeException(string message, int statusCode, Exception? inner = null)
        : base(message, inner)
    {
        StatusCode = statusCode;
    }
}

