# Sequence diagrams:  ApiKeyService

Green = INSERT, amber = UPDATE, red = DELETE, blue = a read that uses more than one table.  Simple single-table reads are left out.

## Create an API key

Database work:  INSERT.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as ApiKeysController
    end
    box rgb(253, 240, 228) Application
        participant H as CreateApiKeyCommandHandler
        participant V as ScopeValidationService
    end
    box rgb(238, 234, 252) Domain
        participant D as ApiKey
    end
    box rgb(232, 244, 233) Infrastructure
        participant G as ApiKeyHashingService
        participant E as ApiKeyCreatedEventHandler
        participant R as Repositories
        participant X as ApiKeyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as ApiKey database
    end
    User->>C:  POST /api/v1/apikeys
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>V:  ValidateScopesAsync(scopes)
    V->>R:  ScopeDefinitionRepository.GetActiveAsync
    R->>X:  LINQ query
    X->>DB:  SELECT ScopeDefinitions (active)
    V-->>H:  invalid scopes, if any
    H->>G:  GenerateSecureKey, Argon2id hash
    H->>D:  ApiKey.Create(...)
    Note over D:  raises ApiKeyCreatedEvent
    H->>R:  ApiKeyRepository.InsertAsync (only stages the row)
    H->>X:  SaveChangesAsync
    rect rgb(214, 240, 214)
        X->>DB:  INSERT ApiKeys
    end
    X->>E:  dispatch ApiKeyCreatedEvent (log entry)
    Note over H:  the plain key is returned once and never stored
    H-->>C:  result
    C-->>User:  HTTP response
```

## Rotate an API key

Database work:  INSERT, UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as ApiKeysController
    end
    box rgb(253, 240, 228) Application
        participant H as RotateApiKeyCommandHandler
        participant V as ApiKeyAuthorizationService
    end
    box rgb(238, 234, 252) Domain
        participant D as ApiKey
    end
    box rgb(232, 244, 233) Infrastructure
        participant G as ApiKeyHashingService
        participant Q as ApiKeyValidationCache
        participant R as ApiKeyRepository
        participant X as ApiKeyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as ApiKey database
    end
    User->>C:  POST /api/v1/apikeys/{id}/rotate
    C->>H:  HandleAsync(command)
    H->>V:  AuthorizeAccessAsync(id, user)
    V->>R:  GetByIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT ApiKeys by Id
    V-->>H:  key, after the owner check
    H->>G:  GenerateSecureKey, Argon2id hash
    H->>D:  ApiKey.CreateFromRotation(old key)
    H->>R:  InsertAsync (only stages the row)
    opt immediate revoke asked for
        H->>Q:  InvalidateByApiKeyId
        H->>D:  Revoke()
        H->>R:  UpdateAsync (only stages the row)
    end
    H->>X:  SaveChangesAsync, one transaction
    rect rgb(214, 240, 214)
        X->>DB:  INSERT ApiKeys (new key)
    end
    opt immediate revoke asked for
        rect rgb(255, 236, 196)
            X->>DB:  UPDATE ApiKeys (old key: revoked)
        end
    end
    X->>Q:  ApiKeyRotatedEvent (and ApiKeyRevokedEvent) clear the cache
    H-->>C:  result
    C-->>User:  HTTP response
```

## Revoke an API key

Database work:  UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as ApiKeysController
    end
    box rgb(253, 240, 228) Application
        participant H as RevokeApiKeyCommandHandler
        participant V as ApiKeyAuthorizationService
    end
    box rgb(238, 234, 252) Domain
        participant D as ApiKey
    end
    box rgb(232, 244, 233) Infrastructure
        participant Q as ApiKeyValidationCache
        participant R as ApiKeyRepository
        participant X as ApiKeyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as ApiKey database
    end
    User->>C:  POST /api/v1/apikeys/{id}/revoke
    C->>H:  HandleAsync(command)
    H->>V:  AuthorizeAccessAsync(id, user)
    V->>R:  GetByIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT ApiKeys by Id
    opt not revoked yet
        H->>D:  Revoke()
        Note over D:  raises ApiKeyRevokedEvent
        H->>R:  UpdateAsync (only stages the row)
        H->>Q:  InvalidateByApiKeyId
        H->>X:  SaveChangesAsync
        rect rgb(255, 236, 196)
            X->>DB:  UPDATE ApiKeys (revoked)
        end
        X->>Q:  ApiKeyRevokedEvent clears the cache
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Delete an API key

This is a real delete, unlike deleting a property.

