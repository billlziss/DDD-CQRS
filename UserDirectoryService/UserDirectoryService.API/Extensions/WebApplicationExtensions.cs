using ZissCorp.Shared.Gateway.CorrelationId;
using ZissCorp.Shared.Gateway.Cors;
using ZissCorp.Shared.Api.Errors;
using Microsoft.EntityFrameworkCore;
using UserDirectoryService.Infrastructure.Context;

namespace UserDirectoryService.API.Extensions;

public static class WebApplicationExtensions
{
    /// <summary>
    /// Verifies database connectivity.
    /// Note: Migrations are managed by datum_api, not by microservices.
    /// </summary>
    public static async Task VerifyDatabaseConnectionAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<UserDirectoryDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            await context.Database.CanConnectAsync();
            logger.LogInformation("Database connection verified ({Environment})", app.Environment.EnvironmentName);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to connect to database: {Error}", ex.Message);
            // Don't throw — allow application to start; health check will detect the issue
        }
    }

    /// <summary>
    /// Configures the HTTP request pipeline for UserDirectoryService.
    /// </summary>
    public static WebApplication ConfigureUserDirectoryPipeline(this WebApplication app)
    {
        app.UseCorrelationId();
        app.UseZissCorpErrorHandling();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseGatewayCors();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapHealthChecks("/health");
        app.MapControllers();

        return app;
    }
}
