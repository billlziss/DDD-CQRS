using ApiKeyService.Application.Models;
using MediatR;

namespace ApiKeyService.Application.Queries;

public record GetEndpointMappingsQuery() : IRequest<Result<List<EndpointMappingResponseModel>>>;

