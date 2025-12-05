namespace SurveyApi.Domain.Exceptions;

/// <summary>
/// Exception thrown when a survey is not found
/// </summary>
public class SurveyNotFoundException : DomainException
{
    public string SurveyId { get; }

    public SurveyNotFoundException(string surveyId) 
        : base($"Survey with id '{surveyId}' was not found.")
    {
        SurveyId = surveyId;
    }

    public SurveyNotFoundException(string surveyId, string message) 
        : base(message)
    {
        SurveyId = surveyId;
    }
}
