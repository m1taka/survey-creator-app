using Xunit;
using FluentAssertions;
using SurveyApi.Domain.Exceptions;

namespace SurveyApi.Tests.Domain;

public class DomainExceptionTests
{
    [Fact]
    public void SurveyNotFoundException_ShouldContainSurveyId()
    {
        // Arrange
        var surveyId = "test-survey-123";

        // Act
        var exception = new SurveyNotFoundException(surveyId);

        // Assert
        exception.SurveyId.Should().Be(surveyId);
        exception.Message.Should().Contain(surveyId);
        exception.Should().BeAssignableTo<DomainException>();
    }

    [Fact]
    public void SurveyNotFoundException_WithCustomMessage_ShouldUseCustomMessage()
    {
        // Arrange
        var surveyId = "test-survey-123";
        var customMessage = "Custom error message";

        // Act
        var exception = new SurveyNotFoundException(surveyId, customMessage);

        // Assert
        exception.SurveyId.Should().Be(surveyId);
        exception.Message.Should().Be(customMessage);
    }

    [Fact]
    public void SurveyPublishException_ShouldContainSurveyIdAndReason()
    {
        // Arrange
        var surveyId = "test-survey-123";
        var reason = "Survey has no questions";

        // Act
        var exception = new SurveyPublishException(surveyId, reason);

        // Assert
        exception.SurveyId.Should().Be(surveyId);
        exception.Reason.Should().Be(reason);
        exception.Message.Should().Contain(surveyId);
        exception.Message.Should().Contain(reason);
        exception.Should().BeAssignableTo<DomainException>();
    }

    [Fact]
    public void SurveyPublishException_WithMessageOnly_ShouldSetReasonToMessage()
    {
        // Arrange
        var message = "Cannot publish survey";

        // Act
        var exception = new SurveyPublishException(message);

        // Assert
        exception.Reason.Should().Be(message);
        exception.Message.Should().Be(message);
    }

    [Fact]
    public void SurveyValidationException_WithMessage_ShouldInitializeWithEmptyErrors()
    {
        // Arrange
        var message = "Validation failed";

        // Act
        var exception = new SurveyValidationException(message);

        // Assert
        exception.Message.Should().Be(message);
        exception.Errors.Should().BeEmpty();
        exception.Should().BeAssignableTo<DomainException>();
    }

    [Fact]
    public void SurveyValidationException_WithErrors_ShouldContainErrors()
    {
        // Arrange
        var message = "Multiple validation errors";
        var errors = new Dictionary<string, string[]>
        {
            { "Title", new[] { "Title is required", "Title is too long" } },
            { "Description", new[] { "Description is too long" } }
        };

        // Act
        var exception = new SurveyValidationException(message, errors);

        // Assert
        exception.Message.Should().Be(message);
        exception.Errors.Should().HaveCount(2);
        exception.Errors["Title"].Should().HaveCount(2);
        exception.Errors["Description"].Should().HaveCount(1);
    }

    [Fact]
    public void SurveyValidationException_WithSingleError_ShouldFormatMessage()
    {
        // Arrange
        var propertyName = "Title";
        var errorMessage = "Title cannot be empty";

        // Act
        var exception = new SurveyValidationException(propertyName, errorMessage);

        // Assert
        exception.Message.Should().Contain(propertyName);
        exception.Message.Should().Contain(errorMessage);
        exception.Errors.Should().ContainKey(propertyName);
        exception.Errors[propertyName].Should().Contain(errorMessage);
    }

    [Fact]
    public void DomainException_IsAbstract()
    {
        // Assert
        typeof(DomainException).Should().BeAbstract();
        typeof(DomainException).Should().BeDerivedFrom<Exception>();
    }

    [Fact]
    public void AllCustomExceptions_ShouldDeriveFromDomainException()
    {
        // Assert
        typeof(SurveyNotFoundException).Should().BeDerivedFrom<DomainException>();
        typeof(SurveyPublishException).Should().BeDerivedFrom<DomainException>();
        typeof(SurveyValidationException).Should().BeDerivedFrom<DomainException>();
    }
}
