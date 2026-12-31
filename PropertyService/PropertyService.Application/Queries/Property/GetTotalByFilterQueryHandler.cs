using ZissCorp.Shared.Api;
using ZissCorp.Shared.Application;
using PropertyService.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Handler for getting total count of properties matching filter criteria.
/// </summary>
public class GetTotalByFilterQueryHandler
{
    private readonly IPropertyRepository _propertyRepository;
    private readonly ILogger<GetTotalByFilterQueryHandler> _logger;

    public GetTotalByFilterQueryHandler(
        IPropertyRepository propertyRepository,
        ILogger<GetTotalByFilterQueryHandler> logger)
    {
        _propertyRepository = propertyRepository;
        _logger = logger;
    }

    public virtual async Task<Result<int>> HandleAsync(GetTotalByFilterQuery request, CancellationToken ct)
    {
        try
        {
            var count = await _propertyRepository.GetTotalByFilterAsync(request.ToFilter(), ct);

            return Result<int>.Success(count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting total count by filter");
            return Result<int>.Failure("Failed to get total count");
        }
    }
}

