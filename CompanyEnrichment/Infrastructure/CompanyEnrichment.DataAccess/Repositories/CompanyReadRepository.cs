using CompanyEnrichment.Domain.Enums;
using CompanyEnrichment.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyEnrichment.DataAccess.Repositories
{
    public sealed class CompanyReadRepository : ICompanyReadRepository
    {
        private readonly CompanyEnrichmentDbContext _context;

        public CompanyReadRepository(CompanyEnrichmentDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<CompanySummary>> SearchAsync(
            string? searchTerm,
            string? industry,
            EnrichmentStatus? status,
            int? minEnrichmentScore,
            int page,
            int pageSize,
            CancellationToken ct = default)
        {
            var query = _context.Companies.AsNoTracking();

            // Value objects are stored through value converters, so EF Core cannot translate their .Value.
            // Casting via object makes the filter compare against the underlying column instead.
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.ToLower();
                query = query.Where(c =>
                    c.Name.ToLower().Contains(term) ||
                    (c.Domain != null && ((string)(object)c.Domain).Contains(term)));
            }

            if (!string.IsNullOrWhiteSpace(industry))
            {
                query = query.Where(c => c.Industry == industry);
            }

            if (status.HasValue)
            {
                query = query.Where(c => c.Status == status.Value);
            }

            if (minEnrichmentScore.HasValue)
            {
                query = query.Where(c => (int)(object)c.EnrichmentScore >= minEnrichmentScore.Value);
            }

            // Get total count
            var totalCount = await query.CountAsync(ct);

            // Apply pagination and project
            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CompanySummary(
                    c.Id.Value,
                    c.Name,
                    c.Domain != null ? c.Domain.Value : null,
                    c.Industry,
                    c.EnrichmentScore.Value,
                    c.Status.ToString()))
                .ToListAsync(ct);

            return new PagedResult<CompanySummary>(items, totalCount, page, pageSize);
        }

        public async Task<IReadOnlyList<CompanySummary>> GetStaleCompaniesAsync(
            int staleThresholdDays = 30,
            int limit = 100,
            CancellationToken ct = default)
        {
            var threshold = DateTime.UtcNow.AddDays(-staleThresholdDays);

            return await _context.Companies
                .AsNoTracking()
                .Where(c => c.Status == EnrichmentStatus.Enriched &&
                            c.LastRefreshedAt < threshold)
                .OrderBy(c => c.LastRefreshedAt)
                .Take(limit)
                .Select(c => new CompanySummary(
                    c.Id.Value,
                    c.Name,
                    c.Domain != null ? c.Domain.Value : null,
                    c.Industry,
                    c.EnrichmentScore.Value,
                    c.Status.ToString()))
                .ToListAsync(ct);
        }
    }
}
