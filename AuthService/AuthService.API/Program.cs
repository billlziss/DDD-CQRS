using AuthService.API.Extensions;
using ZissCorp.Shared.KeyVault;

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// AZURE KEY VAULT CONFIGURATION
// ============================================================================
// Configure Azure Key Vault if enabled
// Local (Development) and Dev environments share datum-keyvault-staging
// Staging uses datum-keyvault-staging
// Production uses datum-keyvault-prod
//
// Key Vault secrets are mapped to configuration:
// - "Authentication--JwtKey" -> "Authentication:JwtKey"
// - "ConnectionStrings--DefaultConnection" -> "ConnectionStrings:DefaultConnection"
builder.Configuration.AddZissCorpKeyVault();

// Add all API layer services
builder.Services.AddAuthApiLayer(builder.Configuration);

var app = builder.Build();

// Verify database connectivity (migrations managed by datum_api)
await app.VerifyDatabaseConnectionAsync();

// Configure HTTP request pipeline
app.ConfigureAuthPipeline();

app.Run();

