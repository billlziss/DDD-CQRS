# Sequence diagrams:  PropertyService

Green = INSERT, amber = UPDATE, red = DELETE, blue = a read that uses more than one table.  Simple single-table reads are left out.

## Create a property

Database work:  INSERT.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as PropertyController
    end
    box rgb(253, 240, 228) Application
        participant H as CreatePropertyCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as Property
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as PropertyRepository
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    User->>C:  POST /api/v1/properties
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>D:  Property.Create(...)
    Note over D:  raises PropertyCreatedEvent
    H->>D:  UpdateBasicInfo(...)
    rect rgb(214, 240, 214)
        H->>R:  AddAsync
        R->>X:  Add, SaveChangesAsync
        X->>DB:  INSERT Property
    end
    X->>X:  dispatch PropertyCreatedEvent (no handler listens)
    H-->>C:  result
    C-->>User:  HTTP response
```

## Update a property

Database work:  UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as PropertyController
    end
    box rgb(253, 240, 228) Application
        participant H as UpdatePropertyCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as Property
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as PropertyRepository
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    User->>C:  PUT /api/v1/properties/{id}
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>R:  GetByIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT Property
    H->>D:  UpdateBasicInfo(...)
    Note over D:  raises PropertyUpdatedEvent
    rect rgb(255, 236, 196)
        H->>R:  UpdateAsync
        R->>X:  SaveChangesAsync
        X->>DB:  UPDATE Property
    end
    X->>X:  dispatch PropertyUpdatedEvent (no handler listens)
    H-->>C:  result
    C-->>User:  HTTP response
```

## Delete a property

A soft delete:  the row stays, so the database sees an UPDATE.

Database work:  UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as PropertyController
    end
    box rgb(253, 240, 228) Application
        participant H as DeletePropertyCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as Property
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as PropertyRepository
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    User->>C:  DELETE /api/v1/properties/{id}
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>R:  GetByIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT Property
    H->>R:  DeleteAsync
    R->>D:  UpdateStatus(3)
    R->>X:  SaveChangesAsync
    rect rgb(255, 236, 196)
        X->>DB:  UPDATE Property (status 3 = deleted)
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Search properties

Also serves my-property-list, my-listings and property-new.  search/total runs only the COUNT.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as PropertyController
    end
    box rgb(253, 240, 228) Application
        participant H as SearchPropertiesQueryHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as PropertySearchFilter
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as PropertyRepository
    end
    User->>C:  POST /api/v1/properties/search
    C->>H:  HandleAsync(query)
    H->>H:  ValidateAndThrowAsync(query)
    H->>D:  request.ToFilter()
    rect rgb(213, 230, 252)
        Note over R,DB:  Three queries: the total, one page, then the favorites
        H->>R:  AdvancedSearchAsync(filter)
        R->>X:  LINQ query
        X->>DB:  SELECT COUNT Property, with the filters below
        X->>DB:  SELECT Property LEFT JOIN PropertyFinancialDetails
        Note over X,DB:  EXISTS filters on PropertyAgents, PropertyAddress, PropertyPhysicalDetails, PropertyAcquisitionCriteria
        X->>DB:  SELECT FavoriteProperty (signed-in user)
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Property highlights

Tested:  29 of 30 calls returned 500, because one DbContext cannot run two queries at once.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as PropertyController
    end
    box rgb(253, 240, 228) Application
        participant H as GetPropertyHighlightsQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    User->>C:  POST /api/v1/properties/highlights
    C->>H:  HandleAsync(query)
    H->>H:  ValidateAndThrowAsync(query)
    rect rgb(213, 230, 252)
        Note over R,DB:  Two queries at the same time on one DbContext
        par Task.WhenAll
            H->>R:  PropertyRepository.GetByIdAsync
            R->>X:  LINQ query
            X->>DB:  SELECT Property
        and
            H->>R:  PropertyHighlightsRepository.GetByPropertyIdAsync
            R->>X:  LINQ query
            X->>DB:  SELECT PropertyHighlights
        end
    end
    X-->>H:  often fails: a second operation was started
    H-->>C:  result
    C-->>User:  HTTP response
