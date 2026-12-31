using ContentService.Application.Queries.Common;
using ZissCorp.Shared.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContentService.API.Controllers;

/// <summary>
/// Controller for common/static data operations (datum_child_api patterns).
/// Route: /api/v1/common
/// </summary>
[ApiController]
[Route("api/v1/common")]
public class CommonController : ZissCorpControllerBase
{
    private readonly GetStaticDataQueryHandler _getStaticData;
    private readonly GetRegionCriteriaQueryHandler _getRegionCriteria;
    private readonly ILogger<CommonController> _logger;

    public CommonController(
        GetStaticDataQueryHandler getStaticData,
        GetRegionCriteriaQueryHandler getRegionCriteria,
        ILogger<CommonController> logger)
    {
        _getStaticData = getStaticData;
        _getRegionCriteria = getRegionCriteria;
        _logger = logger;
    }

    /// <summary>
    /// Get all static data (datum_child_api: GET /v1/get-static-data).
    /// Returns exchange statuses, industry roles, broker types, investor types, and space needs.
    /// </summary>
    [HttpGet("static-data")]
    [HttpGet("get-static-data")] // Legacy route for compatibility
    [AllowAnonymous]
    public async Task<IActionResult> GetStaticData(CancellationToken ct)
    {
        var query = new GetStaticDataQuery();
        var result = await _getStaticData.HandleAsync(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get acquisition criteria types (states) with subtypes (cities) filtered by region.
    /// (datum_child_api: POST /v1/getStateCityBaseOnPrefferedRegion)
    /// </summary>
    [HttpPost("region-criteria")]
    [HttpPost("getStateCityBaseOnPrefferedRegion")] // Legacy route for compatibility
    [AllowAnonymous]
    public async Task<IActionResult> GetRegionCriteria([FromBody] GetRegionCriteriaRequest request, CancellationToken ct)
    {
        var query = new GetRegionCriteriaQuery { RegionIds = request.RegionIds };
        var result = await _getRegionCriteria.HandleAsync(query, ct);
        return ToApiResponse(result);
    }
}

/// <summary>
/// Request model for GetRegionCriteria endpoint.
/// </summary>
public class GetRegionCriteriaRequest
{
    public List<int>? RegionIds { get; set; }
}
