# Sequence diagrams:  StaticDataService

Green = INSERT, amber = UPDATE, red = DELETE, blue = a read that uses more than one table.  Simple single-table reads are left out.

## Get all lookup data

Read only.  An application service, not CQRS.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as CommonController
    end
    box rgb(253, 240, 228) Application
        participant H as StaticDataApplicationService
    end
    box rgb(232, 244, 233) Infrastructure
        participant Q as ICacheService
        participant R as StaticDataRepository
        participant X as StaticDataDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    User->>C:  GET /api/v1/common/static-data
    C->>H:  GetStaticDataAsync()
    H->>Q:  read the cache
    opt not in the cache
        rect rgb(213, 230, 252)
            Note over R,DB:  Reads 17 tables, one query each, one after another
            H->>R:  Get...Async, 17 calls
            R->>X:  new DbContext for each call
            X->>DB:  SELECT ExchangeStatus, IndustryRole, BrokerType, InvestorType
            X->>DB:  SELECT SpaceNeeds, Countries, States, Companies
            X->>DB:  SELECT PropertyStatus, BuildingClass, LeaseListingType
            X->>DB:  SELECT RateTimePeriod, PropertyConditions, LeaseCategory
            X->>DB:  SELECT AcquisitionCriteriaType, AcquisitionCriteriaSubType, PreferredModules
        end
        H->>Q:  store for 24 hours
    end
    H-->>C:  lookup data
    C-->>User:  HTTP response
```

## Get the criteria of a region

Read only.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as CommonController
    end
    box rgb(253, 240, 228) Application
        participant H as StaticDataApplicationService
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as StaticDataRepository
        participant X as StaticDataDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Content database
    end
    User->>C:  POST /api/v1/common/region-criteria
    C->>H:  GetRegionCriteriaAsync(regions)
    rect rgb(213, 230, 252)
        H->>R:  GetAcquisitionCriteriaTypesWithSubTypesByRegionsAsync
        R->>X:  LINQ query
        X->>DB:  SELECT AcquisitionCriteriaType + AcquisitionCriteriaSubType
    end
    H-->>C:  criteria
    C-->>User:  HTTP response
```
