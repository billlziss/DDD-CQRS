# Class diagrams:  ApiKeyService

Made from the C# code on main.

## API keys

CQRS.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class ApiKeysController {
        <<Controller>>
    }
    class CreateApiKeyCommandHandler {
        <<Command handler>>
        -IValidator~CreateApiKeyCommand~ validator
        +HandleAsync(CreateApiKeyCommand) ApiKeyCreatedResult
    }
    class GetApiKeysByUserIdQueryHandler {
        <<Query handler>>
        +HandleAsync(GetApiKeysByUserIdQuery) ApiKeyMetadataResponseModel[]
    }
    class GetApiKeyByIdQueryHandler {
        <<Query handler>>
        +HandleAsync(GetApiKeyByIdQuery) ApiKeyMetadataResponseModel
    }
    class RevokeApiKeyCommandHandler {
        <<Command handler>>
        +HandleAsync(RevokeApiKeyCommand) Unit
    }
    class RotateApiKeyCommandHandler {
        <<Command handler>>
        +HandleAsync(RotateApiKeyCommand) ApiKeyCreatedResult
    }
    class DeleteApiKeyCommandHandler {
        <<Command handler>>
        +HandleAsync(DeleteApiKeyCommand) Unit
    }
    class ValidateApiKeyQueryHandler {
        <<Query handler>>
        -IValidator~ValidateApiKeyQuery~ validator
        +HandleAsync(ValidateApiKeyQuery) ApiKeyValidationResponseModel
    }
    class ValidateRequestQueryHandler {
        <<Query handler>>
        -IValidator~ValidateRequestQuery~ validator
        +HandleAsync(ValidateRequestQuery) AuthValidationResponseModel
    }
    class IUserContextService {
        <<interface>>
        +GetUserId() int
        +GetUserName() string
        +IsAuthenticated() bool
    }
    class IApiKeyRepository {
        <<interface>>
        +GetByIdAsync(ApiKeyId) ApiKey
        +GetByKeyHashAsync(string) ApiKey
        +GetByUserIdAsync(UserId) ApiKey[]
        +InsertAsync(ApiKey) ApiKey
        +UpdateAsync(ApiKey) void
        +DeleteAsync(ApiKey) void
        +BulkUpdateLastUsedAsync(Dictionary) void
    }
    class IApiKeyHashingService {
        <<interface>>
        +GetOrComputeHashAsync(string) string
        +GenerateSecureKey() string
    }
    class IScopeValidationService {
        <<interface>>
        +ValidateScopesAsync(string[]) string[]
        +HasRequiredScopesAsync(string[], string[]) bool
    }
    class ISaveChanges {
        <<interface>>
        +SaveChangesAsync() int
    }
    class IApiKeyAuthorizationService {
        <<interface>>
        +AuthorizeAccessAsync(int, int, string) ApiKey
    }
    class IApiKeyValidationCache {
        <<interface>>
        +TryGetValidationResult(string, outApiKeyValidationResult) bool
        +SetValidationResult(string, int, ApiKeyValidationResult) void
        +InvalidateByApiKeyId(int) void
        +Remove(string) void
    }
    class IApiKeyValidationService {
        <<interface>>
        +ValidateAsync(string) ApiKeyValidationResult
    }
    class IEndpointScopeMappingRepository {
        <<interface>>
        +GetByIdAsync(EndpointMappingId) EndpointScopeMapping
        +GetByRouteAsync(string, string) EndpointScopeMapping
        +GetAllAsync() EndpointScopeMapping[]
        +GetActiveAsync() EndpointScopeMapping[]
        +InsertAsync(EndpointScopeMapping) EndpointScopeMapping
        +UpdateAsync(EndpointScopeMapping) void
        +DeleteAsync(EndpointScopeMapping) void
    }
    class UserContextService {
        <<Service>>
    }
    class ApiKeyRepository {
        <<Repository>>
    }
    class ApiKeyHashingService {
        <<Service>>
    }
    class ScopeValidationService {
        <<Service>>
    }
    class ApiKeyServiceDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    class ApiKeyAuthorizationService {
        <<Service>>
    }
    class ApiKeyValidationCache {
        <<Service>>
    }
    class ApiKeyValidationService {
        <<Service>>
    }
    class CachedEndpointScopeMappingRepository {
        <<Repository>>
    }
    class EndpointScopeMappingRepository {
        <<Repository>>
    }
    class ICacheService {
        <<cache>>
    }
    class IScopeDefinitionRepository {
        <<interface>>
        +GetByIdAsync(ScopeDefinitionId) ScopeDefinition
        +GetByScopeStringAsync(string) ScopeDefinition
        +GetAllAsync() ScopeDefinition[]
        +GetActiveAsync() ScopeDefinition[]
        +ExistsAsync(string) bool
        +InsertAsync(ScopeDefinition) ScopeDefinition
        +UpdateAsync(ScopeDefinition) void
        +DeleteAsync(ScopeDefinition) void
    }
    class IApiKeyUsageTracker {
        <<interface>>
        +QueueLastUsedUpdate(int) void
    }
    class ScopeDefinitionRepository {
        <<Repository>>
    }
    class ApiKeyUsageTracker {
        <<Service>>
    }
    ApiKeysController --> CreateApiKeyCommandHandler
    ApiKeysController --> GetApiKeysByUserIdQueryHandler
    ApiKeysController --> GetApiKeyByIdQueryHandler
    ApiKeysController --> RevokeApiKeyCommandHandler
    ApiKeysController --> RotateApiKeyCommandHandler
    ApiKeysController --> DeleteApiKeyCommandHandler
    ApiKeysController --> ValidateApiKeyQueryHandler
    ApiKeysController --> ValidateRequestQueryHandler
    ApiKeysController --> IUserContextService
    CreateApiKeyCommandHandler --> IApiKeyRepository
    CreateApiKeyCommandHandler --> IApiKeyHashingService
    CreateApiKeyCommandHandler --> IScopeValidationService
    CreateApiKeyCommandHandler --> ISaveChanges
    GetApiKeysByUserIdQueryHandler --> IApiKeyRepository
    GetApiKeyByIdQueryHandler --> IApiKeyAuthorizationService
    RevokeApiKeyCommandHandler --> IApiKeyAuthorizationService
    RevokeApiKeyCommandHandler --> IApiKeyRepository
    RevokeApiKeyCommandHandler --> ISaveChanges
    RevokeApiKeyCommandHandler --> IApiKeyValidationCache
    RotateApiKeyCommandHandler --> IApiKeyAuthorizationService
    RotateApiKeyCommandHandler --> IApiKeyRepository
    RotateApiKeyCommandHandler --> IApiKeyHashingService
    RotateApiKeyCommandHandler --> ISaveChanges
    RotateApiKeyCommandHandler --> IApiKeyValidationCache
    DeleteApiKeyCommandHandler --> IApiKeyAuthorizationService
    DeleteApiKeyCommandHandler --> IApiKeyRepository
    DeleteApiKeyCommandHandler --> ISaveChanges
    DeleteApiKeyCommandHandler --> IApiKeyValidationCache
    ValidateApiKeyQueryHandler --> IApiKeyValidationService
    ValidateRequestQueryHandler --> IApiKeyValidationService
    ValidateRequestQueryHandler --> IEndpointScopeMappingRepository
    ValidateRequestQueryHandler --> IScopeValidationService
    IUserContextService <|.. UserContextService
    IApiKeyRepository <|.. ApiKeyRepository
    IApiKeyHashingService <|.. ApiKeyHashingService
    IScopeValidationService <|.. ScopeValidationService
    ISaveChanges <|.. ApiKeyServiceDbContext
    IApiKeyAuthorizationService <|.. ApiKeyAuthorizationService
    IApiKeyValidationCache <|.. ApiKeyValidationCache
    IApiKeyValidationService <|.. ApiKeyValidationService
    IEndpointScopeMappingRepository <|.. CachedEndpointScopeMappingRepository
    IEndpointScopeMappingRepository <|.. EndpointScopeMappingRepository
    ApiKeyRepository --> ApiKeyServiceDbContext
    ApiKeyHashingService --> ICacheService
    ScopeValidationService --> IScopeDefinitionRepository
    ApiKeyAuthorizationService --> IApiKeyRepository
    ApiKeyValidationCache --> ICacheService
    ApiKeyValidationService --> IApiKeyRepository
    ApiKeyValidationService --> IApiKeyHashingService
    ApiKeyValidationService --> IApiKeyValidationCache
    ApiKeyValidationService --> IApiKeyUsageTracker
    CachedEndpointScopeMappingRepository --> IEndpointScopeMappingRepository
    CachedEndpointScopeMappingRepository --> ICacheService
    EndpointScopeMappingRepository --> ApiKeyServiceDbContext
    IScopeDefinitionRepository <|.. ScopeDefinitionRepository
    IApiKeyUsageTracker <|.. ApiKeyUsageTracker
    ScopeDefinitionRepository --> ApiKeyServiceDbContext
    style ApiKeysController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style CreateApiKeyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style GetApiKeysByUserIdQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetApiKeyByIdQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style RevokeApiKeyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RotateApiKeyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style DeleteApiKeyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ValidateApiKeyQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style ValidateRequestQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style IUserContextService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IApiKeyRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IApiKeyHashingService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IScopeValidationService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ISaveChanges fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IApiKeyAuthorizationService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IApiKeyValidationCache fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IApiKeyValidationService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IEndpointScopeMappingRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style UserContextService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ApiKeyRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ApiKeyHashingService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ScopeValidationService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ApiKeyServiceDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
    style ApiKeyAuthorizationService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ApiKeyValidationCache fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ApiKeyValidationService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style CachedEndpointScopeMappingRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style EndpointScopeMappingRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ICacheService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IScopeDefinitionRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IApiKeyUsageTracker fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ScopeDefinitionRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ApiKeyUsageTracker fill:#e3f1e4,stroke:#3c8743,color:#12330f
