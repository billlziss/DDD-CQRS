using ZissCorp.Shared.Api;
using DocumentService.Domain.Interfaces;
using FluentValidation;

namespace DocumentService.Application.Queries.Document;

/// <summary>
/// Query to get document download history.
/// </summary>
public class GetDocumentDownloadsQuery
{
    public int? PropertyId { get; set; }
    public int? UserId { get; set; }
    public string? DocumentType { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class GetDocumentDownloadsQueryValidator : AbstractValidator<GetDocumentDownloadsQuery>
{
    public GetDocumentDownloadsQueryValidator()
    {
        RuleFor(x => x.PropertyId).GreaterThan(0).WithMessage("PropertyId must be greater than 0");
        RuleFor(x => x.UserId).GreaterThan(0).WithMessage("UserId must be greater than 0");
        RuleFor(x => x.ToDate)
            .GreaterThanOrEqualTo(x => x.FromDate).When(x => x.FromDate.HasValue && x.ToDate.HasValue)
            .WithMessage("ToDate must not be before FromDate");
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithMessage("Page must be 1 or more");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("PageSize must be between 1 and 100");
    }
}

public class DocumentDownloadDto
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public int UserId { get; set; }
    public string? FilePath { get; set; }
    public List<int> FileIds { get; set; } = new();
    public string DocumentType { get; set; } = string.Empty;
    public string DeviceType { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public DateTime DownloadedAt { get; set; }
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasNextPage => Page < TotalPages;
    public bool HasPreviousPage => Page > 1;
}

public class GetDocumentDownloadsQueryHandler
{
    private readonly IValidator<GetDocumentDownloadsQuery> _validator;
    private readonly IDocumentDownloadRepository _downloadRepository;

    public GetDocumentDownloadsQueryHandler(IValidator<GetDocumentDownloadsQuery> validator, IDocumentDownloadRepository downloadRepository)
    {
        _validator = validator;
        _downloadRepository = downloadRepository;
    }

    public virtual async Task<Result<PagedResult<DocumentDownloadDto>>> HandleAsync(
        GetDocumentDownloadsQuery request,
        CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        var (downloads, totalCount) = await _downloadRepository.GetPagedAsync(
            request.PropertyId,
            request.UserId,
            request.DocumentType,
            request.FromDate,
            request.ToDate,
            request.Page,
            request.PageSize,
            ct);

        var items = downloads.Select(d => new DocumentDownloadDto
        {
            Id = d.Id.Value,
            PropertyId = d.PropertyId,
            UserId = d.UserId,
            FilePath = d.FilePath,
            FileIds = d.FileIds ?? new List<int>(),
            DocumentType = d.DocumentType.ToString(),
            DeviceType = d.DeviceType.ToString(),
            IpAddress = d.UserIpAddress,
            DownloadedAt = d.CreatedAt
        }).ToList();

        return Result<PagedResult<DocumentDownloadDto>>.Success(new PagedResult<DocumentDownloadDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        });
    }
}
