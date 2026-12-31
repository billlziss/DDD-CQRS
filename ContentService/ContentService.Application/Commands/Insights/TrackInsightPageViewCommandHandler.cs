using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using ZissCorp.Shared.Api;
using FluentValidation;

namespace ContentService.Application.Commands.Insights;

public class TrackInsightPageViewCommandHandler
{
    private readonly IValidator<TrackInsightPageViewCommand> _validator;
    private readonly IInsightPageTrackingRepository _trackingRepository;

    public TrackInsightPageViewCommandHandler(IValidator<TrackInsightPageViewCommand> validator, IInsightPageTrackingRepository trackingRepository)
    {
        _validator = validator;
        _trackingRepository = trackingRepository;
    }

    public virtual async Task<Result<bool>> HandleAsync(TrackInsightPageViewCommand request, CancellationToken ct)
    {
        await _validator.ValidateAndThrowAsync(request, ct);

        var deviceCode = ParseDevice(request.Device);

        var tracking = InsightPageTracking.Create(
            request.InsightId,
            request.UserId,
            request.UserIP,
            deviceCode != 0,
            request.ConfigurationId,
            request.HostedConfigurationId);

        await _trackingRepository.AddAsync(tracking, ct);

        return Result<bool>.Success(true);
    }

    private static int ParseDevice(string? device)
    {
        if (string.IsNullOrEmpty(device))
            return 5;
        return int.TryParse(device, out int result) ? result : 5;
    }
}
