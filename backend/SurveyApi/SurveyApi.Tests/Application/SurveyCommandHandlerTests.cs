using Xunit;
using FluentAssertions;
using Moq;
using SurveyApi.Application.Commands;
using SurveyApi.Application.DTOs;
using SurveyApi.Domain.Entities;
using SurveyApi.Domain.Repositories;
using SurveyApi.Domain.Enums;
using SurveyApi.Domain.Exceptions;

namespace SurveyApi.Tests.Application;

public class CreateSurveyCommandHandlerTests
{
    private readonly Mock<ISurveyRepository> _repositoryMock;
    private readonly CreateSurveyCommandHandler _handler;

    public CreateSurveyCommandHandlerTests()
    {
        _repositoryMock = new Mock<ISurveyRepository>();
        _handler = new CreateSurveyCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateSurveyAndReturnDto()
    {
        // Arrange
        var dto = new CreateSurveyDto
        {
            Title = "Customer Survey",
            Description = "Feedback survey",
            Questions = new List<CreateQuestionDto>()
        };

        var survey = Survey.Create(dto.Title, dto.Description);
        _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Survey>()))
            .ReturnsAsync(survey);

        var command = new CreateSurveyCommand(dto);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be(dto.Title);
        result.Description.Should().Be(dto.Description);
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Survey>()), Times.Once);
    }
}

public class UpdateSurveyCommandHandlerTests
{
    private readonly Mock<ISurveyRepository> _repositoryMock;
    private readonly UpdateSurveyCommandHandler _handler;

    public UpdateSurveyCommandHandlerTests()
    {
        _repositoryMock = new Mock<ISurveyRepository>();
        _handler = new UpdateSurveyCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WhenSurveyExists_ShouldUpdateAndReturnDto()
    {
        // Arrange
        var surveyId = "123";
        var existingSurvey = Survey.Create("Old Title", "Old Description");
        var updateDto = new UpdateSurveyDto
        {
            Title = "New Title",
            Description = "New Description",
            Questions = new List<CreateQuestionDto>()
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(surveyId))
            .ReturnsAsync(existingSurvey);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Survey>()))
            .ReturnsAsync(existingSurvey);

        var command = new UpdateSurveyCommand(surveyId, updateDto);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        _repositoryMock.Verify(r => r.GetByIdAsync(surveyId), Times.Once);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Survey>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenSurveyNotFound_ShouldThrowSurveyNotFoundException()
    {
        // Arrange
        var surveyId = "nonexistent";
        var updateDto = new UpdateSurveyDto
        {
            Title = "Title",
            Description = "Description",
            Questions = new List<CreateQuestionDto>()
        };

        _repositoryMock.Setup(r => r.GetByIdAsync(surveyId))
            .ReturnsAsync((Survey?)null);

        var command = new UpdateSurveyCommand(surveyId, updateDto);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SurveyNotFoundException>()
            .Where(ex => ex.SurveyId == surveyId);
    }
}

public class DeleteSurveyCommandHandlerTests
{
    private readonly Mock<ISurveyRepository> _repositoryMock;
    private readonly DeleteSurveyCommandHandler _handler;

    public DeleteSurveyCommandHandlerTests()
    {
        _repositoryMock = new Mock<ISurveyRepository>();
        _handler = new DeleteSurveyCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCallRepositoryDelete()
    {
        // Arrange
        var surveyId = "123";
        _repositoryMock.Setup(r => r.DeleteAsync(surveyId))
            .Returns(Task.CompletedTask);

        var command = new DeleteSurveyCommand(surveyId);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(r => r.DeleteAsync(surveyId), Times.Once);
    }
}

public class PublishSurveyCommandHandlerTests
{
    private readonly Mock<ISurveyRepository> _repositoryMock;
    private readonly PublishSurveyCommandHandler _handler;

    public PublishSurveyCommandHandlerTests()
    {
        _repositoryMock = new Mock<ISurveyRepository>();
        _handler = new PublishSurveyCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WhenSurveyExists_ShouldPublishAndReturnDto()
    {
        // Arrange
        var surveyId = "123";
        var survey = Survey.Create("Test Survey", "Description");
        var question = Question.Create("Question?", QuestionType.Text, 1);
        survey.AddQuestion(question);

        _repositoryMock.Setup(r => r.GetByIdAsync(surveyId))
            .ReturnsAsync(survey);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Survey>()))
            .ReturnsAsync(survey);

        var command = new PublishSurveyCommand(surveyId);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        survey.Status.Should().Be(SurveyStatus.Published);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Survey>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenSurveyNotFound_ShouldThrowSurveyNotFoundException()
    {
        // Arrange
        var surveyId = "nonexistent";
        _repositoryMock.Setup(r => r.GetByIdAsync(surveyId))
            .ReturnsAsync((Survey?)null);

        var command = new PublishSurveyCommand(surveyId);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SurveyNotFoundException>()
            .Where(ex => ex.SurveyId == surveyId);
    }
}

public class ArchiveSurveyCommandHandlerTests
{
    private readonly Mock<ISurveyRepository> _repositoryMock;
    private readonly ArchiveSurveyCommandHandler _handler;

    public ArchiveSurveyCommandHandlerTests()
    {
        _repositoryMock = new Mock<ISurveyRepository>();
        _handler = new ArchiveSurveyCommandHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WhenSurveyExists_ShouldArchiveAndReturnDto()
    {
        // Arrange
        var surveyId = "123";
        var survey = Survey.Create("Test Survey", "Description");

        _repositoryMock.Setup(r => r.GetByIdAsync(surveyId))
            .ReturnsAsync(survey);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Survey>()))
            .ReturnsAsync(survey);

        var command = new ArchiveSurveyCommand(surveyId);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        survey.Status.Should().Be(SurveyStatus.Archived);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Survey>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenSurveyNotFound_ShouldThrowSurveyNotFoundException()
    {
        // Arrange
        var surveyId = "nonexistent";
        _repositoryMock.Setup(r => r.GetByIdAsync(surveyId))
            .ReturnsAsync((Survey?)null);

        var command = new ArchiveSurveyCommand(surveyId);

        // Act
        Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SurveyNotFoundException>()
            .Where(ex => ex.SurveyId == surveyId);
    }
}
