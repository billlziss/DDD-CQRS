using ApiKeyService.Domain.Entities;
using ApiKeyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Infrastructure.Seeding;

/// <summary>
/// Seeds initial data required for the ApiKeyService to function.
/// Seeds: ScopeActions, ScopeResources, ScopeDefinitions
/// </summary>
public interface IDatabaseSeeder
{
    Task SeedAsync(CancellationToken ct = default);
}

public class DatabaseSeeder : IDatabaseSeeder
{
    private readonly ApiKeyServiceDbContext _context;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(
        ApiKeyServiceDbContext context,
        ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        await SeedScopeActionsAsync(ct);
        await SeedScopeResourcesAsync(ct);
        await SeedScopeDefinitionsAsync(ct);
    }

    private async Task SeedScopeActionsAsync(CancellationToken ct)
    {
        var actions = new[]
        {
            ScopeAction.Create("read", "Read", "Permission to read/view resources", 1),
            ScopeAction.Create("write", "Write", "Permission to create/update resources", 2),
            ScopeAction.Create("delete", "Delete", "Permission to delete resources", 3),
            ScopeAction.Create("manage", "Manage", "Full management permissions", 4)
        };

        var existing = await _context.ScopeActions.Select(a => a.Code).ToListAsync(ct);
        var missing = actions.Where(a => !existing.Contains(a.Code)).ToList();

        await AddOneByOneAsync(missing, ct);
        _logger.LogInformation("Seeded {Count} scope actions", missing.Count);
    }

    private async Task SeedScopeResourcesAsync(CancellationToken ct)
    {
        var resources = new[]
        {
            ScopeResource.Create("apikeys", "API Keys", "API key management", 1),
            ScopeResource.Create("scopes", "Scopes", "Scope definition management", 2),
            ScopeResource.Create("endpoints", "Endpoints", "Endpoint-scope mapping management", 3),
            ScopeResource.Create("users", "Users", "User management", 4),
            ScopeResource.Create("contacts", "Contacts", "Contact details of users", 5),
            ScopeResource.Create("companies", "Companies", "Company enrichment", 6)
        };

        var existing = await _context.ScopeResources.Select(r => r.Code).ToListAsync(ct);
        var missing = resources.Where(r => !existing.Contains(r.Code)).ToList();

        await AddOneByOneAsync(missing, ct);
        _logger.LogInformation("Seeded {Count} scope resources", missing.Count);
    }

    private async Task SeedScopeDefinitionsAsync(CancellationToken ct)
    {
        (string Action, string Resource, string Description)[] definitions =
        [
            ("read", "apikeys", "Read API keys"),
            ("write", "apikeys", "Create/update API keys"),
            ("delete", "apikeys", "Delete API keys"),
            ("manage", "apikeys", "Full API key management"),

            ("read", "scopes", "Read scope definitions"),
            ("manage", "scopes", "Manage scope definitions"),

            ("read", "endpoints", "Read endpoint mappings"),
            ("manage", "endpoints", "Manage endpoint mappings"),

            ("read", "users", "Read user information"),
            ("manage", "users", "Manage users"),

            ("read", "contacts", "Read contact details of users"),

            ("read", "companies", "Read companies"),
            ("write", "companies", "Create and enrich companies")
        ];

        var actions = await _context.ScopeActions.ToDictionaryAsync(a => a.Code, ct);
        var resources = await _context.ScopeResources.ToDictionaryAsync(r => r.Code, ct);
        var existing = await _context.ScopeDefinitions.Select(d => d.ScopeString).ToListAsync(ct);

        var missing = definitions
            .Where(d => !existing.Contains($"{d.Action}:{d.Resource}"))
            .Select(d => ScopeDefinition.Create(
                actions[d.Action].Id, resources[d.Resource].Id, d.Action, d.Resource, d.Description))
            .ToList();

        await AddOneByOneAsync(missing, ct);
        _logger.LogInformation("Seeded {Count} scope definitions", missing.Count);
    }

    /// <summary>
    /// New rows all have the ID 0 until they are saved, and EF Core refuses to track two rows with the same ID.
    /// </summary>
    private async Task AddOneByOneAsync<T>(IEnumerable<T> entities, CancellationToken ct) where T : class
    {
        foreach (var entity in entities)
        {
            _context.Add(entity);
            await _context.SaveChangesAsync(ct);
        }
    }
}
