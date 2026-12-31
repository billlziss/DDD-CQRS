using ZissCorp.Shared.Gateway.CorrelationId;
using ZissCorp.Shared.Gateway.Cors;
using ZissCorp.Shared.Api.Errors;
using StaticDataService.Infrastructure.Context;

namespace StaticDataService.API.Extensions;

public static class WebApplicationExtensions
{
    public static async Task VerifyDatabaseConnectionAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<StaticDataDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            await context.Database.CanConnectAsync();
            logger.LogInformation("Database connection verified ({Environment})", app.Environment.EnvironmentName);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to connect to database: {Error}", ex.Message);
        }
    }

    public static WebApplication ConfigureStaticDataPipeline(this WebApplication app)
    {
        app.UseCorrelationId();
        app.UseZissCorpErrorHandling();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseGatewayCors();

        app.MapHealthChecks("/health");
        app.MapControllers();

        return app;
    }
}
