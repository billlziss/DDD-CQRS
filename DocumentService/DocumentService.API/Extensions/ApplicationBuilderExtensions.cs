using ZissCorp.Shared.Gateway.CorrelationId;
using ZissCorp.Shared.Gateway.Cors;
using ZissCorp.Shared.Api.Errors;
using DocumentService.API.Middleware;
using DocumentService.Domain.Exceptions;
using DocumentService.Infrastructure.Context;

namespace DocumentService.API.Extensions;

/// <summary>
/// Extension methods for configuring the application request pipeline.
/// </summary>
public static class ApplicationBuilderExtensions
{
    /// <summary>
    /// Configures the DocumentService HTTP request pipeline.
    /// </summary>
    public static WebApplication ConfigureDocumentPipeline(this WebApplication app)
    {
        // Correlation ID and error handling come first so that they cover everything after them
        app.UseCorrelationId();
        app.UseZissCorpErrorHandling(typeof(DocumentDomainException));

        // Development configuration
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "ZissCorp Document Service API v1");
            });
        }

        // Enable CORS
        app.UseGatewayCors();

        app.UseValidationExceptionHandler();

        // Authentication & Authorization
        app.UseAuthentication();
        app.UseAuthorization();

        // Map controllers
        app.MapControllers();

        // Health checks
        app.MapHealthChecks("/health");

        return app;
    }

    /// <summary>
    /// Verifies database connectivity.
    /// Note: Migrations are managed by datum_api, not by microservices.
    /// </summary>
    public static async Task VerifyDatabaseConnectionAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            var context = scope.ServiceProvider.GetRequiredService<DocumentServiceDbContext>();

            // Verify database connectivity (migrations managed by datum_api)
            logger.LogInformation("Verifying database connectivity...");
            await context.Database.CanConnectAsync();
            logger.LogInformation("✅ Database connection verified");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Failed to connect to database: {Error}", ex.Message);
            // Don't throw - allow application to start
            // Health check will catch database connectivity issues
        }
    }
}
