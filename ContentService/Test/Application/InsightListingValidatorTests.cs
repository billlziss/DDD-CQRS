using ContentService.Application.Queries.Insights;
using FluentAssertions;
using Xunit;

namespace ContentService.Test.Application;

public class InsightListingValidatorTests
{
    [Theory]
    [InlineData(1, 9, true)]
    [InlineData(1, 100, true)]
    [InlineData(0, 9, false)]
    [InlineData(1, 0, false)]
    [InlineData(1, 101, false)]
    public void Paging_MustBeInRange(int page, int pageSize, bool expected) =>
        new GetInsightListingQueryValidator()
            .Validate(new GetInsightListingQuery { Page = page, PageSize = pageSize }).IsValid.Should().Be(expected);
}
