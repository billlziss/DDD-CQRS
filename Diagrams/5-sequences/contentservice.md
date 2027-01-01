# Sequence diagrams:  ContentService

Green = INSERT, amber = UPDATE, red = DELETE, blue = a read that uses more than one table.  Simple single-table reads are left out.

## Open an insight page

A query that also writes, which breaks the CQRS split.

Database work:  INSERT, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as InsightController
    end
    box rgb(253, 240, 228) Application
        participant H as GetInsightPageQueryHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as InsightPageTracking
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as ContentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    box rgb(248, 248, 248) Outside this service
        participant W as AuthService
    end
    User->>C:  POST /api/v1/insight-page
    C->>H:  HandleAsync(query)
    rect rgb(213, 230, 252)
        H->>R:  InsightRepository.GetByHashIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT WPPosts, InsightImages, InsightElements, InsightElementTypes, InsightTags
    end
    Note over R,X:  or GetByUrlSlugAsync, when the request has a slug
    opt insight belongs to another site
        H->>W:  GET /api/v1/configuration/{id}
    end
    opt request counts as a view
        H->>D:  InsightPageTracking.Create(...)
        rect rgb(214, 240, 214)
            H->>R:  InsightPageTrackingRepository.AddAsync
            R->>X:  Add, SaveChangesAsync
            X->>DB:  INSERT InsightPageTracking
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## List insights

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as InsightController
    end
    box rgb(253, 240, 228) Application
        participant H as GetInsightListingQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as InsightRepository
        participant X as ContentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    box rgb(248, 248, 248) Outside this service
        participant W as AuthService
    end
    User->>C:  POST /api/v1/insight-listing
    C->>H:  HandleAsync(query)
    H->>H:  ValidateAndThrowAsync(query)
    rect rgb(213, 230, 252)
        Note over R,DB:  Two queries: the total, then one page
        H->>R:  GetListingAsync
        R->>X:  LINQ query
        X->>DB:  SELECT COUNT WPPosts, InsightsMapping
        X->>DB:  SELECT WPPosts, InsightImages, InsightTags, InsightsMapping
    end
    loop each other site on the page
        H->>W:  GET /api/v1/configuration/{id}
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Featured insights

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as InsightController
    end
    box rgb(253, 240, 228) Application
        participant H as GetFeaturedInsightsQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as InsightRepository
        participant X as ContentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    box rgb(248, 248, 248) Outside this service
        participant W as AuthService
    end
    User->>C:  POST /api/v1/featured-insights
    C->>H:  HandleAsync(query)
    rect rgb(213, 230, 252)
        H->>R:  GetFeaturedInsightsAsync
        R->>X:  LINQ query
        X->>DB:  SELECT FeaturedInsights, WPPosts, InsightImages, InsightTags, InsightsMapping
    end
    opt insight belongs to another site
        H->>W:  GET /api/v1/configuration/{id}
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Related insights

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as InsightController
    end
    box rgb(253, 240, 228) Application
        participant H as GetRelatedInsightsQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as InsightRepository
        participant X as ContentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    box rgb(248, 248, 248) Outside this service
        participant W as AuthService
    end
    User->>C:  POST /api/v1/related_insights
    C->>H:  HandleAsync(query)
    rect rgb(213, 230, 252)
        H->>R:  GetRelatedInsightsAsync
        R->>X:  LINQ query
        X->>DB:  SELECT WPPosts, InsightImages, InsightTags, InsightsMapping
    end
    opt insight belongs to another site
        H->>W:  GET /api/v1/configuration/{id}
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Insight categories

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as InsightController
    end
    box rgb(253, 240, 228) Application
        participant H as GetInsightCategoriesQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as InsightRepository
        participant X as ContentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    User->>C:  POST /api/v1/insight-categories
    C->>H:  HandleAsync(query)
    rect rgb(213, 230, 252)
        H->>R:  GetCategoriesAsync
        R->>X:  LINQ query
        X->>DB:  SELECT WPPosts, InsightsMapping
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Preview an insight

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as InsightController
    end
    box rgb(253, 240, 228) Application
        participant H as GetPreviewInsightQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as InsightRepository
        participant X as ContentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    User->>C:  POST /api/v1/preview-insights
    C->>H:  HandleAsync(query)
    rect rgb(213, 230, 252)
        H->>R:  GetPreviewAsync
        R->>X:  LINQ query
        X->>DB:  SELECT WPPosts, InsightImages, InsightElements, InsightElementTypes, InsightTags
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Track an insight document

