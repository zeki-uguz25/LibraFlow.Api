namespace OpenCrafter.Core.Exceptions;

public abstract class AppBaseException : Exception
{
    public int StatusCode { get; }
    public string ErrorCode { get; }

    protected AppBaseException(string message, int statusCode, string errorCode) : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }
}
