using ContentService.Application.Models;
using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using ZissCorp.Shared.Api;
using FluentValidation;

namespace ContentService.Application.Commands.Insights;

public class TrackInsightDocumentCommandHandler
{
    private readonly IValidator<TrackInsightDocumentCommand> _validator;
    private readonly IInsightRepository _insightRepository;
    private readonly IInsightDocumentTrackingRepository _trackingRepository;

    public TrackInsightDocumentCommandHandler(
        IValidator<TrackInsightDocumentCommand> validator,
        IInsightRepository insightRepository,
        IInsightDocumentTrackingRepository trackingRepository)
    {
        _validator = validator;
        _insightRepository = insightRepository;
        _trackingRepository = trackingRepository;
    }

    public virtual async Task<Result<InsightDocumentModel?>> HandleAsync(TrackInsightDocumentCommand request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        var insight = await _insightRepository.GetByIdAsync(request.InsightId, ct);

        if (insight == null)
        {
            return Result<InsightDocumentModel?>.Failure("Insight not found");
        }

        var tracking = InsightDocumentTracking.Create(
            request.InsightId,
            request.UserId,
            request.UserIP,
            request.ConfigurationId,
            insight.ConfigurationId);

        await _trackingRepository.AddAsync(tracking, ct);

        var document = insight.Images?.FirstOrDefault(i => i.ImageMode == 4 && i.IsUploaded && !i.IsDelete);

        if (document != null)
        {
            return Result<InsightDocumentModel?>.Success(new InsightDocumentModel
            {
                InsightId = document.InsightId,
                Filename = document.Filename,
                FilePath = document.FilePath,
                PageCount = document.PageCount
            });
        }

        return Result<InsightDocumentModel?>.Success(null);
    }
}
