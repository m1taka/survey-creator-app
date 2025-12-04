using FluentValidation;
using SurveyApi.Application.DTOs;

namespace SurveyApi.Application.Validators;

public class CreateSurveyDtoValidator : AbstractValidator<CreateSurveyDto>
{
    public CreateSurveyDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

        RuleFor(x => x.Questions)
            .NotNull().WithMessage("Questions list is required");

        RuleForEach(x => x.Questions)
            .SetValidator(new CreateQuestionDtoValidator());
    }
}

public class CreateQuestionDtoValidator : AbstractValidator<CreateQuestionDto>
{
    public CreateQuestionDtoValidator()
    {
        RuleFor(x => x.Text)
            .NotEmpty().WithMessage("Question text is required");

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Question type is required")
            .Must(BeValidQuestionType).WithMessage("Invalid question type");

        RuleFor(x => x.Order)
            .GreaterThanOrEqualTo(0).WithMessage("Order must be non-negative");
    }

    private bool BeValidQuestionType(string type)
    {
        var validTypes = new[] { "text", "multiple_choice", "checkbox", "rating", "date" };
        return validTypes.Contains(type.ToLower());
    }
}

public class UpdateSurveyDtoValidator : AbstractValidator<UpdateSurveyDto>
{
    public UpdateSurveyDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title cannot exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

        RuleFor(x => x.Questions)
            .NotNull().WithMessage("Questions list is required");

        RuleForEach(x => x.Questions)
            .SetValidator(new CreateQuestionDtoValidator());
    }
}
