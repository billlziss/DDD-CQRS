using ContentService.Domain.Interfaces;
using ZissCorp.Shared.Api;

namespace ContentService.Application.Queries.Insights;

public class GetInsightCategoriesQueryHandler
{
    private readonly IInsightRepository _insightRepository;

    public GetInsightCategoriesQueryHandler(IInsightRepository insightRepository)
    {
        _insightRepository = insightRepository;
    }

    public virtual async Task<Result<IEnumerable<string>>> HandleAsync(GetInsightCategoriesQuery request, CancellationToken ct)
    {
        var categories = await _insightRepository.GetCategoriesAsync(request.ConfigurationId, ct);
        return Result<IEnumerable<string>>.Success(categories);
    }
}
