using CompanyEnrichment.API.Authorization;
using CompanyEnrichment.API.Commands;
using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using CompanyEnrichment.API.Queries;
using CompanyEnrichment.Domain.Enums;
using CompanyEnrichment.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CompanyEnrichment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public class CompaniesController : ControllerBase
    {
        private readonly GetCompanyByIdQueryHandler _getCompanyById;
        private readonly GetCompanyByDomainQueryHandler _getCompanyByDomain;
        private readonly SearchCompaniesQueryHandler _searchCompanies;
        private readonly CreateCompanyCommandHandler _createCompany;
        private readonly EnrichCompanyCommandHandler _enrichCompany;
        private readonly RefreshEnrichmentCommandHandler _refreshEnrichment;
        private readonly BulkEnrichCommandHandler _bulkEnrich;

        public CompaniesController(
            GetCompanyByIdQueryHandler getCompanyById,
            GetCompanyByDomainQueryHandler getCompanyByDomain,
            SearchCompaniesQueryHandler searchCompanies,
            CreateCompanyCommandHandler createCompany,
            EnrichCompanyCommandHandler enrichCompany,
            RefreshEnrichmentCommandHandler refreshEnrichment,
            BulkEnrichCommandHandler bulkEnrich)
        {
            _getCompanyById = getCompanyById;
            _getCompanyByDomain = getCompanyByDomain;
            _searchCompanies = searchCompanies;
            _createCompany = createCompany;
            _enrichCompany = enrichCompany;
            _refreshEnrichment = refreshEnrichment;
            _bulkEnrich = bulkEnrich;
        }

        [HttpGet("{id:guid}")]
        [Authorize(Policy = CompanyPolicies.Read)]
        [ProducesResponseType(typeof(CompanyModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        {
            Result<CompanyModel> result = await _getCompanyById.HandleAsync(new GetCompanyByIdQuery(id), ct);
            return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
        }

        [HttpGet("by-domain/{domain}")]
        [Authorize(Policy = CompanyPolicies.Read)]
        [ProducesResponseType(typeof(CompanyModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByDomain(string domain, CancellationToken ct)
        {
            Result<CompanyModel> result = await _getCompanyByDomain.HandleAsync(new GetCompanyByDomainQuery(domain), ct);
            return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
        }

        [HttpGet]
        [Authorize(Policy = CompanyPolicies.Read)]
        [ProducesResponseType(typeof(PagedResult<CompanySummaryModel>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Search(
            [FromQuery] string? search, [FromQuery] string? industry,
            [FromQuery] EnrichmentStatus? status, [FromQuery] int? minScore,
            [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
        {
            // Uses Domain.Interfaces.PagedResult and Domain.Interfaces.CompanySummaryDto
            var query = new SearchCompaniesQuery(search, industry, status, minScore, page, pageSize);
            return Ok(await _searchCompanies.HandleAsync(query, ct));
        }

        [HttpPost]
        [Authorize(Policy = CompanyPolicies.Write)]
        [ProducesResponseType(typeof(CompanyModel), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Create([FromBody] CreateCompanyRequestModel request, CancellationToken ct)
        {
            var command = new CreateCompanyCommand(request.Name, request.Domain, request.EnrichImmediately);
            var result = await _createCompany.HandleAsync(command, ct);

            if (!result.IsSuccess)
            {
                return result.ErrorType switch
                {
                    ResultErrorType.Conflict => Conflict(new { error = result.Error }),
                    _ => BadRequest(new { error = result.Error })
                };
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
        }

        [HttpPost("{id:guid}/enrich")]
        [Authorize(Policy = CompanyPolicies.Write)]
        [ProducesResponseType(typeof(EnrichmentResultModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Enrich(Guid id, CancellationToken ct)
        {
            var result = await _enrichCompany.HandleAsync(new EnrichCompanyCommand(id), ct);
            return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
        }

        [HttpPost("{id:guid}/refresh")]
        [Authorize(Policy = CompanyPolicies.Write)]
        [ProducesResponseType(typeof(EnrichmentResultModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Refresh(Guid id, CancellationToken ct)
        {
            var result = await _refreshEnrichment.HandleAsync(new RefreshEnrichmentCommand(id), ct);

            if (result.IsSuccess)
                return Ok(result.Value);

            return result.ErrorType == ResultErrorType.Conflict
                ? Conflict(new { error = result.Error })
                : NotFound(new { error = result.Error });
        }

        [HttpPost("bulk-enrich")]
        [Authorize(Policy = CompanyPolicies.Write)]
        [ProducesResponseType(typeof(BulkEnrichResultModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> BulkEnrich([FromBody] BulkEnrichRequest request, CancellationToken ct)
        {
            var result = await _bulkEnrich.HandleAsync(new BulkEnrichCommand(request.CompanyIds), ct);
            return Ok(result.Value);
        }
    }
}