```

## Add to press release history

Database work:  INSERT, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as PropertyController
    end
    box rgb(253, 240, 228) Application
        participant H as AddPressReleaseHistoryCommandHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant G as PressReleaseService
        participant R as PropertyRepository
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    User->>C:  POST /api/v1/properties/add-pressrelease
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads two tables in two queries
        H->>G:  GetPressReleaseInfoAsync
        G->>X:  raw SQL
        X->>DB:  SELECT PropertyPressRelease
        H->>R:  GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Property
    end
    rect rgb(214, 240, 214)
        Note over R,DB:  Raw SQL, not through EF Core tracking
        H->>G:  AddPressReleaseHistoryAsync
        G->>X:  raw SQL
        X->>DB:  INSERT PressreleaseHistory
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Add or switch a favorite

Database work:  INSERT, UPDATE, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as PropertyFavoriteController
    end
    box rgb(253, 240, 228) Application
        participant H as AddFavoriteCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as FavoriteProperty
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    User->>C:  POST /api/v1/properties/favorite
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads two tables in two queries
        H->>R:  PropertyRepository.GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Property
        H->>R:  FavoritePropertyRepository.GetByUserAndPropertyAsync
        R->>X:  LINQ query
        X->>DB:  SELECT FavoriteProperty
    end
    alt favorite row exists
        H->>D:  ToggleFavorite()
        rect rgb(255, 236, 196)
            H->>R:  FavoritePropertyRepository.UpdateAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE FavoriteProperty
        end
    else first time
        H->>D:  FavoriteProperty.Create(...)
        rect rgb(214, 240, 214)
            H->>R:  FavoritePropertyRepository.AddAsync
            R->>X:  Add, SaveChangesAsync
            X->>DB:  INSERT FavoriteProperty
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Remove a favorite

The row stays, so this is an UPDATE.

Database work:  UPDATE, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as PropertyFavoriteController
    end
    box rgb(253, 240, 228) Application
        participant H as RemoveFavoriteCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as FavoriteProperty
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    User->>C:  POST /api/v1/properties/favorite (action other than add)
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads two tables in two queries
        H->>R:  PropertyRepository.GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Property
        H->>R:  FavoritePropertyRepository.GetByUserAndPropertyAsync
        R->>X:  LINQ query
        X->>DB:  SELECT FavoriteProperty
    end
    H->>D:  SetFavorite(false)
    rect rgb(255, 236, 196)
        H->>R:  FavoritePropertyRepository.UpdateAsync
        R->>X:  SaveChangesAsync
        X->>DB:  UPDATE FavoriteProperty (Favorite = false)
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## List my favorites

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as PropertyFavoriteController
    end
    box rgb(253, 240, 228) Application
        participant H as GetFavoritePropertiesQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    User->>C:  POST /api/v1/properties/get-favorite-property
    C->>H:  HandleAsync(query)
    H->>H:  ValidateAndThrowAsync(query)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads two tables in two queries
        H->>R:  FavoritePropertyRepository.GetFavoritePropertyIdsAsync
        R->>X:  LINQ query
        X->>DB:  SELECT FavoriteProperty
        H->>R:  PropertyRepository.GetByIdsAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Property
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Record a page view

Database work:  INSERT.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as PropertyInteractionController
    end
    box rgb(253, 240, 228) Application
        participant H as RecordPageViewCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as PropertyPageView
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    User->>C:  POST /api/v1/properties/page-view
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>R:  PropertyRepository.GetByIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT Property
    H->>D:  PropertyPageView.Create(...)
    rect rgb(214, 240, 214)
        H->>R:  PropertyPageViewRepository.AddAsync
        R->>X:  Add, SaveChangesAsync
        X->>DB:  INSERT OeplPropertyTracker
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Request a tour

Uses the same parallel reads that fail in the agents list.

Database work:  INSERT, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as PropertyInteractionController
    end
    box rgb(253, 240, 228) Application
        participant H as TourSharingPropertyCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as TourRequest
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    box rgb(248, 248, 248) Outside this service
        participant W as UserDirectoryService
        participant G as SendGrid
    end
    User->>C:  POST /api/v1/properties/tour-sharing
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads two tables in two queries
        H->>R:  PropertyRepository.GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Property
        H->>R:  PropertyAgentRepository.GetByPropertyIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT PropertyAgents
    end
    loop each agent
        H->>R:  AgentRepository.GetByIdAsync
        R->>W:  POST /api/v1/agents/by-ids
        rect rgb(213, 230, 252)
            Note over R,DB:  Queries at the same time on one DbContext
            R->>X:  LINQ queries
            X->>DB:  SELECT UserLicense
            X->>DB:  SELECT UserTeamCategories JOIN TeamSubCategory
        end
        H->>G:  SendEmailAsync(agent)
    end
    H->>D:  TourRequest.Create(...)
    rect rgb(214, 240, 214)
        H->>R:  TourRequestRepository.AddAsync
        R->>X:  Add, SaveChangesAsync
        X->>DB:  INSERT TourRequests
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Contact the agents of a property

Tested:  the answer is success, but no email is sent.  Nothing is saved.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as PropertyInteractionController
    end
    box rgb(253, 240, 228) Application
        participant H as ContactPropertyCommandHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant I as AuthServiceUserInfoService
        participant R as Repositories
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    box rgb(248, 248, 248) Outside this service
        participant W as AuthService
        participant G as SendGrid
    end
    User->>C:  POST /api/v1/properties/contact-property
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads two tables in two queries
        H->>R:  PropertyRepository.GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Property
        H->>R:  PropertyAgentRepository.GetNotificationEnabledAgentIdsAsync
        R->>X:  LINQ query
        X->>DB:  SELECT PropertyAgents
    end
    H->>I:  GetUsersByIdsAsync(agent IDs)
    I->>W:  POST /api/users/batch
    W-->>I:  404, the endpoint does not exist
    I-->>H:  no users
    opt users found
        H->>G:  SendEmailAsync(agents)
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Ask about a property

Same code path as contacting the agents (not run).  Nothing is saved.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as PropertyInteractionController
    end
    box rgb(253, 240, 228) Application
        participant H as RequestInquireCommandHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant I as AuthServiceUserInfoService
        participant R as Repositories
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    box rgb(248, 248, 248) Outside this service
        participant W as AuthService
        participant G as SendGrid
    end
    User->>C:  POST /api/v1/properties/request-inquire
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads two tables in two queries
        H->>R:  PropertyRepository.GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Property
        H->>R:  PropertyAgentRepository.GetNotificationEnabledAgentIdsAsync
        R->>X:  LINQ query
        X->>DB:  SELECT PropertyAgents
    end
    H->>I:  GetUsersByIdsAsync(agent IDs)
    I->>W:  POST /api/users/batch
    W-->>I:  404, the endpoint does not exist
    I-->>H:  no users
    opt users found
        H->>G:  SendEmailAsync(agents)
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## List agents

Tested:  after the first call, all 90 calls returned 500.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AgentController
    end
    box rgb(253, 240, 228) Application
        participant H as GetAgentsQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    box rgb(248, 248, 248) Outside this service
        participant W as UserDirectoryService
    end
    User->>C:  GET /api/v1/agents
    C->>H:  HandleAsync(query)
    H->>R:  AgentRepository.GetAgentsAsync
    R->>W:  GET /api/v1/agents?configurationId=
    rect rgb(213, 230, 252)
        Note over R,DB:  Queries at the same time on one DbContext
        R->>X:  EnrichAgentsAsync, Task.WhenAll
        X->>DB:  SELECT UserLicense
        X->>DB:  SELECT UserTeamCategories JOIN TeamSubCategory
    end
    X-->>H:  often fails: a second operation was started
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads two tables in two queries
        H->>R:  TeamSubCategoryRepository.GetByConfigurationIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT TeamSubCategory
        H->>R:  TeamSubCategoryRepository.GetAgentCountsBatchAsync
        R->>X:  LINQ query
        X->>DB:  SELECT UserTeamCategories (counts)
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Get an agent by username

Uses the same parallel reads that fail in the agents list.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AgentController
    end
    box rgb(253, 240, 228) Application
        participant H as GetAgentByUsernameQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as AgentRepository
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    box rgb(248, 248, 248) Outside this service
        participant W as UserDirectoryService
    end
    User->>C:  GET /api/v1/agents/{username}
    C->>H:  HandleAsync(query)
    H->>R:  GetByUsernameAsync
    R->>W:  GET /api/v1/agents/by-username/{username}
    rect rgb(213, 230, 252)
        Note over R,DB:  Queries at the same time on one DbContext
        R->>X:  EnrichAgentsAsync, Task.WhenAll
        X->>DB:  SELECT UserLicense
        X->>DB:  SELECT UserTeamCategories JOIN TeamSubCategory
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## List agents for a child site

Uses the same parallel reads that fail in the agents list.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AgentController
    end
    box rgb(253, 240, 228) Application
        participant H as GetAgentsChildSiteQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as AgentRepository
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    box rgb(248, 248, 248) Outside this service
        participant W as UserDirectoryService
    end
    User->>C:  GET /api/v1/agents/child-site
    C->>H:  HandleAsync(query)
    H->>R:  GetAgentsChildSiteAsync
    R->>W:  GET /api/v1/agents/child-site
    rect rgb(213, 230, 252)
        Note over R,DB:  Queries at the same time on one DbContext
        R->>X:  EnrichAgentsAsync, Task.WhenAll
        X->>DB:  SELECT UserLicense
        X->>DB:  SELECT UserTeamCategories JOIN TeamSubCategory
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Check access to the listing page

A query that also writes, which breaks the CQRS split.

Database work:  INSERT, UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as UserAccessController
    end
    box rgb(253, 240, 228) Application
        participant H as CheckUserPageAccessQueryHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as ListingPageAccess
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    box rgb(248, 248, 248) Outside this service
        participant W as UserDirectoryService
    end
    User->>C:  POST /api/v1/user-access/check
    C->>H:  HandleAsync(query)
    H->>H:  ValidateAndThrowAsync(query)
    H->>R:  ListingPageAccessRepository.CheckAllIndustryRolesHaveDefaultAccessAsync
    R->>X:  LINQ query
    X->>DB:  SELECT ListingPageAccess
    H->>R:  ListingPageAccessRepository.GetByIndustryRoleAsync
    R->>X:  LINQ query
    X->>DB:  SELECT ListingPageAccess
    H->>R:  ListingPageAccessRepository.GetByUserIdOrEmailAsync
    R->>X:  LINQ query
    X->>DB:  SELECT ListingPageAccess
    opt access is requested
        alt no request yet
            rect rgb(214, 240, 214)
                H->>R:  ListingPageAccessRepository.CreateOrUpdateAccessRequestAsync
                R->>X:  Add, SaveChangesAsync
                X->>DB:  INSERT ListingPageAccess
            end
        else asked before
            rect rgb(255, 236, 196)
                H->>R:  ListingPageAccessRepository.CreateOrUpdateAccessRequestAsync
                R->>X:  SaveChangesAsync
                X->>DB:  UPDATE ListingPageAccess
            end
        end
        H->>R:  UserNotificationRepository.GetAdminUserIdsAsync
        R->>W:  GET /api/v1/agents/admin-ids
        loop each admin
            rect rgb(214, 240, 214)
                H->>R:  UserNotificationRepository.CreateListingPageAccessNotificationAsync
                R->>X:  Add, SaveChangesAsync
                X->>DB:  INSERT UserNotifications
            end
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Check access to a private property

A query that also writes, which breaks the CQRS split.

Database work:  INSERT, UPDATE, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as PropertyPrivacyController
    end
    box rgb(253, 240, 228) Application
        participant H as CheckPropertyPrivacyAccessQueryHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as DocumentVaultListingPageAccess
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    User->>C:  POST /api/v1/property-privacy/check
    C->>H:  HandleAsync(query)
    H->>H:  ValidateAndThrowAsync(query)
    rect rgb(213, 230, 252)
        Note over R,DB:  Reads two tables in several queries
        H->>R:  DocumentVaultListingPageAccessRepository.GetPropertyPrivacyLevelAsync
        R->>X:  LINQ query
        X->>DB:  SELECT PropertyListingSetting
        H->>R:  DocumentVaultListingPageAccessRepository.GetByUserIdOrEmailAsync
        R->>X:  LINQ query
        X->>DB:  SELECT DocumentVaultListingPageAccess
    end
    opt access is requested
        alt no request yet
            rect rgb(214, 240, 214)
                H->>R:  DocumentVaultListingPageAccessRepository.CreateOrUpdateAccessRequestAsync
                R->>X:  Add, SaveChangesAsync
                X->>DB:  INSERT DocumentVaultListingPageAccess
            end
        else asked before
            rect rgb(255, 236, 196)
                H->>R:  DocumentVaultListingPageAccessRepository.CreateOrUpdateAccessRequestAsync
                R->>X:  SaveChangesAsync
                X->>DB:  UPDATE DocumentVaultListingPageAccess
            end
        end
        H->>R:  UserNotificationRepository.GetPropertyAgentUserIdsAsync
        R->>X:  LINQ query
        X->>DB:  SELECT PropertyAgents
        loop each agent
            rect rgb(214, 240, 214)
                H->>R:  UserNotificationRepository.CreatePrivacyPageAccessNotificationAsync
                R->>X:  Add, SaveChangesAsync
                X->>DB:  INSERT UserNotifications
            end
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Send properties to the search index

The stored procedure is not in the repo, so this cannot run on a new database.  The tables it reads are unknown.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as IndexController
    end
    box rgb(253, 240, 228) Application
        participant H as UploadPropertiesIndexCommandHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant G as AzureSearchIndexService
        participant X as PropertyServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Property database
    end
    box rgb(248, 248, 248) Outside this service
        participant W as Azure AI Search
    end
    User->>C:  POST /api/v1/index/properties
    C->>H:  HandleAsync(command)
    H->>G:  UploadPropertiesToIndexAsync
    G->>X:  run a stored procedure
    rect rgb(213, 230, 252)
        X->>DB:  EXEC dbo.AIsearchProperty
    end
    G->>W:  upload documents
    H-->>C:  result
    C-->>User:  HTTP response
```
