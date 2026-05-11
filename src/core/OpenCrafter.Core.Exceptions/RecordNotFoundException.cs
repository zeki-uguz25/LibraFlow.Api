namespace OpenCrafter.Core.Exceptions;

public class RecordNotFoundException : AppBaseException
{
    public RecordNotFoundException(string message)
        : base(message, 404, "RECORD_NOT_FOUND") { }
}
