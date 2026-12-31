using PropertyService.Application.Commands.Property;

namespace PropertyService.Validation.Tests;

public class PropertyCommandValidatorTests
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    public void PropertyId_MustBePositive(int propertyId, bool expected)
    {
        new AddPressReleaseHistoryCommandValidator()
            .TestValidate(new AddPressReleaseHistoryCommand { PropertyId = propertyId }).IsValid.Should().Be(expected);
        new DeletePropertyCommandValidator()
            .TestValidate(new DeletePropertyCommand { PropertyId = propertyId }).IsValid.Should().Be(expected);
        new RecordPageViewCommandValidator()
            .TestValidate(new RecordPageViewCommand { PropertyId = propertyId }).IsValid.Should().Be(expected);
        new UpdatePropertyCommandValidator()
            .TestValidate(new UpdatePropertyCommand { PropertyId = propertyId }).IsValid.Should().Be(expected);
    }

    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(0, 1, false)]
    [InlineData(1, 0, false)]
    public void Favorites_NeedPropertyAndUser(int propertyId, int userId, bool expected)
    {
        new AddFavoriteCommandValidator()
            .TestValidate(new AddFavoriteCommand { PropertyId = propertyId, UserId = userId }).IsValid.Should().Be(expected);
        new RemoveFavoriteCommandValidator()
            .TestValidate(new RemoveFavoriteCommand { PropertyId = propertyId, UserId = userId }).IsValid.Should().Be(expected);
    }

    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(200, 1, true)]
    [InlineData(0, 1, false)]
    [InlineData(201, 1, false)]
    [InlineData(1, 0, false)]
    public void CreateProperty_ChecksNameLengthAndCreator(int nameLength, int createdBy, bool expected) =>
        new CreatePropertyCommandValidator()
            .TestValidate(new CreatePropertyCommand { Name = new string('a', nameLength), CreatedBy = createdBy })
            .IsValid.Should().Be(expected);

    [Theory]
    [InlineData(1, "Please call me", true)]
    [InlineData(0, "Please call me", false)]
    [InlineData(1, "", false)]
    public void TourRequest_NeedsPropertyAndMessage(int propertyId, string message, bool expected) =>
        new TourSharingPropertyCommandValidator()
            .TestValidate(new TourSharingPropertyCommand { PropertyId = propertyId, Message = message })
            .IsValid.Should().Be(expected);
}
