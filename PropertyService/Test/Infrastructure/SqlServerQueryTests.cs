using System.Data;
using System.Data.Common;
using Datum.Shared.Domain;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using PropertyService.Domain.Models;
using PropertyService.Infrastructure.Context;
using PropertyService.Infrastructure.Repositories;
using PropertyService.Infrastructure.Services;
using Xunit;

namespace PropertyService.Test.Infrastructure;

/// <summary>
/// Builds the real SQL Server commands without a server. The in-memory provider would hide queries that EF cannot turn into SQL.
/// </summary>
public class SqlServerQueryTests
{
    private readonly RecordingInterceptor _recorder = new();
    private readonly PropertyServiceDbContext _context;

    public SqlServerQueryTests()
    {
        var options = new DbContextOptionsBuilder<PropertyServiceDbContext>()
            .UseSqlServer("Server=unused;Database=unused")
            .AddInterceptors(_recorder, new NoConnectionInterceptor())
            .Options;
        _context = new PropertyServiceDbContext(options, Mock.Of<IDomainEventDispatcher>());
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("name", "asc")]
    [InlineData("name", "desc")]
    [InlineData("price", "asc")]
    [InlineData("price", "desc")]
    [InlineData("date", "asc")]
    [InlineData("date", "desc")]
    [InlineData("displayorder", "asc")]
    [InlineData("displayorder", "desc")]
    public async Task AdvancedSearch_ShouldTranslateToSql_ForEverySort(string? column, string? order)
    {
        await Search(new PropertySearchFilter { SortColumn = column, SortOrder = order, PageNumber = 1, PageSize = 10 });

        _recorder.Commands.Should().HaveCount(2);
    }

    [Fact]
    public async Task AdvancedSearch_ShouldTranslateToSql_WithEveryFilter()
    {
        await Search(new PropertySearchFilter
        {
            ConfigurationId = 1, PropertyStatusId = 1, EntityStatusId = 1, IsFeatured = true, Keyword = "plaza",
            States = new() { "TX" }, Cities = new() { "Austin" }, ZipCode = "78701",
            MinLatitude = 1, MaxLatitude = 2, MinLongitude = 1, MaxLongitude = 2,
            MinPrice = 1, MaxPrice = 2, MinPricePSF = 1, MaxPricePSF = 2, MinCapRate = 1, MaxCapRate = 2,
            MinNOI = 1, MaxNOI = 2, MinWalt = 1, MaxWalt = 2, MinOccupancy = 1, MaxOccupancy = 2,
            MinSqFeet = 1, MaxSqFeet = 2, MinAcres = 1, MaxAcres = 2, MinYearBuilt = 1990, MaxYearBuilt = 2000,
            AcquisitionTypeIds = new() { 1 }, AcquisitionSubTypeIds = new() { 2 }, DayOnMarketFrom = 1, DayOnMarketTo = 30,
            PageNumber = 1, PageSize = 10
        });

        _recorder.Commands.Should().HaveCount(2);
    }

    public static TheoryData<PropertySearchFilter> BuildingTypeAndDateFilters => new()
    {
        new() { MinSqFeet = 1 }, new() { MaxSqFeet = 1 }, new() { MinAcres = 1 }, new() { MaxAcres = 1 },
        new() { MinYearBuilt = 1 }, new() { MaxYearBuilt = 1 }, new() { AcquisitionTypeIds = new() { 1 } },
        new() { AcquisitionSubTypeIds = new() { 1 } }, new() { DayOnMarketFrom = 1 }, new() { DayOnMarketTo = 1 },
        new() { DayOnMarketFrom = int.MaxValue }, new() { DayOnMarketTo = int.MaxValue }, new() { DayOnMarketFrom = int.MinValue },
        new() { AgentId = 1 }
    };

    [Theory]
    [MemberData(nameof(BuildingTypeAndDateFilters))]
    public async Task EachFilter_ShouldReachSqlServer_InBothTheSearchAndTheTotal(PropertySearchFilter filter)
    {
        await Search(filter);
        await new PropertyRepository(_context).GetTotalByFilterAsync(filter, CancellationToken.None);

        // Count, page, total. A search without filters sends no values with its count.
        _recorder.Commands.Should().HaveCount(3);
        _recorder.Commands[0].Should().Be(1);
        _recorder.Commands[2].Should().Be(1);
    }

    [Fact]
    public async Task AddPressReleaseHistory_ShouldSendOnlyTheSixColumnValues()
    {
        var service = new PressReleaseService(_context, NullLogger<PressReleaseService>.Instance);

        await service.AddPressReleaseHistoryAsync(1, 2, "file.pdf", "0.0.0.0", 3, CancellationToken.None);

        _recorder.Commands.Should().ContainSingle().Which.Should().Be(6);
    }

    private Task Search(PropertySearchFilter filter) =>
        new PropertyRepository(_context).AdvancedSearchAsync(filter, CancellationToken.None);

    private sealed class NoConnectionInterceptor : DbConnectionInterceptor
    {
        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(
            DbConnection connection, ConnectionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(InterceptionResult.Suppress());
    }

    private sealed class RecordingInterceptor : DbCommandInterceptor
    {
        public List<int> Commands { get; } = new();

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            Commands.Add(command.Parameters.Count);
            var table = new DataTable();
            if (command.CommandText.StartsWith("SELECT COUNT"))
            {
                table.Columns.Add("Count", typeof(int));
                table.Rows.Add(0);
            }
            return ValueTask.FromResult(InterceptionResult<DbDataReader>.SuppressWithResult(table.CreateDataReader()));
        }

        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            Commands.Add(command.Parameters.Count);
            return ValueTask.FromResult(InterceptionResult<int>.SuppressWithResult(1));
        }
    }
}
