using ApiKeyService.API.Controllers;
using ApiKeyService.Application.Commands;
using ApiKeyService.Application.Commands.Handlers;
using ApiKeyService.Application.Models.ApiKey;
using ApiKeyService.Application.Queries;
using ApiKeyService.Application.Queries.Handlers;
using ApiKeyService.Application.Services;
using ZissCorp.Shared.Api;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace ApiKeyService.Test.API;

public class ApiKeysControllerTests
{
    private readonly Mock<CreateApiKeyCommandHandler> _createMock = HandlerMock.Of<CreateApiKeyCommandHandler>();
    private readonly Mock<GetApiKeyByIdQueryHandler> _getByIdMock = HandlerMock.Of<GetApiKeyByIdQueryHandler>();
    private readonly Mock<IUserContextService> _userContextMock;
    private readonly ApiKeysController _controller;

    public ApiKeysControllerTests()
    {
        _userContextMock = new Mock<IUserContextService>();

        _controller = new ApiKeysController(
            _createMock.Object,
            HandlerMock.Of<GetApiKeysByUserIdQueryHandler>().Object,
            _getByIdMock.Object,
            HandlerMock.Of<RevokeApiKeyCommandHandler>().Object,
            HandlerMock.Of<RotateApiKeyCommandHandler>().Object,
            HandlerMock.Of<DeleteApiKeyCommandHandler>().Object,
            HandlerMock.Of<ValidateApiKeyQueryHandler>().Object,
            HandlerMock.Of<ValidateRequestQueryHandler>().Object,
            _userContextMock.Object);
        
        // Set up controller context
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
    }

    [Fact]
    public async Task Create_WithValidRequest_ShouldReturnCreated()
    {
        // Arrange
        var request = new ApiKeyCreateRequestModel(
            "Test Key",
            new List<string> { "read:properties" },
            DateTime.UtcNow.AddDays(30));

        _userContextMock.Setup(x => x.GetUserId()).Returns(1);
        _userContextMock.Setup(x => x.GetUserName()).Returns("testuser");

        var createdResult = new ApiKeyCreatedResult(1, "test-key");
        _createMock
            .Setup(x => x.HandleAsync(It.IsAny<CreateApiKeyCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<ApiKeyCreatedResult>.Success(createdResult));

        // Act
        var result = await _controller.Create(request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<CreatedAtActionResult>();
        _createMock.Verify(x => x.HandleAsync(It.IsAny<CreateApiKeyCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetById_WithValidId_ShouldReturnOk()
    {
        // Arrange
        var apiKeyId = 1;
        _userContextMock.Setup(x => x.GetUserId()).Returns(1);

        var response = new ApiKeyMetadataResponseModel(
            Id: apiKeyId,
            Label: "Test Key",
            UserId: 1,
            Scopes: new List<string> { "read:properties" },
            CreatedAt: DateTime.UtcNow,
            ExpiresAt: null,
            LastUsedAt: null,
            RevokedAt: null,
            IsActive: true,
            IsExpired: false,
            IsRevoked: false);

        _getByIdMock
            .Setup(x => x.HandleAsync(It.IsAny<GetApiKeyByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<ApiKeyMetadataResponseModel>.Success(response));

        // Act
        var result = await _controller.GetById(apiKeyId, CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }
}

