# Sequence diagrams:  ConfigurationService

Green = INSERT, amber = UPDATE, red = DELETE, blue = a read that uses more than one table.  Simple single-table reads are left out.

## Activate a site

The database login may update only these two columns.

Database work:  UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as ConfigurationsController
    end
    box rgb(253, 240, 228) Application
        participant H as ConfigurationCommandService
    end
    box rgb(238, 234, 252) Domain
        participant D as Configuration
    end
    box rgb(232, 244, 233) Infrastructure
        participant Q as IMemoryCache
        participant R as ConfigurationRepository
        participant X as ConfigurationDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  POST /api/v1/configurations/activation
    C->>H:  ActivateAsync(...)
    H->>R:  GetByActivationKeyAndSiteUrlAsync
    R->>X:  LINQ query
    X->>DB:  SELECT Configurations
    H->>D:  CanBeUsed
    H->>D:  UpdateActiveDate()
    rect rgb(255, 236, 196)
        H->>R:  SaveActiveDateAsync
        R->>X:  SaveChangesAsync
        X->>DB:  UPDATE Configurations (only ActiveDate, UpdatedDate)
    end
    H->>Q:  Remove 3 cached entries
    H-->>C:  result
    C-->>User:  HTTP response
```

## Record page activity

Always answers success, also when the site is unknown.

Database work:  UPDATE.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as ConfigurationsController
    end
    box rgb(253, 240, 228) Application
        participant H as ConfigurationCommandService
    end
    box rgb(238, 234, 252) Domain
        participant D as Configuration
    end
    box rgb(232, 244, 233) Infrastructure
        participant Q as IMemoryCache
        participant R as ConfigurationRepository
        participant X as ConfigurationDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  POST /api/v1/pages
    C->>H:  AddPageAsync(...)
    H->>R:  GetByActivationKeyAsync
    R->>X:  LINQ query
    X->>DB:  SELECT Configurations
    opt active date is older than 5 minutes
        H->>D:  UpdateActiveDate()
        rect rgb(255, 236, 196)
            H->>R:  SaveActiveDateAsync
            R->>X:  SaveChangesAsync
            X->>DB:  UPDATE Configurations (only ActiveDate, UpdatedDate)
        end
    end
    H-->>C:  success
    C-->>User:  HTTP response
```
