using FluentAssertions;
using FluentValidation;
using PropertyService.Application.Queries.Agent;
using PropertyService.Application.Queries.Property;
using PropertyService.Application.Queries.PropertyPrivacyAccess;
using PropertyService.Application.Queries.UserAccess;
using Xunit;

namespace PropertyService.Test.Application;

public class QueryValidatorTests
{
    [Fact]
    public void ValidRequests_Pass()
    {
        IsValid(new GetFavoritePropertiesQueryValidator(), new GetFavoritePropertiesQuery { UserId = 1 }).Should().BeTrue();
        IsValid(new SearchPropertiesQueryValidator(), new SearchPropertiesQuery { PageSize = int.MaxValue }).Should().BeTrue();
        IsValid(new GetPropertyHighlightsQueryValidator(), new GetPropertyHighlightsQuery { PropertyId = 1 }).Should().BeTrue();
        IsValid(new GetPropertyPreviewQueryValidator(), new GetPropertyPreviewQuery { PropertyId = 1 }).Should().BeTrue();
        IsValid(new GetPropertyPreviewQueryValidator(), new GetPropertyPreviewQuery { HashId = "abc" }).Should().BeTrue();
    }

    [Theory]
    [InlineData(0, 1, 20)]
    [InlineData(1, 0, 20)]
    [InlineData(1, 1, 0)]
    [InlineData(1, 1, 101)]
    public void Favorites_WithBadUserOrPaging_Fail(int userId, int page, int pageSize) =>
        IsValid(new GetFavoritePropertiesQueryValidator(),
            new GetFavoritePropertiesQuery { UserId = userId, PageNumber = page, PageSize = pageSize }).Should().BeFalse();

    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, -1)]
    public void Search_WithBadPaging_Fails(int page, int pageSize) =>
        IsValid(new SearchPropertiesQueryValidator(),
            new SearchPropertiesQuery { PageNumber = page, PageSize = pageSize }).Should().BeFalse();

    [Fact]
    public void MissingIdentifiers_Fail()
    {
        IsValid(new GetPropertyByGuidQueryValidator(), new GetPropertyByGuidQuery()).Should().BeFalse();
        IsValid(new GetAgentByUsernameQueryValidator(), new GetAgentByUsernameQuery()).Should().BeFalse();
        IsValid(new GetPropertyPreviewQueryValidator(), new GetPropertyPreviewQuery()).Should().BeFalse();
        IsValid(new GetPropertyHighlightsQueryValidator(), new GetPropertyHighlightsQuery { PropertyId = 1, PropertyType = 3 }).Should().BeFalse();
        IsValid(new CheckPropertyPrivacyAccessQueryValidator(), new CheckPropertyPrivacyAccessQuery { ConfigurationId = 1 }).Should().BeFalse();
        IsValid(new CheckUserPageAccessQueryValidator(), new CheckUserPageAccessQuery()).Should().BeFalse();
    }

    private static bool IsValid<T>(AbstractValidator<T> validator, T request) => validator.Validate(request).IsValid;
}