Database work:  INSERT, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as InsightController
    end
    box rgb(253, 240, 228) Application
        participant H as TrackInsightDocumentCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as InsightDocumentTracking
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as ContentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    User->>C:  POST /api/v1/insight-doc-tracking
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    rect rgb(213, 230, 252)
        H->>R:  InsightRepository.GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT WPPosts, InsightImages, InsightElements, InsightElementTypes, InsightTags
    end
    H->>D:  InsightDocumentTracking.Create(...)
    rect rgb(214, 240, 214)
        H->>R:  InsightDocumentTrackingRepository.AddAsync
        R->>X:  Add, SaveChangesAsync
        X->>DB:  INSERT InsightDocumentTracking
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Track an insight page view

Database work:  INSERT.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as InsightController
    end
    box rgb(253, 240, 228) Application
        participant H as TrackInsightPageViewCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as InsightPageTracking
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as InsightPageTrackingRepository
        participant X as ContentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    User->>C:  POST /api/v1/insights-page-view
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>D:  InsightPageTracking.Create(...)
    rect rgb(214, 240, 214)
        H->>R:  AddAsync
        R->>X:  Add, SaveChangesAsync
        X->>DB:  INSERT InsightPageTracking
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Redirect to another site

Database work:  INSERT, multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as InsightController
    end
    box rgb(253, 240, 228) Application
        participant H as CreateNonHostedInsightRedirectCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as InsightsPageTrackHistory
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as Repositories
        participant X as ContentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    box rgb(248, 248, 248) Outside this service
        participant W as AuthService
    end
    User->>C:  POST /api/v1/nonhosted-insights
    C->>H:  HandleAsync(command)
    rect rgb(213, 230, 252)
        H->>R:  InsightRepository.GetByHashIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT WPPosts, InsightImages, InsightElements, InsightElementTypes, InsightTags
    end
    H->>D:  InsightsPageTrackHistory.Create(token)
    rect rgb(214, 240, 214)
        H->>R:  InsightsPageTrackHistoryRepository.AddAsync
        R->>X:  Add, SaveChangesAsync
        X->>DB:  INSERT InsightsPageTrackHistory
    end
    H->>W:  GET /api/v1/configuration/{id} (site address)
    H-->>C:  result
    C-->>User:  HTTP response
