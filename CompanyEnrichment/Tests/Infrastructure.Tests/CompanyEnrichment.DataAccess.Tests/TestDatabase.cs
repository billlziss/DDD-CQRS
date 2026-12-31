using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CompanyEnrichment.DataAccess.Tests;

public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connection = new("DataSource=:memory:");
    private readonly DbContextOptions<CompanyEnrichmentDbContext> _options;

    public TestDatabase()
    {
        _connection.Open();
        _options = new DbContextOptionsBuilder<CompanyEnrichmentDbContext>().UseSqlite(_connection).Options;

        using var context = NewContext();
        context.Database.EnsureCreated();
    }

    // A new context per step makes reads come from the database, not from tracked objects.
    public CompanyEnrichmentDbContext NewContext() => new(_options);

    public void Dispose() => _connection.Dispose();
}
