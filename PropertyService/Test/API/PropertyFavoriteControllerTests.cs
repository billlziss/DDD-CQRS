using System.Reflection;
using System.Security.Claims;
using Datum.Shared.Api;
using Datum.Shared.Application;
using FluentAssertions;
using MediatR;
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
    private readonly Mock<IMediator> _mediator = new();
    private readonly PropertyFavoriteController _controller;

    public PropertyFavoriteControllerTests()
    {
        _mediator.Setup(m => m.Send(It.IsAny<AddFavoriteCommand>(), It.IsAny<CancellationToken>())).ReturnsAsync(Result<bool>.Success(true));
        _mediator.Setup(m => m.Send(It.IsAny<GetFavoritePropertiesQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<PagedResult<PropertyResponseModel>>.Success(new PagedResult<PropertyResponseModel>(new List<PropertyResponseModel>(), 0, 1, 20)));
        _controller = new PropertyFavoriteController(_mediator.Object, NullLogger<PropertyFavoriteController>.Instance)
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

        _mediator.Verify(m => m.Send(It.Is<AddFavoriteCommand>(c => c.UserId == SignedInUser), It.IsAny<CancellationToken>()));
        _mediator.Verify(m => m.Send(It.Is<GetFavoritePropertiesQuery>(q => q.UserId == SignedInUser), It.IsAny<CancellationToken>()));
    }

    [Fact]
    public async Task AnotherUsersFavorites_AreForbidden()
    {
        var change = await _controller.Favorite(new FavoriteRequestModel { PropertyId = 1, UserId = 8 }, CancellationToken.None);
        var read = await _controller.GetFavorites(new GetFavoritePropertyRequestModel { UserId = 8 });

        change.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(403);
        read.Should().BeOfType<ObjectResult>().Which.StatusCode.Should().Be(403);
        _mediator.VerifyNoOtherCalls();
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
