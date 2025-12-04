using Xunit;
using FluentAssertions;

namespace SurveyApi.Tests;

public class BasicTests
{
    [Fact]
    public void SimpleTest_ShouldPass()
    {
        // Arrange
        var expected = true;

        // Act
        var result = true;

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void MathTest_ShouldPass()
    {
        // Arrange
        int a = 5;
        int b = 3;

        // Act
        int result = a + b;

        // Assert
        result.Should().Be(8);
    }
}