Database work:  DELETE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as ApiKeysController
    end
    box rgb(253, 240, 228) Application
        participant H as DeleteApiKeyCommandHandler
        participant V as ApiKeyAuthorizationService
    end
    box rgb(232, 244, 233) Infrastructure
        participant Q as ApiKeyValidationCache
        participant R as ApiKeyRepository
        participant X as ApiKeyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as ApiKey database
    end
    User->>C:  DELETE /api/v1/apikeys/{id}
    C->>H:  HandleAsync(command)
    H->>V:  AuthorizeAccessAsync(id, user)
    V->>R:  GetByIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT ApiKeys by Id
    H->>Q:  InvalidateByApiKeyId
    H->>R:  DeleteAsync (only stages the delete)
    H->>X:  SaveChangesAsync
    rect rgb(253, 214, 210)
        X->>DB:  DELETE ApiKeys
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Check a request against its API key

A query that leads to a write:  the last-used time is saved later by a background service.

Database work:  UPDATE, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as ApiKeysController
    end
    box rgb(253, 240, 228) Application
        participant H as ValidateRequestQueryHandler
        participant V as ApiKeyValidationService
    end
    box rgb(232, 244, 233) Infrastructure
        participant Q as ApiKeyValidationCache
        participant T as ApiKeyUsageTracker
        participant R as Repositories
        participant X as ApiKeyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as ApiKey database
    end
    User->>C:  POST /api/v1/apikeys/validate-request
    C->>H:  HandleAsync(query)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads two tables in two queries
        H->>V:  ValidateAsync(key)
        V->>Q:  look up the hash
        opt not in the cache
            V->>R:  ApiKeyRepository.GetByKeyHashAsync
            R->>X:  LINQ query
            X->>DB:  SELECT ApiKeys by KeyHash
            V->>Q:  store for 5 minutes
        end
        V->>T:  QueueLastUsedUpdate(id)
        V-->>H:  valid, or revoked or expired
        H->>R:  EndpointScopeMappingRepository.GetByRouteAsync
        R->>X:  LINQ query
        X->>DB:  SELECT EndpointScopeMappings by method and route
    end
    H->>H:  HasRequiredScopes
    Note over T,DB:  later, in the background: every 10 seconds or 100 keys
    T->>X:  SaveChangesAsync
    rect rgb(255, 236, 196)
        X->>DB:  UPDATE ApiKeys (LastUsed)
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Create a scope

Database work:  INSERT, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as ScopesController
    end
    box rgb(253, 240, 228) Application
        participant H as CreateScopeDefinitionCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as ScopeDefinition
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as ApiKeyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as ApiKey database
    end
    User->>C:  POST /api/v1/scopes
    C->>H:  HandleAsync(command)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads three tables in three queries
        H->>R:  ScopeActionRepository.GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT ScopeActions by Id
        H->>R:  ScopeResourceRepository.GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT ScopeResources by Id
        H->>R:  ScopeDefinitionRepository.GetByScopeStringAsync
        R->>X:  LINQ query
        X->>DB:  SELECT ScopeDefinitions (duplicate check)
    end
    H->>D:  ScopeDefinition.Create(action, resource)
    H->>R:  ScopeDefinitionRepository.InsertAsync (only stages the row)
    H->>X:  SaveChangesAsync
    rect rgb(214, 240, 214)
        X->>DB:  INSERT ScopeDefinitions
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Create an endpoint mapping

Database work:  INSERT, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as EndpointMappingsController
    end
    box rgb(253, 240, 228) Application
        participant H as CreateEndpointMappingCommandHandler
        participant V as ScopeValidationService
    end
    box rgb(238, 234, 252) Domain
        participant D as EndpointScopeMapping
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as ApiKeyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as ApiKey database
    end
    User->>C:  POST /api/v1/endpoint-mappings
    C->>H:  HandleAsync(command)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads two tables in two queries
        H->>V:  ValidateScopesAsync(scopes)
        V->>R:  ScopeDefinitionRepository.GetActiveAsync
        R->>X:  LINQ query
        X->>DB:  SELECT ScopeDefinitions (active)
        H->>R:  EndpointScopeMappingRepository.GetByRouteAsync
        R->>X:  LINQ query
        X->>DB:  SELECT EndpointScopeMappings (duplicate check)
    end
    H->>D:  EndpointScopeMapping.Create(method, route, scopes)
    H->>R:  EndpointScopeMappingRepository.InsertAsync (stages the row, clears its cache)
    H->>X:  SaveChangesAsync
    rect rgb(214, 240, 214)
        X->>DB:  INSERT EndpointScopeMappings
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Update an endpoint mapping

