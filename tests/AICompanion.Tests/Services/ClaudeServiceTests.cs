using AICompanion.App.Services;
using AICompanion.App.Services.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;

namespace AICompanion.Tests.Services;

public class ClaudeServiceTests
{
    private readonly Mock<ILogger<ClaudeService>> _mockLogger = new();

    private IConfiguration CreateConfiguration(string? apiKey = "test-api-key", string? model = null, int? maxTokens = null)
    {
        var configValues = new Dictionary<string, string?>
        {
            ["Claude:ApiKey"] = apiKey,
            ["Claude:Model"] = model,
            ["Claude:MaxTokens"] = maxTokens?.ToString()
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(configValues!)
            .Build();
    }

    [Fact]
    public void Constructor_WithApiKey_ShouldCreateInstance()
    {
        // Arrange
        var config = CreateConfiguration();

        // Act
        var service = new ClaudeService(config, _mockLogger.Object);

        // Assert
        service.Should().NotBeNull();
    }

    [Fact]
    public void Constructor_WithoutApiKey_ShouldThrowException()
    {
        // Arrange
        var config = CreateConfiguration(apiKey: null);

        // Act & Assert
        var act = () => new ClaudeService(config, _mockLogger.Object);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*API key not configured*");
    }

    [Fact]
    public void Constructor_WithEnvironmentVariable_ShouldCreateInstance()
    {
        // Arrange
        Environment.SetEnvironmentVariable("ANTHROPIC_API_KEY", "env-test-key");
        try
        {
            var config = CreateConfiguration(apiKey: null);

            // Act
            var service = new ClaudeService(config, _mockLogger.Object);

            // Assert
            service.Should().NotBeNull();
        }
        finally
        {
            Environment.SetEnvironmentVariable("ANTHROPIC_API_KEY", null);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("Hello world")]
    [InlineData("This is a longer text with multiple words")]
    public void EstimateTokenCount_ShouldReturnApproximateCount(string text)
    {
        // Arrange
        var config = CreateConfiguration();
        var service = new ClaudeService(config, _mockLogger.Object);

        // Act
        var result = service.EstimateTokenCount(text);

        // Assert
        var expectedCount = (int)Math.Ceiling(text.Length / 4.0);
        result.Should().Be(expectedCount);
    }

    [Fact]
    public void EstimateTokenCount_WithNull_ShouldReturnZero()
    {
        // Arrange
        var config = CreateConfiguration();
        var service = new ClaudeService(config, _mockLogger.Object);

        // Act
        var result = service.EstimateTokenCount(null!);

        // Assert
        result.Should().Be(0);
    }
}
