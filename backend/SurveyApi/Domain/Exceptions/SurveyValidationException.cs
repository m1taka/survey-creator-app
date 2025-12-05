namespace SurveyApi.Domain.Exceptions;

/// <summary>
/// Exception thrown when domain validation fails
/// </summary>
public class SurveyValidationException : DomainException
{
    public IDictionary<string, string[]> Errors { get; }

    public SurveyValidationException(string message) 
        : base(message)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public SurveyValidationException(string message, IDictionary<string, string[]> errors) 
        : base(message)
    {
        Errors = errors;
    }

    public SurveyValidationException(string propertyName, string errorMessage) 
        : base($"Validation failed for {propertyName}: {errorMessage}")
    {
        Errors = new Dictionary<string, string[]>
        {
            { propertyName, new[] { errorMessage } }
        };
    }
}