Database work:  UPDATE, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as EndpointMappingsController
    end
    box rgb(253, 240, 228) Application
        participant H as UpdateEndpointMappingCommandHandler
        participant V as ScopeValidationService
    end
    box rgb(238, 234, 252) Domain
        participant D as EndpointScopeMapping
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as ApiKeyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as ApiKey database
    end
    User->>C:  PUT /api/v1/endpoint-mappings/{id}
    C->>H:  HandleAsync(command)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads two tables in two queries
        H->>R:  EndpointScopeMappingRepository.GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT EndpointScopeMappings by Id
        H->>V:  ValidateScopesAsync(scopes)
        V->>R:  ScopeDefinitionRepository.GetActiveAsync
        R->>X:  LINQ query
        X->>DB:  SELECT ScopeDefinitions (active)
    end
    H->>D:  UpdateRequiredScopes(scopes)
    H->>R:  EndpointScopeMappingRepository.UpdateAsync (stages the row, clears its cache)
    H->>X:  SaveChangesAsync
    rect rgb(255, 236, 196)
        X->>DB:  UPDATE EndpointScopeMappings
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Delete an endpoint mapping

Database work:  DELETE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as EndpointMappingsController
    end
    box rgb(253, 240, 228) Application
        participant H as DeleteEndpointMappingCommandHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as EndpointScopeMappingRepository
        participant X as ApiKeyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as ApiKey database
    end
    User->>C:  DELETE /api/v1/endpoint-mappings/{id}
    C->>H:  HandleAsync(command)
    H->>R:  GetByIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT EndpointScopeMappings by Id
    H->>R:  DeleteAsync (stages the delete, clears its cache)
    H->>X:  SaveChangesAsync
    rect rgb(253, 214, 210)
        X->>DB:  DELETE EndpointScopeMappings
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Create a scope action

Database work:  INSERT.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as ScopeActionsController
    end
    box rgb(253, 240, 228) Application
        participant H as CreateScopeActionCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as ScopeAction
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as ScopeActionRepository
        participant X as ApiKeyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as ApiKey database
    end
    User->>C:  POST /api/v1/scope-actions
    C->>H:  HandleAsync(command)
    H->>R:  GetByCodeAsync
    R->>X:  LINQ query
    X->>DB:  SELECT ScopeActions (duplicate check)
    H->>D:  ScopeAction.Create(...)
    H->>R:  InsertAsync (only stages the row)
    H->>X:  SaveChangesAsync
    rect rgb(214, 240, 214)
        X->>DB:  INSERT ScopeActions
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Update a scope action

Database work:  UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as ScopeActionsController
    end
    box rgb(253, 240, 228) Application
        participant H as UpdateScopeActionCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as ScopeAction
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as ScopeActionRepository
        participant X as ApiKeyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as ApiKey database
    end
    User->>C:  PUT /api/v1/scope-actions/{id}
    C->>H:  HandleAsync(command)
    H->>R:  GetByIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT ScopeActions by Id
    H->>D:  change the entity
    H->>R:  UpdateAsync (only stages the row)
    H->>X:  SaveChangesAsync
    rect rgb(255, 236, 196)
        X->>DB:  UPDATE ScopeActions
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Create a scope resource

Database work:  INSERT.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as ScopeResourcesController
    end
    box rgb(253, 240, 228) Application
        participant H as CreateScopeResourceCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as ScopeResource
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as ScopeResourceRepository
        participant X as ApiKeyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as ApiKey database
    end
    User->>C:  POST /api/v1/scope-resources
    C->>H:  HandleAsync(command)
    H->>R:  GetByCodeAsync
    R->>X:  LINQ query
    X->>DB:  SELECT ScopeResources (duplicate check)
    H->>D:  ScopeResource.Create(...)
    H->>R:  InsertAsync (only stages the row)
    H->>X:  SaveChangesAsync
    rect rgb(214, 240, 214)
        X->>DB:  INSERT ScopeResources
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Update a scope resource

Database work:  UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as ScopeResourcesController
    end
    box rgb(253, 240, 228) Application
        participant H as UpdateScopeResourceCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as ScopeResource
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as ScopeResourceRepository
        participant X as ApiKeyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as ApiKey database
    end
    User->>C:  PUT /api/v1/scope-resources/{id}
    C->>H:  HandleAsync(command)
    H->>R:  GetByIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT ScopeResources by Id
    H->>D:  change the entity
    H->>R:  UpdateAsync (only stages the row)
    H->>X:  SaveChangesAsync
    rect rgb(255, 236, 196)
        X->>DB:  UPDATE ScopeResources
    end
    H-->>C:  result
    C-->>User:  HTTP response
```
