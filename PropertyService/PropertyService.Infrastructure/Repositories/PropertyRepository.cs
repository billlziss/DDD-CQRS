using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.Models;
using PropertyService.Domain.ValueObjects;
using PropertyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace PropertyService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Property aggregate root.
/// </summary>
public class PropertyRepository : IPropertyRepository
{
    private readonly PropertyServiceDbContext _context;

    public PropertyRepository(PropertyServiceDbContext context)
    {
        _context = context;
    }

    public async Task<Property?> GetByIdAsync(PropertyId id, CancellationToken ct = default)
    {
        return await _context.Properties
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<Property?> GetByHashIdAsync(string hashId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(hashId))
            return null;

        return await _context.Properties
            .FirstOrDefaultAsync(x => x.HashId == hashId, ct);
    }

    public async Task<Property?> GetByGuidAsync(string guid, CancellationToken ct = default)
    {
        // Note: Property table doesn't have a GUID column directly
        // This might need to be implemented via a relationship or lookup table
        // For now, returning null - will need to check actual schema
        return await Task.FromResult<Property?>(null);
    }

    public async Task<Property?> GetByUrlSlugAsync(string urlSlug, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(urlSlug))
            return null;

        return await _context.Properties
            .FirstOrDefaultAsync(x => x.URLSlug == urlSlug, ct);
    }

    public async Task<IEnumerable<Property>> SearchAsync(
        int? configurationId = null,
        int? propertyStatusId = null,
        int? entityStatusId = null,
        bool? isFeatured = null,
        CancellationToken ct = default)
    {
        var query = _context.Properties.AsQueryable();

        if (configurationId.HasValue)
            query = query.Where(x => x.ConfigurationId == configurationId.Value);

        if (propertyStatusId.HasValue)
            query = query.Where(x => x.PropertyStatusId == propertyStatusId.Value);

        if (entityStatusId.HasValue)
            query = query.Where(x => x.EntityStatusId == entityStatusId.Value);

        if (isFeatured.HasValue)
            query = query.Where(x => x.FeaturedHome == (isFeatured.Value ? 1 : 0));

        return await query.ToListAsync(ct);
    }

    public async Task AddAsync(Property property, CancellationToken ct = default)
    {
        _context.Properties.Add(property);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Property property, CancellationToken ct = default)
    {
        _context.Properties.Update(property);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Property property, CancellationToken ct = default)
    {
        // Soft delete by setting EntityStatusId to deleted status (typically 3)
        property.UpdateStatus(3); // Assuming 3 is deleted status
        _context.Properties.Update(property);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<bool> ExistsByHashIdAsync(string hashId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(hashId))
            return false;

        return await _context.Properties
            .AnyAsync(x => x.HashId == hashId, ct);
    }

    public async Task<bool> ExistsByUrlSlugAsync(string urlSlug, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(urlSlug))
            return false;

        return await _context.Properties
            .AnyAsync(x => x.URLSlug == urlSlug, ct);
    }
    
    public async Task<IEnumerable<Property>> GetFeaturedListingsAsync(
        int? configurationId = null,
        int? userId = null,
        CancellationToken ct = default)
    {
        var query = _context.Properties
            .Where(x => x.FeaturedHome == 1 && x.EntityStatusId == 1); // Active and featured
        
        if (configurationId.HasValue)
            query = query.Where(x => x.ConfigurationId == configurationId.Value);
        
        // TODO: Add user-specific filtering if needed (e.g., privacy levels)
        
        return await query
            .OrderByDescending(x => x.FeaturedCloseDealOrder)
            .ThenBy(x => x.DisplayOrder)
            .ToListAsync(ct);
    }
    
    public async Task<int> GetTotalByFilterAsync(PropertySearchFilter filter, CancellationToken ct = default)
    {
        var (query, _) = BuildSearchQuery(filter);
        return await query.CountAsync(ct);
    }

    public async Task<(IEnumerable<PropertySearchResult> Results, int TotalCount)> AdvancedSearchAsync(
        PropertySearchFilter filter,
        CancellationToken ct = default)
    {
        var (query, addressesQuery) = BuildSearchQuery(filter);

        var totalCount = await query.CountAsync(ct);

        var descending = filter.SortOrder?.ToLower() == "desc";

        var orderedQuery = filter.SortColumn?.ToLower() switch
        {
            "name" => descending
                ? query.OrderByDescending(x => x.Property.Name)
                : query.OrderBy(x => x.Property.Name),
            "price" => descending
                ? query.OrderByDescending(x => x.Financial != null ? x.Financial.AskingPrice : 0)
                : query.OrderBy(x => x.Financial != null ? x.Financial.AskingPrice : 0),
            "date" => descending
                ? query.OrderByDescending(x => x.Property.CreatedAt)
                : query.OrderBy(x => x.Property.CreatedAt),
            "displayorder" => descending
                ? query.OrderByDescending(x => x.Property.DisplayOrder)
                : query.OrderBy(x => x.Property.DisplayOrder),
            _ => query.OrderByDescending(x => x.Property.CreatedAt)
        };

        // Id breaks ties so that pages never overlap
        var pagedResults = await orderedQuery
            .ThenBy(x => x.Property.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(x => new
            {
                x.Property,
                x.Financial,
                Address = addressesQuery
                    .Where(a => a.PropertyId == x.Property.Id)
                    .OrderBy(a => a.Id)
                    .FirstOrDefault()
            })
            .ToListAsync(ct);

        // Check favorites if user ID provided
        HashSet<int> favoritePropertyIds = new();
        if (filter.UserId.HasValue)
        {
            var propertyIds = pagedResults.Select(x => x.Property.Id.Value).ToList();
            favoritePropertyIds = (await _context.FavoriteProperties
                .Where(f => f.AdminId == filter.UserId.Value && f.Favorite && propertyIds.Contains(f.PropertyId))
                .Select(f => f.PropertyId)
                .ToListAsync(ct))
                .ToHashSet();
        }

        var now = DateTime.UtcNow;

        // Map to results
        var results = pagedResults.Select(x => new PropertySearchResult
        {
            Property = x.Property,
            Address = x.Address,
            FinancialDetails = x.Financial,
            DaysOnMarket = Math.Max(0, (int)(now - x.Property.CreatedAt).TotalDays),
            IsFavorite = filter.UserId.HasValue && favoritePropertyIds.Contains(x.Property.Id.Value)
        });

        return (results, totalCount);
    }

    /// <summary>
    /// Applies every filter. Also returns the addresses that match the location filters, so a result can show the one that matched.
    /// </summary>
    private (IQueryable<PropertyWithFinancials> Query, IQueryable<PropertyAddress> Addresses) BuildSearchQuery(PropertySearchFilter filter)
    {
        // Start with properties query
        var propertiesQuery = _context.Properties.AsQueryable();

        // Basic filters
        if (filter.ConfigurationId.HasValue)
            propertiesQuery = propertiesQuery.Where(x => x.ConfigurationId == filter.ConfigurationId.Value);

        if (filter.PropertyStatusId.HasValue)
            propertiesQuery = propertiesQuery.Where(x => x.PropertyStatusId == filter.PropertyStatusId.Value);

        if (filter.EntityStatusId.HasValue)
            propertiesQuery = propertiesQuery.Where(x => x.EntityStatusId == filter.EntityStatusId.Value);
        else
            propertiesQuery = propertiesQuery.Where(x => x.EntityStatusId == 1); // Default to active

        if (filter.IsFeatured.HasValue)
            propertiesQuery = propertiesQuery.Where(x => x.FeaturedHome == (filter.IsFeatured.Value ? 1 : 0));

        if (filter.AgentId.HasValue)
            propertiesQuery = propertiesQuery.Where(x => _context.PropertyAgents.Any(a =>
                a.PropertyId == x.Id && a.AgentId == filter.AgentId.Value && a.EntityStatusId == 1));

        // Keyword search on property name/title
        if (!string.IsNullOrWhiteSpace(filter.Keyword))
        {
            var keyword = filter.Keyword.ToLower();
            propertiesQuery = propertiesQuery.Where(x =>
                (x.Name != null && x.Name.ToLower().Contains(keyword)) ||
                (x.Title != null && x.Title.ToLower().Contains(keyword)));
        }

        if (filter.MinOccupancy.HasValue)
            propertiesQuery = propertiesQuery.Where(x => x.Occupancy >= filter.MinOccupancy.Value);

        if (filter.MaxOccupancy.HasValue)
            propertiesQuery = propertiesQuery.Where(x => x.Occupancy <= filter.MaxOccupancy.Value);

        // Location filters: a property matches when one of its addresses meets all of them
        var addressesQuery = _context.PropertyAddresses.Where(a => !a.IsDeleted);
        var hasLocationFilter = false;

        if (filter.States != null && filter.States.Any())
        {
            addressesQuery = addressesQuery.Where(a => filter.States.Contains(a.State!));
            hasLocationFilter = true;
        }

        if (filter.Cities != null && filter.Cities.Any())
        {
            addressesQuery = addressesQuery.Where(a => filter.Cities.Contains(a.City!));
            hasLocationFilter = true;
        }

        if (!string.IsNullOrWhiteSpace(filter.ZipCode))
        {
            addressesQuery = addressesQuery.Where(a => a.ZipCode == filter.ZipCode);
            hasLocationFilter = true;
        }

        if (filter.MinLatitude.HasValue && filter.MaxLatitude.HasValue)
        {
            addressesQuery = addressesQuery.Where(a =>
                a.Latitude >= filter.MinLatitude.Value && a.Latitude <= filter.MaxLatitude.Value);
            hasLocationFilter = true;
        }

        if (filter.MinLongitude.HasValue && filter.MaxLongitude.HasValue)
        {
            addressesQuery = addressesQuery.Where(a =>
                a.Longitude >= filter.MinLongitude.Value && a.Longitude <= filter.MaxLongitude.Value);
            hasLocationFilter = true;
        }

        if (hasLocationFilter)
            propertiesQuery = propertiesQuery.Where(p => addressesQuery.Any(a => a.PropertyId == p.Id));

        // Building filters: a property matches when one of its buildings meets all of them
        var buildingsQuery = _context.PropertyPhysicalDetails.AsQueryable();
        var hasBuildingFilter = false;

        if (filter.MinSqFeet.HasValue)
        {
            buildingsQuery = buildingsQuery.Where(b => b.SqFeet >= filter.MinSqFeet.Value);
            hasBuildingFilter = true;
        }

        // A size of 0 means it was never entered, so it doesn't count as small
        if (filter.MaxSqFeet.HasValue)
        {
            buildingsQuery = buildingsQuery.Where(b => b.SqFeet > 0 && b.SqFeet <= filter.MaxSqFeet.Value);
            hasBuildingFilter = true;
        }

        if (filter.MinAcres.HasValue)
        {
            buildingsQuery = buildingsQuery.Where(b => b.LotSize >= filter.MinAcres.Value);
            hasBuildingFilter = true;
        }

        if (filter.MaxAcres.HasValue)
        {
            buildingsQuery = buildingsQuery.Where(b => b.LotSize > 0 && b.LotSize <= filter.MaxAcres.Value);
            hasBuildingFilter = true;
        }

        if (filter.MinYearBuilt.HasValue)
        {
            buildingsQuery = buildingsQuery.Where(b => b.YearBuilt >= filter.MinYearBuilt.Value);
            hasBuildingFilter = true;
        }

        if (filter.MaxYearBuilt.HasValue)
        {
            buildingsQuery = buildingsQuery.Where(b => b.YearBuilt <= filter.MaxYearBuilt.Value);
            hasBuildingFilter = true;
        }

        if (hasBuildingFilter)
            propertiesQuery = propertiesQuery.Where(p => buildingsQuery.Any(b => b.PropertyId == p.Id));

        // Property type filters: one of the property's types meets both the type and the subtype filter
        var typesQuery = _context.PropertyAcquisitionCriteria.AsQueryable();
        var hasTypeFilter = false;

        if (filter.AcquisitionTypeIds != null && filter.AcquisitionTypeIds.Any())
        {
            typesQuery = typesQuery.Where(t => filter.AcquisitionTypeIds.Contains(t.AcquisitionCriteriaTypeId));
            hasTypeFilter = true;
        }

        if (filter.AcquisitionSubTypeIds != null && filter.AcquisitionSubTypeIds.Any())
        {
            typesQuery = typesQuery.Where(t =>
                t.AcquisitionCriteriaSubTypeId != null && filter.AcquisitionSubTypeIds.Contains(t.AcquisitionCriteriaSubTypeId.Value));
            hasTypeFilter = true;
        }

        if (hasTypeFilter)
            propertiesQuery = propertiesQuery.Where(p => typesQuery.Any(t => t.PropertyId == p.Id));

        // Days on market: full days since the listing was created
        if (filter.DayOnMarketFrom.HasValue)
        {
            var listedOnOrBefore = DaysAgo(filter.DayOnMarketFrom.Value);
            propertiesQuery = propertiesQuery.Where(x => x.CreatedAt <= listedOnOrBefore);
        }

        if (filter.DayOnMarketTo.HasValue)
        {
            var listedAfter = DaysAgo((long)filter.DayOnMarketTo.Value + 1);
            propertiesQuery = propertiesQuery.Where(x => x.CreatedAt > listedAfter);
        }

        // PropertyFinancialDetails has at most one row per property, so this join adds no duplicates
        var query = from p in propertiesQuery
                    join f in _context.PropertyFinancialDetails on p.Id equals f.PropertyId into financials
                    from financial in financials.DefaultIfEmpty()
                    select new PropertyWithFinancials { Property = p, Financial = financial };

        // Price filters
        if (filter.MinPrice.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.AskingPrice >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.AskingPrice <= filter.MaxPrice.Value);
        }

        if (filter.MinPricePSF.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.PricePSF >= filter.MinPricePSF.Value);
        }

        if (filter.MaxPricePSF.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.PricePSF <= filter.MaxPricePSF.Value);
        }

        // Cap rate filters
        if (filter.MinCapRate.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.Year1CapRate >= filter.MinCapRate.Value);
        }

        if (filter.MaxCapRate.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.Year1CapRate <= filter.MaxCapRate.Value);
        }

        // NOI filters
        if (filter.MinNOI.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.Year1NOI >= filter.MinNOI.Value);
        }

        if (filter.MaxNOI.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.Year1NOI <= filter.MaxNOI.Value);
        }

        // WALT filters
        if (filter.MinWalt.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.Walt >= filter.MinWalt.Value);
        }

        if (filter.MaxWalt.HasValue)
        {
            query = query.Where(x => x.Financial != null && x.Financial.Walt <= filter.MaxWalt.Value);
        }

        return (query, addressesQuery);
    }

    // The limits keep the date valid whatever number the caller sends
    private static DateTime DaysAgo(long days) => DateTime.UtcNow.AddDays(-Math.Clamp(days, -1, 100_000));

    private sealed class PropertyWithFinancials
    {
        public Property Property { get; init; } = null!;
        public PropertyFinancialDetails? Financial { get; init; }
    }

    public async Task<IEnumerable<Property>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        // EF cannot turn x.Id.Value into SQL, so compare whole IDs. PropertyId.From rejects values below 1.
        var idList = ids.Where(id => id > 0).Select(PropertyId.From).ToList();
        if (!idList.Any())
            return Enumerable.Empty<Property>();

        return await _context.Properties
            .Where(x => idList.Contains(x.Id))
            .ToListAsync(ct);
    }
}

