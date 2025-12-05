using SurveyApi.Domain.Common;
using SurveyApi.Domain.Enums;
using SurveyApi.Domain.Exceptions;

namespace SurveyApi.Domain.Entities;

public class Survey : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<Question> Questions { get; set; } = new();
    public SurveyStatus Status { get; set; } = SurveyStatus.Draft;

    public static Survey Create(string title, string description)
    {
        return new Survey
        {
            Title = title,
            Description = description,
            Status = SurveyStatus.Draft,
            Questions = new List<Question>()
        };
    }

    public void AddQuestion(Question question)
    {
        question.SurveyId = Id;
        Questions.Add(question);
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveQuestion(string questionId)
    {
        Questions.RemoveAll(q => q.Id == questionId);
        UpdatedAt = DateTime.UtcNow;
    }

    public void Publish()
    {
        if (Questions.Count == 0)
            throw new SurveyPublishException("Survey must have at least one question before publishing");

        Status = SurveyStatus.Published;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Archive()
    {
        Status = SurveyStatus.Archived;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(string title, string description)
    {
        Title = title;
        Description = description;
        UpdatedAt = DateTime.UtcNow;
    }
}
