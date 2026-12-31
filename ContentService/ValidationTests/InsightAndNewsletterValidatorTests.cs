using ContentService.Application.Commands.Insights;
using ContentService.Application.Commands.Newsletter;
using ContentService.Application.Queries.Insights;

namespace ContentService.Validation.Tests;

public class InsightAndNewsletterValidatorTests
{
    [Theory]
    [InlineData(1, 9, true)]
    [InlineData(1, 100, true)]
    [InlineData(0, 9, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, 101, false)]
    public void InsightListing_PagingMustBeInRange(int page, int pageSize, bool expected) =>
        new GetInsightListingQueryValidator()
            .TestValidate(new GetInsightListingQuery { Page = page, PageSize = pageSize }).IsValid.Should().Be(expected);

    [Theory]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [InlineData(-1, false)]
    public void TrackDocument_NeedsAnInsight(int insightId, bool expected) =>
        new TrackInsightDocumentCommandValidator()
            .TestValidate(new TrackInsightDocumentCommand { InsightId = insightId }).IsValid.Should().Be(expected);

    [Theory]
    [InlineData(1, null, true)]
    [InlineData(1, 5, true)]
    [InlineData(0, null, false)]
    [InlineData(1, 0, false)]
    public void TrackPageView_NeedsAnInsightAndAValidHost(int insightId, int? hostedConfigurationId, bool expected) =>
        new TrackInsightPageViewCommandValidator()
            .TestValidate(new TrackInsightPageViewCommand { InsightId = insightId, HostedConfigurationId = hostedConfigurationId })
            .IsValid.Should().Be(expected);

    [Theory]
    [InlineData("reader@example.com", true)]
    [InlineData("reader", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Newsletter_NeedsAnEmailAddress(string? email, bool expected) =>
        new SubscribeNewsletterCommandValidator()
            .TestValidate(new SubscribeNewsletterCommand { Email = email! }).IsValid.Should().Be(expected);

    [Theory]
    [InlineData(255, true)]
    [InlineData(256, false)]
    public void Newsletter_LimitsTheEmailLength(int length, bool expected) =>
        new SubscribeNewsletterCommandValidator()
            .TestValidate(new SubscribeNewsletterCommand { Email = "@example.com".PadLeft(length, 'a') })
            .IsValid.Should().Be(expected);
}
