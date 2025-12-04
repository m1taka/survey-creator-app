using Xunit;
using FluentAssertions;
using SurveyApi.Domain.Entities;
using SurveyApi.Domain.Enums;

namespace SurveyApi.Tests.Domain;

public class QuestionEntityTests
{
    [Fact]
    public void Create_ShouldCreateQuestionWithCorrectProperties()
    {
        // Arrange
        var text = "What is your favorite color?";
        var type = QuestionType.MultipleChoice;
        var order = 1;
        var required = true;

        // Act
        var question = Question.Create(text, type, order, required);

        // Assert
        question.Text.Should().Be(text);
        question.Type.Should().Be(type);
        question.Order.Should().Be(order);
        question.Required.Should().Be(required);
        question.Options.Should().BeEmpty();
        question.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_WithDefaultRequired_ShouldSetRequiredToFalse()
    {
        // Arrange & Act
        var question = Question.Create("Question?", QuestionType.Text, 1);

        // Assert
        question.Required.Should().BeFalse();
    }

    [Theory]
    [InlineData(QuestionType.Text)]
    [InlineData(QuestionType.MultipleChoice)]
    [InlineData(QuestionType.Checkbox)]
    [InlineData(QuestionType.Rating)]
    [InlineData(QuestionType.Date)]
    public void Create_WithDifferentTypes_ShouldCreateCorrectly(QuestionType type)
    {
        // Act
        var question = Question.Create("Test Question", type, 1);

        // Assert
        question.Type.Should().Be(type);
    }

    [Fact]
    public void QuestionOption_ShouldHaveUniqueId()
    {
        // Act
        var option1 = new QuestionOption { Text = "Option 1", Value = "1" };
        var option2 = new QuestionOption { Text = "Option 2", Value = "2" };

        // Assert
        option1.Id.Should().NotBe(option2.Id);
        option1.Id.Should().NotBeEmpty();
        option2.Id.Should().NotBeEmpty();
    }
}
