using ContentService.API.Extensions;
using ZissCorp.Shared.KeyVault;

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// AZURE KEY VAULT CONFIGURATION
// ============================================================================
// Configure Azure Key Vault if enabled
builder.Configuration.AddZissCorpKeyVault();

// Add all API layer services
builder.Services.AddContentApiLayer(builder.Configuration);

var app = builder.Build();

// ============================================================================
// DATABASE CONNECTION VERIFICATION
// ============================================================================
// Note: Migrations are managed by datum_api, not by microservices.
// Only verify connectivity. If tables are missing, run migrations from datum_api.
await app.VerifyDatabaseConnectionAsync();

// Configure HTTP request pipeline
app.ConfigureContentPipeline();

app.Run();
