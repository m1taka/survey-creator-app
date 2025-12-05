namespace SurveyApi.Domain.Exceptions;

/// <summary>
/// Exception thrown when a survey cannot be published
/// </summary>
public class SurveyPublishException : DomainException
{
    public string SurveyId { get; }
    public string Reason { get; }

    public SurveyPublishException(string surveyId, string reason) 
        : base($"Cannot publish survey '{surveyId}': {reason}")
    {
        SurveyId = surveyId;
        Reason = reason;
    }

    public SurveyPublishException(string message) 
        : base(message)
    {
        SurveyId = string.Empty;
        Reason = message;
    }
}
