using ZissCorp.Shared.Api;
using DocumentService.Application.Commands.Maintenance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentService.API.Controllers;

/// <summary>
/// Controller for maintenance operations (temp file cleanup, etc.).
/// Route: /api/v1/maintenance
/// </summary>
[ApiController]
[Route("api/v1/maintenance")]
public class MaintenanceController : ZissCorpControllerBase
{
    private readonly CleanupTempFilesCommandHandler _cleanupTempFiles;
    private readonly ILogger<MaintenanceController> _logger;

    public MaintenanceController(
        CleanupTempFilesCommandHandler cleanupTempFiles,
        ILogger<MaintenanceController> logger)
    {
        _cleanupTempFiles = cleanupTempFiles;
        _logger = logger;
    }

    /// <summary>
    /// Clean up expired temporary files from blob storage and local disk.
    /// Migrated from datum_child_api CronController::index() (GET /v1/remove-temp-folder).
    /// Admin-only endpoint.
    /// </summary>
    [HttpPost("cleanup-temp-files")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CleanupTempFiles(CancellationToken ct = default)
    {
        _logger.LogInformation("Temp file cleanup requested");

        var command = new CleanupTempFilesCommand();
        var result = await _cleanupTempFiles.HandleAsync(command, ct);

        return ToApiResponse(result);
    }
}
