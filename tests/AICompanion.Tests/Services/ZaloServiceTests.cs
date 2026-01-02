using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using AICompanion.App.Services;
using AICompanion.App.Services.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;

namespace AICompanion.Tests.Services;

public class ZaloServiceTests
{
    private readonly Mock<IZaloTokenManager> _mockTokenManager = new();
    private readonly Mock<ILogger<ZaloService>> _mockLogger = new();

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
    public async Task SendMessageAsync_Success_ShouldReturnTrue()
    {
        // Arrange
        _mockTokenManager.Setup(m => m.AccessToken).Returns("test-token");
        _mockTokenManager.Setup(m => m.EnsureValidTokenAsync()).Returns(Task.CompletedTask);

        var httpClient = CreateMockHttpClient(HttpStatusCode.OK, new { error = 0, message = "Success" });
        var service = new ZaloService(httpClient, _mockTokenManager.Object, _mockLogger.Object);

        // Act
        var result = await service.SendMessageAsync("user123", "Hello");

        // Assert
        result.Should().BeTrue();
        _mockTokenManager.Verify(m => m.EnsureValidTokenAsync(), Times.Once);
    }

    [Fact]
    public async Task SendMessageAsync_HttpError_ShouldReturnFalse()
    {
        // Arrange
        _mockTokenManager.Setup(m => m.AccessToken).Returns("test-token");
        _mockTokenManager.Setup(m => m.EnsureValidTokenAsync()).Returns(Task.CompletedTask);

        var httpClient = CreateMockHttpClient(HttpStatusCode.InternalServerError);
        var service = new ZaloService(httpClient, _mockTokenManager.Object, _mockLogger.Object);

        // Act
        var result = await service.SendMessageAsync("user123", "Hello");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task SendMessageAsync_ApiError_ShouldReturnFalse()
    {
        // Arrange
        _mockTokenManager.Setup(m => m.AccessToken).Returns("test-token");
        _mockTokenManager.Setup(m => m.EnsureValidTokenAsync()).Returns(Task.CompletedTask);

        var httpClient = CreateMockHttpClient(HttpStatusCode.OK, new { error = -204, message = "Invalid token" });
        var service = new ZaloService(httpClient, _mockTokenManager.Object, _mockLogger.Object);

        // Act
        var result = await service.SendMessageAsync("user123", "Hello");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task SendMessageAsync_TokenException_ShouldReturnFalse()
    {
        // Arrange
        _mockTokenManager.Setup(m => m.EnsureValidTokenAsync())
            .ThrowsAsync(new InvalidOperationException("Token not configured"));

        var httpClient = CreateMockHttpClient(HttpStatusCode.OK);
        var service = new ZaloService(httpClient, _mockTokenManager.Object, _mockLogger.Object);

        // Act
        var result = await service.SendMessageAsync("user123", "Hello");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task SendTemplateMessageAsync_Success_ShouldReturnTrue()
    {
        // Arrange
        _mockTokenManager.Setup(m => m.AccessToken).Returns("test-token");
        _mockTokenManager.Setup(m => m.EnsureValidTokenAsync()).Returns(Task.CompletedTask);

        var httpClient = CreateMockHttpClient(HttpStatusCode.OK, new { error = 0, message = "Success" });
        var service = new ZaloService(httpClient, _mockTokenManager.Object, _mockLogger.Object);
        var template = new ZaloTemplate { TemplateId = "template123" };

        // Act
        var result = await service.SendTemplateMessageAsync("user123", template);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task RefreshTokenIfNeededAsync_ShouldCallTokenManager()
    {
        // Arrange
        _mockTokenManager.Setup(m => m.EnsureValidTokenAsync()).Returns(Task.CompletedTask);

        var httpClient = CreateMockHttpClient(HttpStatusCode.OK);
        var service = new ZaloService(httpClient, _mockTokenManager.Object, _mockLogger.Object);

        // Act
        await service.RefreshTokenIfNeededAsync();

        // Assert
        _mockTokenManager.Verify(m => m.EnsureValidTokenAsync(), Times.Once);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void IsTokenValid_ShouldReturnCorrectValue(bool isExpired, bool expectedResult)
    {
        // Arrange
        _mockTokenManager.Setup(m => m.IsTokenExpired()).Returns(isExpired);

        var httpClient = CreateMockHttpClient(HttpStatusCode.OK);
        var service = new ZaloService(httpClient, _mockTokenManager.Object, _mockLogger.Object);

        // Act
        var result = service.IsTokenValid();

        // Assert
        result.Should().Be(expectedResult);
    }
}
