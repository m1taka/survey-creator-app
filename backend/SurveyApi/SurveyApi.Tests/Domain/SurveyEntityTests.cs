using Xunit;
using FluentAssertions;
using SurveyApi.Domain.Entities;
using SurveyApi.Domain.Enums;
using SurveyApi.Domain.Exceptions;

namespace SurveyApi.Tests.Domain;

public class SurveyEntityTests
{
    [Fact]
    public void Create_ShouldCreateSurveyWithDraftStatus()
    {
        // Arrange
        var title = "Customer Satisfaction Survey";
        var description = "Help us improve our services";

        // Act
        var survey = Survey.Create(title, description);

        // Assert
        survey.Title.Should().Be(title);
        survey.Description.Should().Be(description);
        survey.Status.Should().Be(SurveyStatus.Draft);
        survey.Questions.Should().BeEmpty();
        survey.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void AddQuestion_ShouldAddQuestionToSurvey()
    {
        // Arrange
        var survey = Survey.Create("Test Survey", "Description");
        var question = Question.Create("What is your name?", QuestionType.Text, 1);

        // Act
        survey.AddQuestion(question);

        // Assert
        survey.Questions.Should().HaveCount(1);
        survey.Questions[0].Text.Should().Be("What is your name?");
        survey.Questions[0].SurveyId.Should().Be(survey.Id);
    }

    [Fact]
    public void RemoveQuestion_ShouldRemoveQuestionFromSurvey()
    {
        // Arrange
        var survey = Survey.Create("Test Survey", "Description");
        var question = Question.Create("What is your name?", QuestionType.Text, 1);
        survey.AddQuestion(question);

        // Act
        survey.RemoveQuestion(question.Id);

        // Assert
        survey.Questions.Should().BeEmpty();
    }

    [Fact]
    public void Publish_WithQuestions_ShouldChangeStatusToPublished()
    {
        // Arrange
        var survey = Survey.Create("Test Survey", "Description");
        var question = Question.Create("Question?", QuestionType.Text, 1);
        survey.AddQuestion(question);

        // Act
        survey.Publish();

        // Assert
        survey.Status.Should().Be(SurveyStatus.Published);
    }

    [Fact]
    public void Publish_WithoutQuestions_ShouldThrowException()
    {
        // Arrange
        var survey = Survey.Create("Test Survey", "Description");

        // Act
        Action act = () => survey.Publish();

        // Assert
        act.Should().Throw<SurveyPublishException>()
            .WithMessage("*at least one question*");
    }

    [Fact]
    public void Archive_ShouldChangeStatusToArchived()
    {
        // Arrange
        var survey = Survey.Create("Test Survey", "Description");

        // Act
        survey.Archive();

        // Assert
        survey.Status.Should().Be(SurveyStatus.Archived);
    }

    [Fact]
    public void UpdateDetails_ShouldUpdateTitleAndDescription()
    {
        // Arrange
        var survey = Survey.Create("Old Title", "Old Description");
        var newTitle = "New Title";
        var newDescription = "New Description";

        // Act
        survey.UpdateDetails(newTitle, newDescription);

        // Assert
        survey.Title.Should().Be(newTitle);
        survey.Description.Should().Be(newDescription);
    }

    [Fact]
    public void UpdateDetails_ShouldUpdateTimestamp()
    {
        // Arrange
        var survey = Survey.Create("Title", "Description");
        var originalUpdatedAt = survey.UpdatedAt;
        Thread.Sleep(10); // Small delay to ensure timestamp changes

        // Act
        survey.UpdateDetails("New Title", "New Description");

        // Assert
        survey.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }
}
