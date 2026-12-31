using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.Domain.ValueObjects;
using FluentValidation;

namespace CompanyEnrichment.API.Commands;

public class BulkEnrichCommandHandler
{
    private readonly IValidator<BulkEnrichCommand> _validator;
    private readonly ICompanyRepository _repository;
    private readonly IEnrichmentOrchestrator _enrichmentOrchestrator;

    public BulkEnrichCommandHandler(IValidator<BulkEnrichCommand> validator, ICompanyRepository repository, IEnrichmentOrchestrator enrichmentOrchestrator)
    {
        _validator = validator;
        _repository = repository;
        _enrichmentOrchestrator = enrichmentOrchestrator;
    }

    public virtual async Task<Result<BulkEnrichResultModel>> HandleAsync(BulkEnrichCommand request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        var requestedIds = request.CompanyIds.Distinct().ToList();
        var companyIds = requestedIds.Where(id => id != Guid.Empty).Select(CompanyId.From).ToList();
        var companies = (await _repository.GetByIdsAsync(companyIds, ct)).ToDictionary(c => c.Id.Value);

        var results = new List<EnrichmentResultModel>(requestedIds.Count);

        // One at a time: the companies share a DbContext, which is not thread-safe.
        // Saving after each one keeps finished work if a later company fails.
        foreach (var id in requestedIds)
        {
            if (!companies.TryGetValue(id, out var company))
            {
                results.Add(new EnrichmentResultModel(id, false, 0, null, $"Company {id} not found"));
                continue;
            }

            var success = await _enrichmentOrchestrator.EnrichAsync(company, ct);
            await _repository.SaveChangesAsync(ct);

            results.Add(new EnrichmentResultModel(
                id, success, company.EnrichmentScore.Value, company.EnrichmentSource,
                success ? null : "Enrichment failed or returned no data"));
        }

        var succeeded = results.Count(r => r.Success);
        return Result<BulkEnrichResultModel>.Success(
            new BulkEnrichResultModel(results.Count, succeeded, results.Count - succeeded, results));
    }
}
