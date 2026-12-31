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

    [Theory]
    [InlineData(null, null, true)]
    [InlineData("", "", true)]
    [InlineData("Ada", "ada@example.com", true)]
    [InlineData("Ada", "ada", false)]
    public void TourRequest_SenderIsOptionalButEmailMustBeAnAddress(string? name, string? email, bool expected) =>
        new TourSharingPropertyCommandValidator()
            .TestValidate(new TourSharingPropertyCommand { PropertyId = 1, Message = "Hello", YourName = name, YourEmail = email })
            .IsValid.Should().Be(expected);

    [Theory]
    [InlineData(200, 255, true)]
    [InlineData(201, 255, false)]
    [InlineData(200, 256, false)]
    public void TourRequest_LimitsTheSenderLengths(int nameLength, int emailLength, bool expected) =>
        new TourSharingPropertyCommandValidator()
            .TestValidate(new TourSharingPropertyCommand
            {
                PropertyId = 1, Message = "Hello",
                YourName = new string('a', nameLength), YourEmail = "@example.com".PadLeft(emailLength, 'a')
            })
            .IsValid.Should().Be(expected);

    [Theory]
    [InlineData(500, 500, true)]
    [InlineData(501, 500, false)]
    [InlineData(500, 501, false)]
    public void CreateAndUpdate_LimitTitleAndMetaDescription(int titleLength, int descriptionLength, bool expected)
    {
        var title = new string('a', titleLength);
        var description = new string('a', descriptionLength);

        new CreatePropertyCommandValidator()
            .TestValidate(new CreatePropertyCommand { Name = "Tower", CreatedBy = 1, Title = title, MetaDescription = description })
            .IsValid.Should().Be(expected);
        new UpdatePropertyCommandValidator()
            .TestValidate(new UpdatePropertyCommand { PropertyId = 1, Title = title, MetaDescription = description })
            .IsValid.Should().Be(expected);
    }
}
