# Class diagrams:  UserDirectoryService

Made from the C# code on main.

## API to database

Not CQRS:  there are no handlers.  The whole service is a read side:  the controller calls a query repository.  There is no Domain layer.

```mermaid
classDiagram
    direction LR
    class AgentsController {
        <<Controller>>
    }
    class IAgentQueryRepository {
        <<interface>>
        +GetByConfigurationIdAsync(int, bool, bool) AgentDto[]
        +GetByChildSiteAsync(int, int, int, bool) tuple
        +GetByUsernameAsync(string) AgentDto
        +GetByIdsAsync(int[]) AgentDto[]
        +GetAdminUserIdsAsync(int) int[]
        +GetRecentlyModifiedUserIdsAsync(int) int[]
    }
    class AgentQueryRepository {
        <<Repository>>
    }
    class UserDirectoryDbContext {
        <<DbContext>>
        +SaveChangesAsync() int
    }
    AgentsController --> IAgentQueryRepository
    IAgentQueryRepository <|.. AgentQueryRepository
    AgentQueryRepository --> UserDirectoryDbContext
    style AgentsController fill:#ececf1,stroke:#6b6b7b,color:#1f1f28
    style IAgentQueryRepository fill:#ffffff,stroke:#8a8a99,color:#1f1f28
    style AgentQueryRepository fill:#e3f1e4,stroke:#3c8743,color:#12330f
    style UserDirectoryDbContext fill:#cfe6d0,stroke:#2c6b33,color:#12330f
```
