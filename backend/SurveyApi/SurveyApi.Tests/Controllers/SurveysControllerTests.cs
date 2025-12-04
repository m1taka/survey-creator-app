using Xunit;
using FluentAssertions;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MediatR;
using SurveyApi.Controllers;
using SurveyApi.Application.Commands;
using SurveyApi.Application.Queries;
using SurveyApi.Application.DTOs;

namespace SurveyApi.Tests.Controllers;

public class SurveysControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly Mock<ILogger<SurveysController>> _loggerMock;
    private readonly SurveysController _controller;

    public SurveysControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _loggerMock = new Mock<ILogger<SurveysController>>();
        _controller = new SurveysController(_mediatorMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task GetAll_ShouldReturnOkWithSurveys()
    {
        // Arrange
        var surveys = new List<SurveyDto>
        {
            new SurveyDto { Id = "1", Title = "Survey 1" },
            new SurveyDto { Id = "2", Title = "Survey 2" }
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllSurveysQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(surveys);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(surveys);
    }

    [Fact]
    public async Task GetAll_WhenExceptionThrown_ShouldReturn500()
    {
        // Arrange
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetAllSurveysQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.GetAll();

        // Assert
        var statusCodeResult = result.Result.Should().BeOfType<ObjectResult>().Subject;
        statusCodeResult.StatusCode.Should().Be(500);
    }

    [Fact]
    public async Task GetById_WhenSurveyExists_ShouldReturnOk()
    {
        // Arrange
        var surveyId = "123";
        var survey = new SurveyDto { Id = surveyId, Title = "Test Survey" };

        _mediatorMock.Setup(m => m.Send(It.Is<GetSurveyByIdQuery>(q => q.Id == surveyId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(survey);

        // Act
        var result = await _controller.GetById(surveyId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(survey);
    }

    [Fact]
    public async Task GetById_WhenSurveyNotFound_ShouldReturnNotFound()
    {
        // Arrange
        var surveyId = "nonexistent";

        _mediatorMock.Setup(m => m.Send(It.Is<GetSurveyByIdQuery>(q => q.Id == surveyId), It.IsAny<CancellationToken>()))
            .ReturnsAsync((SurveyDto?)null);

        // Act
        var result = await _controller.GetById(surveyId);

        // Assert
        var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFoundResult.Value.Should().Be($"Survey with id {surveyId} not found");
    }

    [Fact]
    public async Task Create_WithValidDto_ShouldReturnCreated()
    {
        // Arrange
        var createDto = new CreateSurveyDto
        {
            Title = "New Survey",
            Description = "Description",
            Questions = new List<CreateQuestionDto>()
        };

        var createdSurvey = new SurveyDto
        {
            Id = "123",
            Title = createDto.Title,
            Description = createDto.Description
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateSurveyCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdSurvey);

        // Act
        var result = await _controller.Create(createDto);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(_controller.GetById));
        createdResult.RouteValues!["id"].Should().Be(createdSurvey.Id);
        createdResult.Value.Should().BeEquivalentTo(createdSurvey);
    }

    [Fact]
    public async Task Create_WithArgumentException_ShouldReturnBadRequest()
    {
        // Arrange
        var createDto = new CreateSurveyDto { Title = "Test" };

        _mediatorMock.Setup(m => m.Send(It.IsAny<CreateSurveyCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ArgumentException("Invalid data"));

        // Act
        var result = await _controller.Create(createDto);

        // Assert
        var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.Value.Should().Be("Invalid data");
    }

    [Fact]
    public async Task Update_WithValidData_ShouldReturnOk()
    {
        // Arrange
        var surveyId = "123";
        var updateDto = new UpdateSurveyDto
        {
            Title = "Updated Title",
            Description = "Updated Description",
            Questions = new List<CreateQuestionDto>()
        };

        var updatedSurvey = new SurveyDto
        {
            Id = surveyId,
            Title = updateDto.Title,
            Description = updateDto.Description
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateSurveyCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedSurvey);

        // Act
        var result = await _controller.Update(surveyId, updateDto);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(updatedSurvey);
    }

    [Fact]
    public async Task Update_WhenSurveyNotFound_ShouldReturnNotFound()
    {
        // Arrange
        var surveyId = "nonexistent";
        var updateDto = new UpdateSurveyDto { Title = "Title" };

        _mediatorMock.Setup(m => m.Send(It.IsAny<UpdateSurveyCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException($"Survey with id {surveyId} not found"));

        // Act
        var result = await _controller.Update(surveyId, updateDto);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task Delete_WhenSurveyExists_ShouldReturnNoContent()
    {
        // Arrange
        var surveyId = "123";

        _mediatorMock.Setup(m => m.Send(It.IsAny<DeleteSurveyCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Unit.Value);

        // Act
        var result = await _controller.Delete(surveyId);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Delete_WhenSurveyNotFound_ShouldReturnNotFound()
    {
        // Arrange
        var surveyId = "nonexistent";

        _mediatorMock.Setup(m => m.Send(It.IsAny<DeleteSurveyCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException($"Survey with id {surveyId} not found"));

        // Act
        var result = await _controller.Delete(surveyId);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task Publish_WhenSurveyExists_ShouldReturnOk()
    {
        // Arrange
        var surveyId = "123";
        var publishedSurvey = new SurveyDto
        {
            Id = surveyId,
            Title = "Survey",
            Status = "Published"
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<PublishSurveyCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(publishedSurvey);

        // Act
        var result = await _controller.Publish(surveyId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(publishedSurvey);
    }

    [Fact]
    public async Task Publish_WhenInvalidOperation_ShouldReturnBadRequest()
    {
        // Arrange
        var surveyId = "123";

        _mediatorMock.Setup(m => m.Send(It.IsAny<PublishSurveyCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Cannot publish survey without questions"));

        // Act
        var result = await _controller.Publish(surveyId);

        // Assert
        var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequestResult.Value.Should().Be("Cannot publish survey without questions");
    }

    [Fact]
    public async Task Archive_WhenSurveyExists_ShouldReturnOk()
    {
        // Arrange
        var surveyId = "123";
        var archivedSurvey = new SurveyDto
        {
            Id = surveyId,
            Title = "Survey",
            Status = "Archived"
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<ArchiveSurveyCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(archivedSurvey);

        // Act
        var result = await _controller.Archive(surveyId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().BeEquivalentTo(archivedSurvey);
    }

    [Fact]
    public async Task Archive_WhenSurveyNotFound_ShouldReturnNotFound()
    {
        // Arrange
        var surveyId = "nonexistent";

        _mediatorMock.Setup(m => m.Send(It.IsAny<ArchiveSurveyCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException($"Survey with id {surveyId} not found"));

        // Act
        var result = await _controller.Archive(surveyId);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }
}
