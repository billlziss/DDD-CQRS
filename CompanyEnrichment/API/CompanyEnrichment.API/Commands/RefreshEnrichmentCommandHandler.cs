using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using CompanyEnrichment.Domain.Enums;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.Domain.ValueObjects;
using MediatR;

namespace CompanyEnrichment.API.Commands;

public sealed class RefreshEnrichmentCommandHandler : IRequestHandler<RefreshEnrichmentCommand, Result<EnrichmentResultModel>>
{
    private readonly ICompanyRepository _repository;
    private readonly IEnrichmentOrchestrator _enrichmentOrchestrator;

    public RefreshEnrichmentCommandHandler(ICompanyRepository repository, IEnrichmentOrchestrator enrichmentOrchestrator)
    {
        _repository = repository;
        _enrichmentOrchestrator = enrichmentOrchestrator;
    }

    public async Task<Result<EnrichmentResultModel>> Handle(RefreshEnrichmentCommand request, CancellationToken ct)
    {
        var company = await _repository.GetByIdAsync(CompanyId.From(request.CompanyId), ct);

        if (company is null)
            return Result<EnrichmentResultModel>.NotFound($"Company {request.CompanyId} not found");

        if (company.Status == EnrichmentStatus.Pending)
            return Result<EnrichmentResultModel>.Conflict($"Company {request.CompanyId} has not been enriched yet");

        company.RequestRefresh();
        var success = await _enrichmentOrchestrator.EnrichAsync(company, ct);
        await _repository.SaveChangesAsync(ct);

        return Result<EnrichmentResultModel>.Success(new EnrichmentResultModel(
            company.Id.Value, success, company.EnrichmentScore.Value,
            company.EnrichmentSource, success ? null : "Enrichment failed or returned no data"));
    }
}
