
using CompanyEnrichment.API.Authorization;
using CompanyEnrichment.API.Middleware;
using CompanyEnrichment.API.Behaviors;
using CompanyEnrichment.Infrastructure;
using CompanyEnrichment.DataAccess;
using Datum.Shared.Api.Errors;
using ZissCorp.Shared.Gateway.Authentication;
using ZissCorp.Shared.Gateway.CorrelationId;
using MediatR;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

// MediatR & Validation
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
});
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

// Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// Access control
builder.Services.AddDatumAccessPolicies(builder.Configuration, CompanyPolicies.All);

// Correlation IDs and error responses
builder.Services.AddCorrelationIdTracking();
builder.Services.AddDatumErrorHandling();

// API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks().AddDbContextCheck<CompanyEnrichmentDbContext>();

var app = builder.Build();

app.UseCorrelationId();
app.UseDatumErrorHandling();
app.UseMiddleware<ExceptionHandlingMiddleware>();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
// app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health");

await app.RunAsync();

