using Xunit;
using FluentAssertions;
using SurveyApi.Application.Validators;
using SurveyApi.Application.DTOs;

namespace SurveyApi.Tests.Application;

public class CreateSurveyDtoValidatorTests
{
    private readonly CreateSurveyDtoValidator _validator;

    public CreateSurveyDtoValidatorTests()
    {
        _validator = new CreateSurveyDtoValidator();
    }

    [Fact]
    public void Validate_WithValidDto_ShouldPass()
    {
        // Arrange
        var dto = new CreateSurveyDto
        {
            Title = "Customer Feedback Survey",
            Description = "We value your feedback",
            Questions = new List<CreateQuestionDto>
            {
                new CreateQuestionDto
                {
                    Text = "How satisfied are you?",
                    Type = "rating",
                    Order = 1,
                    Required = true
                }
            }
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithEmptyTitle_ShouldFail()
    {
        // Arrange
        var dto = new CreateSurveyDto
        {
            Title = "",
            Description = "Description",
            Questions = new List<CreateQuestionDto>()
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Title");
    }

    [Fact]
    public void Validate_WithTitleTooLong_ShouldFail()
    {
        // Arrange
        var dto = new CreateSurveyDto
        {
            Title = new string('A', 201),
            Description = "Description",
            Questions = new List<CreateQuestionDto>()
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Title" && e.ErrorMessage.Contains("200"));
    }

    [Fact]
    public void Validate_WithDescriptionTooLong_ShouldFail()
    {
        // Arrange
        var dto = new CreateSurveyDto
        {
            Title = "Valid Title",
            Description = new string('A', 1001),
            Questions = new List<CreateQuestionDto>()
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Description" && e.ErrorMessage.Contains("1000"));
    }

    [Fact]
    public void Validate_WithNullQuestions_ShouldFail()
    {
        // Arrange
        var dto = new CreateSurveyDto
        {
            Title = "Valid Title",
            Description = "Description",
            Questions = null!
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Questions");
    }
}