```

## Scopes

CQRS.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class ScopesController {
        <<Controller>>
    }
    class CreateScopeDefinitionCommandHandler {
        <<Command handler>>
        +HandleAsync(CreateScopeDefinitionCommand) int
    }
    class GetScopesQueryHandler {
        <<Query handler>>
        +HandleAsync(GetScopesQuery) ScopeDefinitionResponseModel[]
    }
    class ScopeActionsController {
        <<Controller>>
    }
    class CreateScopeActionCommandHandler {
        <<Command handler>>
        +HandleAsync(CreateScopeActionCommand) int
    }
    class GetScopeActionsQueryHandler {
        <<Query handler>>
        +HandleAsync(GetScopeActionsQuery) ScopeActionResponseModel[]
    }
    class GetScopeActionByIdQueryHandler {
        <<Query handler>>
        +HandleAsync(GetScopeActionByIdQuery) ScopeActionResponseModel
    }
    class UpdateScopeActionCommandHandler {
        <<Command handler>>
        +HandleAsync(UpdateScopeActionCommand) Unit
    }
    class ScopeResourcesController {
        <<Controller>>
    }
    class CreateScopeResourceCommandHandler {
        <<Command handler>>
        +HandleAsync(CreateScopeResourceCommand) int
    }
    class GetScopeResourcesQueryHandler {
        <<Query handler>>
        +HandleAsync(GetScopeResourcesQuery) ScopeResourceResponseModel[]
    }
    class GetScopeResourceByIdQueryHandler {
        <<Query handler>>
        +HandleAsync(GetScopeResourceByIdQuery) ScopeResourceResponseModel
    }
    class UpdateScopeResourceCommandHandler {
        <<Command handler>>
        +HandleAsync(UpdateScopeResourceCommand) Unit
    }
    class IScopeDefinitionRepository {
        <<interface>>
        +GetByIdAsync(ScopeDefinitionId) ScopeDefinition
        +GetByScopeStringAsync(string) ScopeDefinition
        +GetAllAsync() ScopeDefinition[]
        +GetActiveAsync() ScopeDefinition[]
        +ExistsAsync(string) bool
        +InsertAsync(ScopeDefinition) ScopeDefinition
        +UpdateAsync(ScopeDefinition) void
        +DeleteAsync(ScopeDefinition) void
    }
    class IScopeActionRepository {
        <<interface>>
        +GetByIdAsync(ScopeActionId) ScopeAction
        +GetByCodeAsync(string) ScopeAction
        +GetAllAsync() ScopeAction[]
        +GetActiveAsync() ScopeAction[]
        +ExistsAsync(string) bool
        +InsertAsync(ScopeAction) ScopeAction
        +UpdateAsync(ScopeAction) void
        +DeleteAsync(ScopeAction) void
    }
    class IScopeResourceRepository {
        <<interface>>
        +GetByIdAsync(ScopeResourceId) ScopeResource
        +GetByCodeAsync(string) ScopeResource
        +GetAllAsync() ScopeResource[]
        +GetActiveAsync() ScopeResource[]
        +ExistsAsync(string) bool
        +InsertAsync(ScopeResource) ScopeResource
        +UpdateAsync(ScopeResource) void
        +DeleteAsync(ScopeResource) void
    }
    class ISaveChanges {
        <<interface>>
        +SaveChangesAsync() int
    }
    class ScopeDefinitionRepository {
        <<Repository>>
    }
    class ScopeActionRepository {
        <<Repository>>
    }
    class ScopeResourceRepository {
        <<Repository>>
    }
    class ApiKeyServiceDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    ScopesController --> CreateScopeDefinitionCommandHandler
    ScopesController --> GetScopesQueryHandler
    ScopeActionsController --> CreateScopeActionCommandHandler
    ScopeActionsController --> GetScopeActionsQueryHandler
    ScopeActionsController --> GetScopeActionByIdQueryHandler
    ScopeActionsController --> UpdateScopeActionCommandHandler
    ScopeResourcesController --> CreateScopeResourceCommandHandler
    ScopeResourcesController --> GetScopeResourcesQueryHandler
    ScopeResourcesController --> GetScopeResourceByIdQueryHandler
    ScopeResourcesController --> UpdateScopeResourceCommandHandler
    CreateScopeDefinitionCommandHandler --> IScopeDefinitionRepository
    CreateScopeDefinitionCommandHandler --> IScopeActionRepository
    CreateScopeDefinitionCommandHandler --> IScopeResourceRepository
    CreateScopeDefinitionCommandHandler --> ISaveChanges
    GetScopesQueryHandler --> IScopeDefinitionRepository
    CreateScopeActionCommandHandler --> IScopeActionRepository
    CreateScopeActionCommandHandler --> ISaveChanges
    GetScopeActionsQueryHandler --> IScopeActionRepository
    GetScopeActionByIdQueryHandler --> IScopeActionRepository
    UpdateScopeActionCommandHandler --> IScopeActionRepository
    UpdateScopeActionCommandHandler --> ISaveChanges
    CreateScopeResourceCommandHandler --> IScopeResourceRepository
    CreateScopeResourceCommandHandler --> ISaveChanges
    GetScopeResourcesQueryHandler --> IScopeResourceRepository
    GetScopeResourceByIdQueryHandler --> IScopeResourceRepository
    UpdateScopeResourceCommandHandler --> IScopeResourceRepository
    UpdateScopeResourceCommandHandler --> ISaveChanges
    IScopeDefinitionRepository <|.. ScopeDefinitionRepository
    IScopeActionRepository <|.. ScopeActionRepository
    IScopeResourceRepository <|.. ScopeResourceRepository
    ISaveChanges <|.. ApiKeyServiceDbContext
    ScopeDefinitionRepository --> ApiKeyServiceDbContext
    ScopeActionRepository --> ApiKeyServiceDbContext
    ScopeResourceRepository --> ApiKeyServiceDbContext
    style ScopesController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style CreateScopeDefinitionCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style GetScopesQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style ScopeActionsController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style CreateScopeActionCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style GetScopeActionsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetScopeActionByIdQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style UpdateScopeActionCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style ScopeResourcesController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style CreateScopeResourceCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style GetScopeResourcesQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetScopeResourceByIdQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style UpdateScopeResourceCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style IScopeDefinitionRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IScopeActionRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IScopeResourceRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ISaveChanges fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ScopeDefinitionRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ScopeActionRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ScopeResourceRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ApiKeyServiceDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
```

