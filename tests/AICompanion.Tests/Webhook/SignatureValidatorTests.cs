using AICompanion.Webhook.Services;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;

namespace AICompanion.Tests.Webhook;

public class SignatureValidatorTests
{
    private readonly Mock<ILogger<SignatureValidator>> _mockLogger = new();

    [Fact]
    public void Validate_WhenNoSecretKeyConfigured_ShouldReturnTrue()
    {
        // Arrange
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>())
            .Build();
        var validator = new SignatureValidator(config, _mockLogger.Object);

        // Act
        var result = validator.Validate("any-signature", "any-body");

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Validate_WhenEmptySecretKey_ShouldReturnTrue()
    {
        // Arrange
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Zalo:OASecretKey"] = ""
            })
            .Build();
        var validator = new SignatureValidator(config, _mockLogger.Object);

        // Act
        var result = validator.Validate("any-signature", "any-body");

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Validate_WhenSignatureEmpty_ShouldReturnFalse()
    {
        // Arrange
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Zalo:OASecretKey"] = "secret-key"
            })
            .Build();
        var validator = new SignatureValidator(config, _mockLogger.Object);

        // Act
        var result = validator.Validate("", "body");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Validate_WhenSignatureNull_ShouldReturnFalse()
    {
        // Arrange
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Zalo:OASecretKey"] = "secret-key"
            })
            .Build();
        var validator = new SignatureValidator(config, _mockLogger.Object);

        // Act
        var result = validator.Validate(null!, "body");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void Validate_WhenValidSignature_ShouldReturnTrue()
    {
        // Arrange
        var secretKey = "test-secret-key";
        var body = "{\"test\":\"data\"}";

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Zalo:OASecretKey"] = secretKey
            })
            .Build();
        var validator = new SignatureValidator(config, _mockLogger.Object);

        // Compute valid signature
        using var hmac = new System.Security.Cryptography.HMACSHA256(
            System.Text.Encoding.UTF8.GetBytes(secretKey));
        var hash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(body));
        var validSignature = Convert.ToBase64String(hash);

        // Act
        var result = validator.Validate(validSignature, body);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Validate_WhenInvalidSignature_ShouldReturnFalse()
    {
        // Arrange
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Zalo:OASecretKey"] = "secret-key"
            })
            .Build();
        var validator = new SignatureValidator(config, _mockLogger.Object);

        // Act
        var result = validator.Validate("invalid-signature", "body");

        // Assert
        result.Should().BeFalse();
    }
}
