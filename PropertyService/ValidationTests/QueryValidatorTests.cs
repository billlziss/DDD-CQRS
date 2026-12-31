using PropertyService.Application.Queries.Agent;
using PropertyService.Application.Queries.Property;
using PropertyService.Application.Queries.PropertyPrivacyAccess;
using PropertyService.Application.Queries.UserAccess;

namespace PropertyService.Validation.Tests;

public class QueryValidatorTests
{
    [Theory]
    [InlineData(1, 1, 20, true)]
    [InlineData(1, 1, 100, true)]
    [InlineData(0, 1, 20, false)]
    [InlineData(1, 0, 20, false)]
    [InlineData(1, 1, 0, false)]
    [InlineData(1, 1, 101, false)]
    public void Favorites_ChecksUserAndPaging(int userId, int page, int pageSize, bool expected) =>
        new GetFavoritePropertiesQueryValidator()
            .TestValidate(new GetFavoritePropertiesQuery { UserId = userId, PageNumber = page, PageSize = pageSize })
            .IsValid.Should().Be(expected);

    [Theory]
    [InlineData(1, 20, true)]
    [InlineData(1, int.MaxValue, true)]
    [InlineData(0, 20, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, -1, false)]
    public void Search_PagingMustBePositive(int page, int pageSize, bool expected) =>
        new SearchPropertiesQueryValidator()
            .TestValidate(new SearchPropertiesQuery { PageNumber = page, PageSize = pageSize }).IsValid.Should().Be(expected);

    [Theory]
    [InlineData(1, null, true)]
    [InlineData(1, 1, true)]
    [InlineData(1, 2, true)]
    [InlineData(0, null, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, 3, false)]
    public void Highlights_ChecksPropertyAndType(int propertyId, int? propertyType, bool expected) =>
        new GetPropertyHighlightsQueryValidator()
            .TestValidate(new GetPropertyHighlightsQuery { PropertyId = propertyId, PropertyType = propertyType })
            .IsValid.Should().Be(expected);

    [Theory]
    [InlineData(1, null, true)]
    [InlineData(null, "abc", true)]
    [InlineData(null, null, false)]
    [InlineData(null, "", false)]
    [InlineData(0, "abc", false)]
    public void Preview_NeedsAPropertyIdOrAHash(int? propertyId, string? hashId, bool expected) =>
        new GetPropertyPreviewQueryValidator()
            .TestValidate(new GetPropertyPreviewQuery { PropertyId = propertyId, HashId = hashId }).IsValid.Should().Be(expected);

    [Theory]
    [InlineData("value", true)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void GuidAndUsername_AreRequired(string? value, bool expected)
    {
        new GetPropertyByGuidQueryValidator()
            .TestValidate(new GetPropertyByGuidQuery { Guid = value! }).IsValid.Should().Be(expected);
        new GetAgentByUsernameQueryValidator()
            .TestValidate(new GetAgentByUsernameQuery { Username = value! }).IsValid.Should().Be(expected);
    }

    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(0, 1, false)]
    [InlineData(1, 0, false)]
    public void PropertyPrivacyAccess_NeedsPropertyAndConfiguration(int propertyId, int configurationId, bool expected) =>
        new CheckPropertyPrivacyAccessQueryValidator()
            .TestValidate(new CheckPropertyPrivacyAccessQuery { PropertyId = propertyId, ConfigurationId = configurationId })
            .IsValid.Should().Be(expected);

    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    public void UserPageAccess_NeedsAConfiguration(int configurationId, bool expected) =>
        new CheckUserPageAccessQueryValidator()
            .TestValidate(new CheckUserPageAccessQuery { ConfigurationId = configurationId }).IsValid.Should().Be(expected);
}