## Endpoint mappings

CQRS.  Orange = command side, blue = query side, pink = query handler that also writes, grey = API, green = infrastructure, white = interface.

```mermaid
classDiagram
    direction LR
    class EndpointMappingsController {
        <<Controller>>
    }
    class CreateEndpointMappingCommandHandler {
        <<Command handler>>
        +HandleAsync(CreateEndpointMappingCommand) int
    }
    class UpdateEndpointMappingCommandHandler {
        <<Command handler>>
        +HandleAsync(UpdateEndpointMappingCommand) Unit
    }
    class DeleteEndpointMappingCommandHandler {
        <<Command handler>>
        +HandleAsync(DeleteEndpointMappingCommand) Unit
    }
    class GetEndpointMappingsQueryHandler {
        <<Query handler>>
        +HandleAsync(GetEndpointMappingsQuery) EndpointMappingResponseModel[]
    }
    class IEndpointScopeMappingRepository {
        <<interface>>
        +GetByIdAsync(EndpointMappingId) EndpointScopeMapping
        +GetByRouteAsync(string, string) EndpointScopeMapping
        +GetAllAsync() EndpointScopeMapping[]
        +GetActiveAsync() EndpointScopeMapping[]
        +InsertAsync(EndpointScopeMapping) EndpointScopeMapping
        +UpdateAsync(EndpointScopeMapping) void
        +DeleteAsync(EndpointScopeMapping) void
    }
    class IScopeValidationService {
        <<interface>>
        +ValidateScopesAsync(string[]) string[]
        +HasRequiredScopesAsync(string[], string[]) bool
    }
    class ISaveChanges {
        <<interface>>
        +SaveChangesAsync() int
    }
    class CachedEndpointScopeMappingRepository {
        <<Repository>>
    }
    class EndpointScopeMappingRepository {
        <<Repository>>
    }
    class ScopeValidationService {
        <<Service>>
    }
    class ApiKeyServiceDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    class ICacheService {
        <<cache>>
    }
    class IScopeDefinitionRepository {
        <<interface>>
        +GetByIdAsync(ScopeDefinitionId) ScopeDefinition
        +GetByScopeStringAsync(string) ScopeDefinition
        +GetAllAsync() ScopeDefinition[]
        +GetActiveAsync() ScopeDefinition[]
        +ExistsAsync(string) bool
        +InsertAsync(ScopeDefinition) ScopeDefinition
        +UpdateAsync(ScopeDefinition) void
        +DeleteAsync(ScopeDefinition) void
    }
    class ScopeDefinitionRepository {
        <<Repository>>
    }
    EndpointMappingsController --> CreateEndpointMappingCommandHandler
    EndpointMappingsController --> UpdateEndpointMappingCommandHandler
    EndpointMappingsController --> DeleteEndpointMappingCommandHandler
    EndpointMappingsController --> GetEndpointMappingsQueryHandler
    CreateEndpointMappingCommandHandler --> IEndpointScopeMappingRepository
    CreateEndpointMappingCommandHandler --> IScopeValidationService
    CreateEndpointMappingCommandHandler --> ISaveChanges
    UpdateEndpointMappingCommandHandler --> IEndpointScopeMappingRepository
    UpdateEndpointMappingCommandHandler --> IScopeValidationService
    UpdateEndpointMappingCommandHandler --> ISaveChanges
    DeleteEndpointMappingCommandHandler --> IEndpointScopeMappingRepository
    DeleteEndpointMappingCommandHandler --> ISaveChanges
    GetEndpointMappingsQueryHandler --> IEndpointScopeMappingRepository
    IEndpointScopeMappingRepository <|.. CachedEndpointScopeMappingRepository
    IEndpointScopeMappingRepository <|.. EndpointScopeMappingRepository
    IScopeValidationService <|.. ScopeValidationService
    ISaveChanges <|.. ApiKeyServiceDbContext
    CachedEndpointScopeMappingRepository --> IEndpointScopeMappingRepository
    CachedEndpointScopeMappingRepository --> ICacheService
    EndpointScopeMappingRepository --> ApiKeyServiceDbContext
    ScopeValidationService --> IScopeDefinitionRepository
    IScopeDefinitionRepository <|.. ScopeDefinitionRepository
    ScopeDefinitionRepository --> ApiKeyServiceDbContext
    style EndpointMappingsController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style CreateEndpointMappingCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style UpdateEndpointMappingCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style DeleteEndpointMappingCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style GetEndpointMappingsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style IEndpointScopeMappingRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IScopeValidationService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ISaveChanges fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style CachedEndpointScopeMappingRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style EndpointScopeMappingRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ScopeValidationService fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style ApiKeyServiceDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
    style ICacheService fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style IScopeDefinitionRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style ScopeDefinitionRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
```

