using SurveyApi.Domain.Common;
using SurveyApi.Domain.Enums;

namespace SurveyApi.Domain.Entities;

public class Question : BaseEntity
{
    public string Text { get; set; } = string.Empty;
    public QuestionType Type { get; set; }
    public List<QuestionOption> Options { get; set; } = new();
    public bool Required { get; set; }
    public int Order { get; set; }
    public string SurveyId { get; set; } = string.Empty;

    public static Question Create(string text, QuestionType type, int order, bool required = false)
    {
        return new Question
        {
            Text = text,
            Type = type,
            Order = order,
            Required = required,
            Options = new List<QuestionOption>()
        };
    }
}

public class QuestionOption
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Text { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
