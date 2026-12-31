using ContentService.Application.Commands.Insights;
using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace ContentService.Test.Application.Commands;

public class CreateNonHostedInsightRedirectCommandHandlerTests
{
    [Theory]
    [InlineData("two.example.com")]
    [InlineData("https://two.example.com")]
    [InlineData("https://two.example.com/")]
    public async Task Handle_ShouldBuildAValidAddress_HoweverTheSiteWasSaved(string siteUrl)
    {
        var insight = Insight.Create("Title", null, null, configurationId: 2);
        var insights = new Mock<IInsightRepository>();
        insights.Setup(r => r.GetByHashIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(insight);
        var configurations = new Mock<IAuthServiceConfigurationClient>();
        configurations.Setup(c => c.GetByIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(new ConfigurationDto { SiteUrl = siteUrl });

        var result = await new CreateNonHostedInsightRedirectCommandHandler(
                insights.Object, Mock.Of<IInsightsPageTrackHistoryRepository>(), configurations.Object)
            .HandleAsync(new CreateNonHostedInsightRedirectCommand { HashId = "5" }, CancellationToken.None);

        result.Value!.Url.Should().StartWith("https://two.example.com/insight/");
    }
}