## All commands

12 commands and the handler of each.

```mermaid
classDiagram
    direction LR
    class CreateApiKeyCommand {
        <<Command>>
        +int UserId
        +string CreatedBy
        +ApiKeyCreateRequestModel Request
    }
    class CreateApiKeyCommandHandler {
        <<Command handler>>
        +HandleAsync(CreateApiKeyCommand) ApiKeyCreatedResult
    }
    class CreateEndpointMappingCommand {
        <<Command>>
        +string HttpMethod
        +string Route
        +string[] RequiredScopes
    }
    class CreateEndpointMappingCommandHandler {
        <<Command handler>>
        +HandleAsync(CreateEndpointMappingCommand) int
    }
    class CreateScopeActionCommand {
        <<Command>>
        +string Code
        +string Name
        +string Description
        +int DisplayOrder
    }
    class CreateScopeActionCommandHandler {
        <<Command handler>>
        +HandleAsync(CreateScopeActionCommand) int
    }
    class CreateScopeDefinitionCommand {
        <<Command>>
        +int ActionId
        +int ResourceId
        +string Description
    }
    class CreateScopeDefinitionCommandHandler {
        <<Command handler>>
        +HandleAsync(CreateScopeDefinitionCommand) int
    }
    class CreateScopeResourceCommand {
        <<Command>>
        +string Code
        +string Name
        +string Description
        +int DisplayOrder
    }
    class CreateScopeResourceCommandHandler {
        <<Command handler>>
        +HandleAsync(CreateScopeResourceCommand) int
    }
    class DeleteApiKeyCommand {
        <<Command>>
        +int ApiKeyId
        +int UserId
    }
    class DeleteApiKeyCommandHandler {
        <<Command handler>>
        +HandleAsync(DeleteApiKeyCommand) Unit
    }
    class DeleteEndpointMappingCommand {
        <<Command>>
        +int MappingId
    }
    class DeleteEndpointMappingCommandHandler {
        <<Command handler>>
        +HandleAsync(DeleteEndpointMappingCommand) Unit
    }
    class RevokeApiKeyCommand {
        <<Command>>
        +int ApiKeyId
        +int UserId
        +string RevokedBy
    }
    class RevokeApiKeyCommandHandler {
        <<Command handler>>
        +HandleAsync(RevokeApiKeyCommand) Unit
    }
    class RotateApiKeyCommand {
        <<Command>>
        +int ApiKeyId
        +int UserId
        +string RotatedBy
        +bool ImmediateRevoke
    }
    class RotateApiKeyCommandHandler {
        <<Command handler>>
        +HandleAsync(RotateApiKeyCommand) ApiKeyCreatedResult
    }
    class UpdateEndpointMappingCommand {
        <<Command>>
        +int MappingId
        +string[] RequiredScopes
    }
    class UpdateEndpointMappingCommandHandler {
        <<Command handler>>
        +HandleAsync(UpdateEndpointMappingCommand) Unit
    }
    class UpdateScopeActionCommand {
        <<Command>>
        +int Id
        +string Name
        +string Description
        +int DisplayOrder
    }
    class UpdateScopeActionCommandHandler {
        <<Command handler>>
        +HandleAsync(UpdateScopeActionCommand) Unit
    }
    class UpdateScopeResourceCommand {
        <<Command>>
        +int Id
        +string Name
        +string Description
        +int DisplayOrder
    }
    class UpdateScopeResourceCommandHandler {
        <<Command handler>>
        +HandleAsync(UpdateScopeResourceCommand) Unit
    }
    CreateApiKeyCommand ..> CreateApiKeyCommandHandler : handled by
    CreateEndpointMappingCommand ..> CreateEndpointMappingCommandHandler : handled by
    CreateScopeActionCommand ..> CreateScopeActionCommandHandler : handled by
    CreateScopeDefinitionCommand ..> CreateScopeDefinitionCommandHandler : handled by
    CreateScopeResourceCommand ..> CreateScopeResourceCommandHandler : handled by
    DeleteApiKeyCommand ..> DeleteApiKeyCommandHandler : handled by
    DeleteEndpointMappingCommand ..> DeleteEndpointMappingCommandHandler : handled by
    RevokeApiKeyCommand ..> RevokeApiKeyCommandHandler : handled by
    RotateApiKeyCommand ..> RotateApiKeyCommandHandler : handled by
    UpdateEndpointMappingCommand ..> UpdateEndpointMappingCommandHandler : handled by
    UpdateScopeActionCommand ..> UpdateScopeActionCommandHandler : handled by
    UpdateScopeResourceCommand ..> UpdateScopeResourceCommandHandler : handled by
    style CreateApiKeyCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CreateApiKeyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CreateEndpointMappingCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CreateEndpointMappingCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CreateScopeActionCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CreateScopeActionCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CreateScopeDefinitionCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CreateScopeDefinitionCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CreateScopeResourceCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style CreateScopeResourceCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style DeleteApiKeyCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style DeleteApiKeyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style DeleteEndpointMappingCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style DeleteEndpointMappingCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RevokeApiKeyCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RevokeApiKeyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RotateApiKeyCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style RotateApiKeyCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style UpdateEndpointMappingCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style UpdateEndpointMappingCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style UpdateScopeActionCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style UpdateScopeActionCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
    style UpdateScopeResourceCommand fill:#fde3cf,stroke:#c2570c,color:#431c04
    style UpdateScopeResourceCommandHandler fill:#fde3cf,stroke:#c2570c,color:#431c04
```

