using System.Data;
using System.Data.Common;
using Datum.Shared.Domain;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Moq;
using ApiKeyService.Domain.ValueObjects;
using ApiKeyService.Infrastructure.Context;
using ApiKeyService.Infrastructure.Repositories;
using Xunit;

namespace ApiKeyService.Test.Infrastructure;

/// <summary>
/// Builds the real SQL Server commands without a server. The in-memory provider would hide lookups that EF cannot turn into SQL.
/// </summary>
public class IdLookupSqlTests
{
    private readonly RecordingInterceptor _recorder = new();
    private readonly ApiKeyServiceDbContext _context;

    public IdLookupSqlTests()
    {
        var options = new DbContextOptionsBuilder<ApiKeyServiceDbContext>()
            .UseSqlServer("Server=unused;Database=unused")
            .AddInterceptors(_recorder, new NoConnectionInterceptor())
            .Options;
        _context = new ApiKeyServiceDbContext(options, Mock.Of<IDomainEventDispatcher>());
    }

    [Fact]
    public async Task ScopeAction_GetById_ShouldSendTheId()
    {
        await new ScopeActionRepository(_context).GetByIdAsync(ScopeActionId.From(7));

        _recorder.Commands.Should().ContainSingle().Which.Should().Equal(7);
    }

    [Fact]
    public async Task ScopeResource_GetById_ShouldSendTheId()
    {
        await new ScopeResourceRepository(_context).GetByIdAsync(ScopeResourceId.From(7));

        _recorder.Commands.Should().ContainSingle().Which.Should().Equal(7);
    }

    [Fact]
    public async Task ScopeDefinition_GetById_ShouldSendTheId()
    {
        await new ScopeDefinitionRepository(_context).GetByIdAsync(ScopeDefinitionId.From(7));

        _recorder.Commands.Should().ContainSingle().Which.Should().Equal(7);
    }

    [Fact]
    public async Task EndpointScopeMapping_GetById_ShouldSendTheId()
    {
        await new EndpointScopeMappingRepository(_context).GetByIdAsync(EndpointMappingId.From(7));

        _recorder.Commands.Should().ContainSingle().Which.Should().Equal(7);
    }

    [Fact]
    public async Task EndpointScopeMapping_GetByRoute_ShouldSendMethodAndRoute()
    {
        await new EndpointScopeMappingRepository(_context).GetByRouteAsync("get", "/API/v1/things");

        _recorder.Commands.Should().ContainSingle().Which.Should().Equal("GET", "/api/v1/things");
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
