namespace OpenCrafter.Core.Exceptions;

public class UnauthorizedException : AppBaseException
{
    public UnauthorizedException(string message = "Unauthorized")
        : base(message, 401, "UNAUTHORIZED") { }
}