## All queries

10 queries and the handler of each.

```mermaid
classDiagram
    direction LR
    class GetApiKeyByIdQuery {
        <<Query>>
        +int ApiKeyId
        +int UserId
    }
    class GetApiKeyByIdQueryHandler {
        <<Query handler>>
        +HandleAsync(GetApiKeyByIdQuery) ApiKeyMetadataResponseModel
    }
    class GetApiKeysByUserIdQuery {
        <<Query>>
        +int UserId
    }
    class GetApiKeysByUserIdQueryHandler {
        <<Query handler>>
        +HandleAsync(GetApiKeysByUserIdQuery) ApiKeyMetadataResponseModel[]
    }
    class GetEndpointMappingsQuery {
        <<Query>>
    }
    class GetEndpointMappingsQueryHandler {
        <<Query handler>>
        +HandleAsync(GetEndpointMappingsQuery) EndpointMappingResponseModel[]
    }
    class GetScopeActionByIdQuery {
        <<Query>>
        +int Id
    }
    class GetScopeActionByIdQueryHandler {
        <<Query handler>>
        +HandleAsync(GetScopeActionByIdQuery) ScopeActionResponseModel
    }
    class GetScopeActionsQuery {
        <<Query>>
        +bool ActiveOnly
    }
    class GetScopeActionsQueryHandler {
        <<Query handler>>
        +HandleAsync(GetScopeActionsQuery) ScopeActionResponseModel[]
    }
    class GetScopeResourceByIdQuery {
        <<Query>>
        +int Id
    }
    class GetScopeResourceByIdQueryHandler {
        <<Query handler>>
        +HandleAsync(GetScopeResourceByIdQuery) ScopeResourceResponseModel
    }
    class GetScopeResourcesQuery {
        <<Query>>
        +bool ActiveOnly
    }
    class GetScopeResourcesQueryHandler {
        <<Query handler>>
        +HandleAsync(GetScopeResourcesQuery) ScopeResourceResponseModel[]
    }
    class GetScopesQuery {
        <<Query>>
    }
    class GetScopesQueryHandler {
        <<Query handler>>
        +HandleAsync(GetScopesQuery) ScopeDefinitionResponseModel[]
    }
    class ValidateApiKeyQuery {
        <<Query>>
        +string PlaintextKey
    }
    class ValidateApiKeyQueryHandler {
        <<Query handler>>
        +HandleAsync(ValidateApiKeyQuery) ApiKeyValidationResponseModel
    }
    class ValidateRequestQuery {
        <<Query>>
        +string ApiKey
        +string HttpMethod
        +string Route
    }
    class ValidateRequestQueryHandler {
        <<Query handler>>
        +HandleAsync(ValidateRequestQuery) AuthValidationResponseModel
    }
    GetApiKeyByIdQuery ..> GetApiKeyByIdQueryHandler : handled by
    GetApiKeysByUserIdQuery ..> GetApiKeysByUserIdQueryHandler : handled by
    GetEndpointMappingsQuery ..> GetEndpointMappingsQueryHandler : handled by
    GetScopeActionByIdQuery ..> GetScopeActionByIdQueryHandler : handled by
    GetScopeActionsQuery ..> GetScopeActionsQueryHandler : handled by
    GetScopeResourceByIdQuery ..> GetScopeResourceByIdQueryHandler : handled by
    GetScopeResourcesQuery ..> GetScopeResourcesQueryHandler : handled by
    GetScopesQuery ..> GetScopesQueryHandler : handled by
    ValidateApiKeyQuery ..> ValidateApiKeyQueryHandler : handled by
    ValidateRequestQuery ..> ValidateRequestQueryHandler : handled by
    style GetApiKeyByIdQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetApiKeyByIdQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetApiKeysByUserIdQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetApiKeysByUserIdQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetEndpointMappingsQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetEndpointMappingsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetScopeActionByIdQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetScopeActionByIdQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetScopeActionsQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetScopeActionsQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetScopeResourceByIdQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetScopeResourceByIdQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetScopeResourcesQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetScopeResourcesQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetScopesQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style GetScopesQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style ValidateApiKeyQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style ValidateApiKeyQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style ValidateRequestQuery fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
    style ValidateRequestQueryHandler fill:#d6e8fb,stroke:#1d6fb8,color:#0b2a47
```

