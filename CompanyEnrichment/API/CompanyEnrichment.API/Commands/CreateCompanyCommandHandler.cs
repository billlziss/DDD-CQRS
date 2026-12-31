using CompanyEnrichment.API.Common;
using CompanyEnrichment.API.Models;
using CompanyEnrichment.Domain.DomainObjects;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.Domain.ValueObjects;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace CompanyEnrichment.API.Commands;

public class CreateCompanyCommandHandler
{
    private readonly IValidator<CreateCompanyCommand> _validator;
    private readonly ICompanyRepository _repository;
    private readonly IEnrichmentOrchestrator _enrichmentOrchestrator;
    private readonly ILogger<CreateCompanyCommandHandler> _logger;

    public CreateCompanyCommandHandler(
        IValidator<CreateCompanyCommand> validator,
        ICompanyRepository repository,
        IEnrichmentOrchestrator enrichmentOrchestrator,
        ILogger<CreateCompanyCommandHandler> logger)
    {
        _validator = validator;
        _repository = repository;
        _enrichmentOrchestrator = enrichmentOrchestrator;
        _logger = logger;
    }

    public virtual async Task<Result<CompanyModel>> HandleAsync(CreateCompanyCommand request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        if (!string.IsNullOrWhiteSpace(request.Domain))
        {
            var domain = CompanyDomain.From(request.Domain);
            if (await _repository.ExistsAsync(domain, ct))
                return Result<CompanyModel>.Conflict($"Company with domain {request.Domain} already exists");
        }

        var companyDomain = string.IsNullOrWhiteSpace(request.Domain) ? null : CompanyDomain.From(request.Domain);
        var company = Company.Create(request.Name, companyDomain);

        await _repository.AddAsync(company, ct);
        await _repository.SaveChangesAsync(ct);

        _logger.LogInformation("Created company {CompanyId} with name {Name}", company.Id, company.Name);

        if (request.EnrichImmediately)
        {
            await _enrichmentOrchestrator.EnrichAsync(company, ct);
            await _repository.SaveChangesAsync(ct);
        }

        return Result<CompanyModel>.Success(company.ToModel());
    }
}
