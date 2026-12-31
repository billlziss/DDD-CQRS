namespace ApiKeyService.Application.Models.EndpointMapping;

public record CreateEndpointMappingRequestModel(
    string HttpMethod,
    string Route,
    List<string> RequiredScopes
);

public record UpdateEndpointMappingRequestModel(
    List<string> RequiredScopes
);
