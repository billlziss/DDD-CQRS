# Sequence diagrams:  UserDirectoryService

Green = INSERT, amber = UPDATE, red = DELETE, blue = a read that uses more than one table.  Simple single-table reads are left out.

## List the agents of a site

Read only.  No Domain layer and no handler:  the controller calls the query repository.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AgentsController
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as AgentQueryRepository
        participant X as UserDirectoryDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  GET /api/v1/agents
    rect rgb(213, 230, 252)
        C->>R:  GetByConfigurationIdAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Users JOIN UserContactMapping LEFT JOIN UserAddressDetails
    end
    C->>C:  VisibleTo(user) hides contact details
    C-->>User:  HTTP response
```

## Find an agent by username

Read only.  No Domain layer and no handler:  the controller calls the query repository.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AgentsController
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as AgentQueryRepository
        participant X as UserDirectoryDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  GET /api/v1/agents/by-username/{username}
    rect rgb(213, 230, 252)
        C->>R:  GetByUsernameAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Users JOIN UserContactMapping LEFT JOIN UserAddressDetails
    end
    C->>C:  VisibleTo(user) hides contact details
    C-->>User:  HTTP response
```

## Get agents by ID

Read only.  No Domain layer and no handler:  the controller calls the query repository.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AgentsController
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as AgentQueryRepository
        participant X as UserDirectoryDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  POST /api/v1/agents/by-ids
    rect rgb(213, 230, 252)
        C->>R:  GetByIdsAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Users LEFT JOIN UserAddressDetails
    end
    C->>C:  VisibleTo(user) hides contact details
    C-->>User:  HTTP response
```

## List agents for a child site

Read only.

Database work:  multi-table read.

```mermaid
sequenceDiagram
    autonumber
    actor User as Client
    box rgb(240, 240, 244) API
        participant C as AgentsController
    end
    box rgb(232, 244, 233) Infrastructure
        participant R as AgentQueryRepository
        participant X as UserDirectoryDbContext
    end
    box rgb(226, 233, 240) Database
        participant DB as Identity database
    end
    User->>C:  GET /api/v1/agents/child-site
    rect rgb(213, 230, 252)
        C->>R:  GetByChildSiteAsync
        R->>X:  LINQ query
        X->>DB:  SELECT Users JOIN UserContactMapping LEFT JOIN UserAddressDetails
    end
    opt super admins needed too
        rect rgb(213, 230, 252)
            X->>DB:  SELECT Users JOIN UserContactMapping LEFT JOIN UserAddressDetails
        end
    end
    C->>C:  VisibleTo(user) hides contact details
    C-->>User:  HTTP response
```
