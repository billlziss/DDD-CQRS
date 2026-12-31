using System.Data;
using System.Data.Common;
using Datum.Shared.Domain;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Moq;
using PropertyService.Infrastructure.Context;
using PropertyService.Infrastructure.Repositories;
using Xunit;

namespace PropertyService.Test.Infrastructure;

/// <summary>
/// Builds the real SQL Server commands without a server. The in-memory provider would hide lookups that EF cannot turn into SQL.
/// </summary>
public class IdLookupSqlTests
{
    private readonly RecordingInterceptor _recorder = new();
    private readonly PropertyServiceDbContext _context;

    public IdLookupSqlTests()
    {
        var options = new DbContextOptionsBuilder<PropertyServiceDbContext>()
            .UseSqlServer("Server=unused;Database=unused")
            .AddInterceptors(_recorder, new NoConnectionInterceptor())
            .Options;
        _context = new PropertyServiceDbContext(options, Mock.Of<IDomainEventDispatcher>());
    }

    [Fact]
    public async Task GetByIds_ShouldSendTheValidIdsInOneQuery()
    {
        await new PropertyRepository(_context).GetByIdsAsync(new[] { 7, 0, -1, 9 });

        _recorder.Commands.Should().ContainSingle().Which.Should().Equal("[7,9]");
    }

    [Fact]
    public async Task GetByIds_ShouldNotQuery_WhenNoIdIsValid()
    {
        var result = await new PropertyRepository(_context).GetByIdsAsync(new[] { 0 });

        result.Should().BeEmpty();
        _recorder.Commands.Should().BeEmpty();
    }

    private sealed class NoConnectionInterceptor : DbConnectionInterceptor
    {
        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(
            DbConnection connection, ConnectionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(InterceptionResult.Suppress());
    }

    private sealed class RecordingInterceptor : DbCommandInterceptor
    {
        public List<object?[]> Commands { get; } = new();

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
            DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            Commands.Add(command.Parameters.Cast<DbParameter>().Select(p => p.Value).ToArray());
            return ValueTask.FromResult(InterceptionResult<DbDataReader>.SuppressWithResult(new DataTable().CreateDataReader()));
        }
    }
}
