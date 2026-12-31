
using CompanyEnrichment.API.Authorization;
using CompanyEnrichment.API.Middleware;
using CompanyEnrichment.API.Extensions;
using CompanyEnrichment.Infrastructure;
using CompanyEnrichment.DataAccess;
using ZissCorp.Shared.Api.Errors;
using ZissCorp.Shared.Api.Filters;
using ZissCorp.Shared.Gateway.Authentication;
using ZissCorp.Shared.Gateway.CorrelationId;

var builder = WebApplication.CreateBuilder(args);

// Handlers and validators
builder.Services.AddCompanyHandlers();

// Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// Access control
builder.Services.AddZissCorpAccessPolicies(builder.Configuration, CompanyPolicies.All);

// Correlation IDs and error responses
builder.Services.AddCorrelationIdTracking();
builder.Services.AddZissCorpErrorHandling();

// API
builder.Services.AddControllers(options => options.Filters.Add<RequestLoggingFilter>());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks().AddDbContextCheck<CompanyEnrichmentDbContext>();

var app = builder.Build();

app.UseCorrelationId();
app.UseZissCorpErrorHandling();
app.UseMiddleware<ExceptionHandlingMiddleware>();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
// app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

await app.RunAsync();

