using FluentAssertions;
using PropertyService.Application.Queries.Property;
using Xunit;

namespace PropertyService.Test.Application;

public class PropertySearchCriteriaTests
{
    [Fact]
    public void ToFilter_ShouldCarryTheRequestNamesOverToTheFilter()
    {
        var filter = new GetTotalByFilterQuery
        {
            PropertyType = new() { 1 }, PropertyFilter = new() { 2 }, MinLotSize = 3, MaxLotSize = 4,
            MinSqFeet = 5, MaxSqFeet = 6, MinYearBuilt = 7, MaxYearBuilt = 8, DayOnMarketFrom = 9, DayOnMarketTo = 10
        }.ToFilter();

        filter.Should().BeEquivalentTo(new
        {
            AcquisitionTypeIds = new[] { 1 }, AcquisitionSubTypeIds = new[] { 2 }, MinAcres = 3m, MaxAcres = 4m,
            MinSqFeet = 5m, MaxSqFeet = 6m, MinYearBuilt = 7, MaxYearBuilt = 8, DayOnMarketFrom = 9, DayOnMarketTo = 10
        });
    }
}