```

## Check a redirect token

A query that also writes, which breaks the CQRS split.

Database work:  UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as InsightController
    end
    box rgb(253, 240, 228) Application
        participant H as CheckInsightPageTokenQueryHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as InsightsPageTrackHistory
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as InsightsPageTrackHistoryRepository
        participant X as ContentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    User->>C:  POST /api/v1/check-insights-page
    C->>H:  HandleAsync(query)
    H->>R:  GetByTokenAsync
    R->>X:  LINQ query
    X->>DB:  SELECT InsightsPageTrackHistory
    opt token found
        H->>D:  MarkAsUsed()
        rect rgb(255, 236, 196)
            H->>R:  UpdateAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE InsightsPageTrackHistory
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Check access to the insights page

A query that also writes.  For access types 1 and 4 it answers "Requested" but saves nothing (seen in the code, not run).

Database work:  INSERT.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as InsightController
    end
    box rgb(253, 240, 228) Application
        participant H as CheckInsightPageAccessQueryHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as InsightPageAccess
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as InsightPageAccessRepository
        participant X as ContentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    User->>C:  POST /api/v1/insight-page-access
    C->>H:  HandleAsync(query)
    H->>R:  GetDefaultAccessByConfigurationAsync
    R->>X:  LINQ query
    X->>DB:  SELECT InsightPageAccess
    H->>R:  GetByUserIdAsync
    R->>X:  LINQ query
    X->>DB:  SELECT InsightPageAccess
    opt access is requested
        H->>D:  InsightPageAccess.Create(...)
        rect rgb(214, 240, 214)
            H->>R:  AddAsync
            R->>X:  Add, SaveChangesAsync
            X->>DB:  INSERT InsightPageAccess
        end
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Subscribe to the newsletter

Database work:  INSERT.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as NewsletterController
    end
    box rgb(253, 240, 228) Application
        participant H as SubscribeNewsletterCommandHandler
    end
    box rgb(238, 234, 252) Domain
        participant D as Newsletter
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as NewsletterRepository
        participant X as ContentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    User->>C:  POST /api/v1/newsletter/subscribe
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>R:  GetByEmailAsync
    R->>X:  LINQ query
    X->>DB:  SELECT Newsletters (duplicate check)
    H->>D:  Newsletter.Create(email)
    rect rgb(214, 240, 214)
        H->>R:  AddAsync
        R->>X:  Add, SaveChangesAsync
        X->>DB:  INSERT Newsletters
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Send the contact form

No email is sent.

Database work:  INSERT.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as ContactFormController
    end
    box rgb(253, 240, 228) Application
        participant H as SubmitContactFormCommandHandler
        participant G as EmailNotificationService
    end
    box rgb(238, 234, 252) Domain
        participant D as ContactFormSubmission
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as ContactFormSubmissionRepository
        participant X as ContentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    User->>C:  POST /api/v1/contact-form/submit
    C->>H:  HandleAsync(command)
    H->>H:  ValidateAndThrowAsync(command)
    H->>D:  ContactFormSubmission.Create(...)
    rect rgb(214, 240, 214)
        H->>R:  AddAsync
        R->>X:  Add, SaveChangesAsync
        X->>DB:  INSERT ContactFormSubmissions
    end
    H->>G:  SendContactFormNotificationAsync (only writes a log entry)
    H-->>C:  result
    C-->>User:  HTTP response
```

## Share an insight by email

No email is sent.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as InsightController
    end
    box rgb(253, 240, 228) Application
        participant H as ShareInsightEmailCommandHandler
        participant G as EmailNotificationService
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as InsightRepository
        participant X as ContentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    User->>C:  POST /api/v1/insights-sharing-email
    C->>H:  HandleAsync(command)
    rect rgb(213, 230, 252)
        H->>R:  GetByIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT WPPosts, InsightImages, InsightElements, InsightElementTypes, InsightTags
    end
    H->>G:  SendInsightSharingEmailAsync (only writes a log entry)
    H-->>C:  result
    C-->>User:  HTTP response
```

## Get all lookup data

The same work as StaticDataService, on the same tables.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as CommonController
    end
    box rgb(253, 240, 228) Application
        participant H as GetStaticDataQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant Q as IMemoryCache
        participant R as StaticDataRepository
        participant X as ContentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    User->>C:  GET /api/v1/common/static-data
    C->>H:  HandleAsync(query)
    H->>Q:  read the cache
    opt not in the cache
        rect rgb(213, 230, 252)
            Note over R,DB:  Reads 17 tables, one query each, one after another
            H->>R:  Get...Async, 17 calls
            R->>X:  LINQ queries
            X->>DB:  SELECT ExchangeStatus, IndustryRole, BrokerType, InvestorType
            X->>DB:  SELECT SpaceNeeds, Countries, States, Companies
            X->>DB:  SELECT PropertyStatus, BuildingClass, LeaseListingType
            X->>DB:  SELECT RateTimePeriod, PropertyConditions, LeaseCategory
            X->>DB:  SELECT AcquisitionCriteriaType, AcquisitionCriteriaSubType, PreferredModules
        end
        H->>Q:  store the result
    end
    H-->>C:  result
    C-->>User:  HTTP response
```

## Get the criteria of a region

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as CommonController
    end
    box rgb(253, 240, 228) Application
        participant H as GetRegionCriteriaQueryHandler
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as StaticDataRepository
        participant X as ContentServiceDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    User->>C:  POST /api/v1/common/region-criteria
    C->>H:  HandleAsync(query)
    rect rgb(213, 230, 252)
        H->>R:  GetAcquisitionCriteriaTypesWithSubTypesByRegionsAsync
        R->>X:  LINQ query
        X->>DB:  SELECT AcquisitionCriteriaType + AcquisitionCriteriaSubType
    end
    H-->>C:  result
    C-->>User:  HTTP response
```
