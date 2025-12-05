using SurveyApi.Domain.Exceptions;

namespace SurveyApi.Domain.ValueObjects;

public class SurveyTitle
{
    public string Value { get; private set; }

    private SurveyTitle(string value)
    {
        Value = value;
    }

    public static SurveyTitle Create(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new SurveyValidationException("Title", "Survey title cannot be empty");

        if (title.Length > 200)
            throw new SurveyValidationException("Title", "Survey title cannot exceed 200 characters");

        return new SurveyTitle(title.Trim());
    }

    public override string ToString() => Value;
}

public class SurveyDescription
{
    public string Value { get; private set; }

    private SurveyDescription(string value)
    {
        Value = value;
    }

    public static SurveyDescription Create(string description)
    {
        if (description?.Length > 1000)
            throw new SurveyValidationException("Description", "Survey description cannot exceed 1000 characters");

        return new SurveyDescription(description?.Trim() ?? string.Empty);
    }

    public override string ToString() => Value;
}
