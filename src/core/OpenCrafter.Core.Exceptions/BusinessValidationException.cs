namespace OpenCrafter.Core.Exceptions;

public class BusinessValidationException : AppBaseException
{
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public BusinessValidationException(string message, IDictionary<string, string[]>? errors = null)
        : base(message, 422, "VALIDATION_ERROR")
    {
        Errors = (errors ?? new Dictionary<string, string[]>()).AsReadOnly();
    }

    public BusinessValidationException(IDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.", 422, "VALIDATION_ERROR")
    {
        Errors = errors.AsReadOnly();
    }
}