## Domain model

Dotted lines with an ID are links by ID only, not object references.  Violet = domain, grey = value object or enumeration, yellow = domain event, blue = read model.  The only service where handlers react to domain events:  they clear the validation cache.

```mermaid
classDiagram
    direction TB
    class EndpointScopeMapping {
        <<Aggregate root>>
        +HttpMethodType HttpMethod
        +Route Route
        +Scope[] RequiredScopes
        +bool IsActive
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +Create(HttpMethodType, Route, Scope[]) EndpointScopeMapping$
        +UpdateRequiredScopes(Scope[]) void
        +Deactivate() void
        +Activate() void
    }
    class ScopeDefinition {
        <<Aggregate root>>
        +ScopeActionId ActionId
        +ScopeResourceId ResourceId
        +string ScopeString
        +string Description
        +bool IsWildcard
        +bool IsActive
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +UserId CreatedBy
        +UserId UpdatedBy
        +Create(...) ScopeDefinition$
        +UpdateDescription(string, UserId) void
        +Deactivate(UserId) void
        +Activate(UserId) void
    }
    class ScopeAction {
        <<Aggregate root>>
        +string Code
        +string Name
        +string Description
        +int DisplayOrder
        +bool IsActive
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +Create(...) ScopeAction$
        +Update(string, string, int) void
        +Deactivate() void
        +Activate() void
    }
    class ScopeResource {
        <<Aggregate root>>
        +string Code
        +string Name
        +string Description
        +int DisplayOrder
        +bool IsActive
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +Create(...) ScopeResource$
        +Update(string, string, int) void
        +Deactivate() void
        +Activate() void
    }
    class ApiKey {
        <<Aggregate root>>
        +UserId UserId
        +string Label
        +string KeyHash
        +Scope[] Scopes
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +DateTime ExpiresAt
        +DateTime LastUsedAt
        +DateTime RevokedAt
        +string CreatedBy
        +string RevokedBy
        +bool IsRevoked
        +bool IsExpired
        +bool IsActive
        +Create(...) ApiKey$
        +Revoke(string) void
        +UpdateLastUsed(DateTime) void
        +CreateFromRotation(ApiKey, string, string) ApiKey$
    }
    class ScopeResourceId {
        <<Value object>>
        +From(int) ScopeResourceId$
        +Create() ScopeResourceId$
    }
    class ScopeDefinitionId {
        <<Value object>>
        +From(int) ScopeDefinitionId$
        +Create() ScopeDefinitionId$
    }
    class Route {
        <<Value object>>
    }
    class Scope {
        <<Value object>>
        +string Value
        +string Action
        +string Resource
        +bool IsWildcard
        +From(string) Scope$
        +Create(string, string) Scope$
        +IsValid(string) bool$
        +Satisfies(Scope) bool
        +Satisfies(string) bool
        +AnySatisfies(Scope[], Scope) bool$
        +AnySatisfies(string[], string) bool$
        +AnySatisfiesAny(string[], string[]) bool$
    }
    class EndpointMappingId {
        <<Value object>>
        +From(int) EndpointMappingId$
        +Create() EndpointMappingId$
    }
    class UserId {
        <<Value object>>
        +From(int) UserId$
        +Create() UserId$
    }
    class ApiKeyId {
        <<Value object>>
        +From(int) ApiKeyId$
        +Create() ApiKeyId$
    }
    class HttpMethodType {
        <<Value object>>
        +string Value
        +bool IsReadOnly
        +bool IsModifying
        +From(string) HttpMethodType$
        +IsValid(string) bool$
    }
    class ScopeActionId {
        <<Value object>>
        +From(int) ScopeActionId$
        +Create() ScopeActionId$
    }
    class ApiKeyRotatedEvent {
        <<Domain event>>
        +DateTime OccurredOn
    }
    class ApiKeyRevokedEvent {
        <<Domain event>>
        +DateTime OccurredOn
    }
    class ApiKeyCreatedEvent {
        <<Domain event>>
        +DateTime OccurredOn
    }
    EndpointScopeMapping --> HttpMethodType : HttpMethod
    EndpointScopeMapping --> Route : Route
    EndpointScopeMapping "1" --> "*" Scope : RequiredScopes
    ScopeDefinition --> ScopeActionId : ActionId
    ScopeDefinition --> ScopeResourceId : ResourceId
    ScopeDefinition --> UserId : CreatedBy
    ScopeDefinition --> UserId : UpdatedBy
    ApiKey --> UserId : UserId
    ApiKey "1" --> "*" Scope : Scopes
    ApiKey ..> ApiKeyCreatedEvent : raises
    ApiKey ..> ApiKeyRevokedEvent : raises
    ApiKey ..> ApiKeyRotatedEvent : raises
    style EndpointScopeMapping fill:#e2dcf8,stroke:#5b3fc4,color:#20124d
    style ScopeDefinition fill:#e2dcf8,stroke:#5b3fc4,color:#20124d
    style ScopeAction fill:#e2dcf8,stroke:#5b3fc4,color:#20124d
    style ScopeResource fill:#e2dcf8,stroke:#5b3fc4,color:#20124d
    style ApiKey fill:#e2dcf8,stroke:#5b3fc4,color:#20124d
    style ScopeResourceId fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style ScopeDefinitionId fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style Route fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style Scope fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style EndpointMappingId fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style UserId fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style ApiKeyId fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style HttpMethodType fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style ScopeActionId fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style ApiKeyRotatedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
    style ApiKeyRevokedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
    style ApiKeyCreatedEvent fill:#fdf0c4,stroke:#a57c00,color:#3d2e00
```
