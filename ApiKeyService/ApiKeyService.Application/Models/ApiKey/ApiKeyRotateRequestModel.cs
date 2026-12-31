namespace ApiKeyService.Application.Models.ApiKey;

public record ApiKeyRotateRequestModel(
    bool ImmediateRevoke = false
);
