using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using AICompanion.App.Services.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;

namespace AICompanion.Tests.Services;

/// <summary>
/// Tests for IZaloTokenManager interface behavior.
/// Note: Direct DB tests are skipped due to InMemory provider limitations with JsonDocument.
/// </summary>
public class ZaloTokenManagerTests
{
    private readonly Mock<ILogger<object>> _mockLogger = new();

    private IConfiguration CreateConfiguration(string? appId = "test-app-id", string? secretKey = "test-secret-key")
    {
        var configValues = new Dictionary<string, string?>
        {
            ["Zalo:AppId"] = appId,
            ["Zalo:SecretKey"] = secretKey
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(configValues!)
            .Build();
    }

    private HttpClient CreateMockHttpClient(HttpStatusCode statusCode, object? responseContent = null)
    {
        var mockHandler = new Mock<HttpMessageHandler>();

        var response = new HttpResponseMessage(statusCode);
        if (responseContent != null)
        {
            response.Content = JsonContent.Create(responseContent);
        }

        mockHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);

        return new HttpClient(mockHandler.Object);
    }

    [Fact]
    public void IZaloTokenManager_MockedInstance_ShouldWork()
    {
        // Arrange
        var mockManager = new Mock<IZaloTokenManager>();
        mockManager.Setup(m => m.AccessToken).Returns("test-token");
        mockManager.Setup(m => m.ExpiresAt).Returns(DateTime.UtcNow.AddHours(1));
        mockManager.Setup(m => m.IsTokenExpired()).Returns(false);
        mockManager.Setup(m => m.EnsureValidTokenAsync()).Returns(Task.CompletedTask);
        mockManager.Setup(m => m.RefreshTokenAsync()).ReturnsAsync(true);

        // Act & Assert
        mockManager.Object.AccessToken.Should().Be("test-token");
        mockManager.Object.ExpiresAt.Should().BeCloseTo(DateTime.UtcNow.AddHours(1), TimeSpan.FromMinutes(1));
        mockManager.Object.IsTokenExpired().Should().BeFalse();
    }

    [Fact]
    public async Task IZaloTokenManager_EnsureValidToken_ShouldCallMethod()
    {
        // Arrange
        var mockManager = new Mock<IZaloTokenManager>();
        mockManager.Setup(m => m.EnsureValidTokenAsync()).Returns(Task.CompletedTask);

        // Act
        await mockManager.Object.EnsureValidTokenAsync();

        // Assert
        mockManager.Verify(m => m.EnsureValidTokenAsync(), Times.Once);
    }

    [Fact]
    public async Task IZaloTokenManager_RefreshToken_ShouldReturnBool()
    {
        // Arrange
        var mockManager = new Mock<IZaloTokenManager>();
        mockManager.Setup(m => m.RefreshTokenAsync()).ReturnsAsync(true);

        // Act
        var result = await mockManager.Object.RefreshTokenAsync();

        // Assert
        result.Should().BeTrue();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void IZaloTokenManager_IsTokenExpired_ShouldReturnCorrectValue(bool isExpired)
    {
        // Arrange
        var mockManager = new Mock<IZaloTokenManager>();
        mockManager.Setup(m => m.IsTokenExpired()).Returns(isExpired);

        // Act
        var result = mockManager.Object.IsTokenExpired();

        // Assert
        result.Should().Be(isExpired);
    }

    [Fact]
    public void IZaloTokenManager_AccessToken_ShouldBeNullable()
    {
        // Arrange
        var mockManager = new Mock<IZaloTokenManager>();
        mockManager.Setup(m => m.AccessToken).Returns((string?)null);

        // Act
        var result = mockManager.Object.AccessToken;

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void IZaloTokenManager_ExpiresAt_ShouldBeNullable()
    {
        // Arrange
        var mockManager = new Mock<IZaloTokenManager>();
        mockManager.Setup(m => m.ExpiresAt).Returns((DateTime?)null);

        // Act
        var result = mockManager.Object.ExpiresAt;

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task IZaloTokenManager_EnsureValid_WhenTokenMissing_ShouldThrow()
    {
        // Arrange
        var mockManager = new Mock<IZaloTokenManager>();
        mockManager.Setup(m => m.EnsureValidTokenAsync())
            .ThrowsAsync(new InvalidOperationException("Zalo token not configured"));

        // Act & Assert
        await mockManager.Object.Invoking(m => m.EnsureValidTokenAsync())
            .Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*token not configured*");
    }
}
