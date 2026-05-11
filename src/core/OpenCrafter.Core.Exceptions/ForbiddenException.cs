namespace OpenCrafter.Core.Exceptions;

public class ForbiddenException : AppBaseException
{
    public ForbiddenException(string message = "Forbidden")
        : base(message, 403, "FORBIDDEN") { }
}
