using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using PropertyService.Application.Commands.Property;
using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.ValueObjects;
using Xunit;

namespace PropertyService.Test.Application.Commands;

public class RemoveFavoriteCommandHandlerTests
{
    private readonly Mock<IPropertyRepository> _properties = new();
    private readonly Mock<IFavoritePropertyRepository> _favorites = new();

    public RemoveFavoriteCommandHandlerTests() =>
        _properties.Setup(r => r.GetByIdAsync(It.IsAny<PropertyId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Property.Create("Plaza", 1));

    [Fact]
    public async Task Remove_ClearsTheFavorite_AndRepeatingItChangesNothing()
    {
        var favorite = FavoriteProperty.Create(1, 2);
        _favorites.Setup(r => r.GetByUserAndPropertyAsync(2, 1, It.IsAny<CancellationToken>())).ReturnsAsync(favorite);

        await RemoveAsync();
        await RemoveAsync();

        favorite.Favorite.Should().BeFalse();
        _favorites.Verify(r => r.UpdateAsync(favorite, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Remove_WhenNotAFavorite_Succeeds()
    {
        (await RemoveAsync()).Should().BeTrue();
    }

    private async Task<bool> RemoveAsync() =>
        (await new RemoveFavoriteCommandHandler(new RemoveFavoriteCommandValidator(), _properties.Object, _favorites.Object, NullLogger<RemoveFavoriteCommandHandler>.Instance)
            .HandleAsync(new RemoveFavoriteCommand { PropertyId = 1, UserId = 2 }, CancellationToken.None)).IsSuccess;
}
