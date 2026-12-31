using System.Reflection;
using System.Security.Claims;
using ZissCorp.Shared.Api;
using ZissCorp.Shared.Application;
using FluentAssertions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using PropertyService.API.Controllers;
using PropertyService.Application.Commands.Property;
using PropertyService.Application.Models;
using PropertyService.Application.Queries.Property;
using Xunit;

namespace PropertyService.Test.API;

public class PropertyFavoriteControllerTests
{
    private const int SignedInUser = 7;
    private readonly Mock<AddFavoriteCommandHandler> _addFavorite = HandlerMock.Of<AddFavoriteCommandHandler>();
    private readonly Mock<RemoveFavoriteCommandHandler> _removeFavorite = HandlerMock.Of<RemoveFavoriteCommandHandler>();
    private readonly Mock<GetFavoritePropertiesQueryHandler> _getFavorites = HandlerMock.Of<GetFavoritePropertiesQueryHandler>();
    private readonly PropertyFavoriteController _controller;

    public PropertyFavoriteControllerTests()
    {
        _addFavorite.Setup(m => m.HandleAsync(It.IsAny<AddFavoriteCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(Result<bool>.Success(true));
        _getFavorites.Setup(m => m.HandleAsync(It.IsAny<GetFavoritePropertiesQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<PagedResult<PropertyResponseModel>>.Success(new PagedResult<PropertyResponseModel>(new List<PropertyResponseModel>(), 0, 1, 20)));
        _controller = new PropertyFavoriteController(_addFavorite.Object, _removeFavorite.Object, _getFavorites.Object, NullLogger<PropertyFavoriteController>.Instance)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("id", SignedInUser.ToString()) }, "Bearer"))
                }
            }
        };
    }

    [Theory]
    [InlineData(null)]
    [InlineData(SignedInUser)]
    public async Task OwnFavorites_UseTheSignedInUser(int? userId)
    {
        await _controller.Favorite(new FavoriteRequestModel { PropertyId = 1, UserId = userId }, CancellationToken.None);
        await _controller.GetFavorites(new GetFavoritePropertyRequestModel { UserId = userId });

        _addFavorite.Verify(m => m.HandleAsync(It.Is<AddFavoriteCommand>(c => c.UserId == SignedInUser), It.IsAny<CancellationToken>()));
        _getFavorites.Verify(m => m.HandleAsync(It.Is<GetFavoritePropertiesQuery>(q => q.UserId == SignedInUser), It.IsAny<CancellationToken>()));
    }

    [Fact]
    public async Task AnotherUsersFavorites_AreForbidden()
    {
        var change = await _controller.Favorite(new FavoriteRequestModel { PropertyId = 1, UserId = 8 }, CancellationToken.None);
        var read = await _controller.GetFavorites(new GetFavoritePropertyRequestModel { UserId = 8 });

        change.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(403);
        read.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(403);
        _addFavorite.VerifyNoOtherCalls();
        _removeFavorite.VerifyNoOtherCalls();
        _getFavorites.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(nameof(PropertyFavoriteController.Favorite))]
    [InlineData(nameof(PropertyFavoriteController.GetFavorites))]
    public void EveryAction_RequiresSignIn(string action)
    {
        var method = typeof(PropertyFavoriteController).GetMethod(action)!;

        method.GetCustomAttribute<AuthorizeAttribute>().Should().NotBeNull();
        method.GetCustomAttribute<AllowAnonymousAttribute>().Should().BeNull();
    }
}
