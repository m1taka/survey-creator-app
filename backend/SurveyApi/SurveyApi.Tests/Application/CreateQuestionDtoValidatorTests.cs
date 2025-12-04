using Xunit;
using FluentAssertions;
using SurveyApi.Application.Validators;
using SurveyApi.Application.DTOs;

namespace SurveyApi.Tests.Application;

public class CreateQuestionDtoValidatorTests
{
    private readonly CreateQuestionDtoValidator _validator;

    public CreateQuestionDtoValidatorTests()
    {
        _validator = new CreateQuestionDtoValidator();
    }

    [Fact]
    public void Validate_WithValidDto_ShouldPass()
    {
        // Arrange
        var dto = new CreateQuestionDto
        {
            Text = "What is your name?",
            Type = "text",
            Order = 1,
            Required = true
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithEmptyText_ShouldFail()
    {
        // Arrange
        var dto = new CreateQuestionDto
        {
            Text = "",
            Type = "text",
            Order = 1
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Text");
    }

    [Fact]
    public void Validate_WithEmptyType_ShouldFail()
    {
        // Arrange
        var dto = new CreateQuestionDto
        {
            Text = "Question text",
            Type = "",
            Order = 1
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Type");
    }

    [Theory]
    [InlineData("text")]
    [InlineData("multiple_choice")]
    [InlineData("checkbox")]
    [InlineData("rating")]
    [InlineData("date")]
    public void Validate_WithValidQuestionType_ShouldPass(string type)
    {
        // Arrange
        var dto = new CreateQuestionDto
        {
            Text = "Question text",
            Type = type,
            Order = 1
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithInvalidQuestionType_ShouldFail()
    {
        // Arrange
        var dto = new CreateQuestionDto
        {
            Text = "Question text",
            Type = "invalid_type",
            Order = 1
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Type" && e.ErrorMessage.Contains("Invalid"));
    }

    [Fact]
    public void Validate_WithNegativeOrder_ShouldFail()
    {
        // Arrange
        var dto = new CreateQuestionDto
        {
            Text = "Question text",
            Type = "text",
            Order = -1
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Order");
    }

    [Fact]
    public void Validate_WithZeroOrder_ShouldPass()
    {
        // Arrange
        var dto = new CreateQuestionDto
        {
            Text = "Question text",
            Type = "text",
            Order = 0
        };

        // Act
        var result = _validator.Validate(dto);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}
