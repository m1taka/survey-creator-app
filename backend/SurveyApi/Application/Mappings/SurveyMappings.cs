using SurveyApi.Application.DTOs;
using SurveyApi.Domain.Entities;
using SurveyApi.Domain.Enums;

namespace SurveyApi.Application.Mappings;

public static class SurveyMappings
{
    public static SurveyDto ToDto(this Survey survey)
    {
        return new SurveyDto
        {
            Id = survey.Id,
            Title = survey.Title,
            Description = survey.Description,
            Questions = survey.Questions.Select(q => q.ToDto()).ToList(),
            Status = survey.Status.ToString().ToLower(),
            CreatedAt = survey.CreatedAt,
            UpdatedAt = survey.UpdatedAt
        };
    }

    public static QuestionDto ToDto(this Question question)
    {
        return new QuestionDto
        {
            Id = question.Id,
            Text = question.Text,
            Type = ConvertQuestionTypeToString(question.Type),
            Options = question.Options.Select(o => new QuestionOptionDto
            {
                Id = o.Id,
                Text = o.Text,
                Value = o.Value
            }).ToList(),
            Required = question.Required,
            Order = question.Order
        };
    }

    public static Survey ToEntity(this CreateSurveyDto dto)
    {
        var survey = Survey.Create(dto.Title, dto.Description);
        
        foreach (var questionDto in dto.Questions)
        {
            var question = Question.Create(
                questionDto.Text,
                ParseQuestionType(questionDto.Type),
                questionDto.Order,
                questionDto.Required
            );
            
            question.Options = questionDto.Options.Select(o => new QuestionOption
            {
                Id = o.Id,
                Text = o.Text,
                Value = o.Value
            }).ToList();

            survey.AddQuestion(question);
        }

        return survey;
    }

    public static void UpdateFromDto(this Survey survey, UpdateSurveyDto dto)
    {
        survey.UpdateDetails(dto.Title, dto.Description);
        
        // Clear existing questions
        survey.Questions.Clear();
        
        // Add new questions
        foreach (var questionDto in dto.Questions)
        {
            var question = Question.Create(
                questionDto.Text,
                ParseQuestionType(questionDto.Type),
                questionDto.Order,
                questionDto.Required
            );
            
            question.Options = questionDto.Options.Select(o => new QuestionOption
            {
                Id = o.Id,
                Text = o.Text,
                Value = o.Value
            }).ToList();

            survey.AddQuestion(question);
        }
    }

    private static QuestionType ParseQuestionType(string type)
    {
        return type.ToLower() switch
        {
            "text" => QuestionType.Text,
            "multiple_choice" => QuestionType.MultipleChoice,
            "checkbox" => QuestionType.Checkbox,
            "rating" => QuestionType.Rating,
            "date" => QuestionType.Date,
            _ => QuestionType.Text
        };
    }

    private static string ConvertQuestionTypeToString(QuestionType type)
    {
        return type switch
        {
            QuestionType.Text => "text",
            QuestionType.MultipleChoice => "multiple_choice",
            QuestionType.Checkbox => "checkbox",
            QuestionType.Rating => "rating",
            QuestionType.Date => "date",
            _ => "text"
        };
    }
}
