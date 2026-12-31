using ZissCorp.Shared.Domain;

namespace AuthService.Domain.Events;

/// <summary>
/// Domain event raised when a user successfully logs in.
/// </summary>
public record UserLoggedInEvent : IDomainEvent
{
    public int UserId { get; init; }
    public string Email { get; init; } = string.Empty;
    public string ApiContext { get; init; } = string.Empty;
    public string? Fingerprint { get; init; }
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}

/// <summary>
/// Domain event raised when a user logs out.
/// </summary>
public record UserLoggedOutEvent : IDomainEvent
{
    public int UserId { get; init; }
    public string? ApiContext { get; init; }
    public bool AllSessions { get; init; }
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}

/// <summary>
/// Domain event raised when a user's password is changed.
/// </summary>
public record UserPasswordChangedEvent : IDomainEvent
{
    public int UserId { get; init; }
    public bool WasMigration { get; init; }
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}

/// <summary>
/// Domain event raised when a user's status changes.
/// </summary>
public record UserStatusChangedEvent : IDomainEvent
{
    public int UserId { get; init; }
    public string OldStatus { get; init; } = string.Empty;
    public string NewStatus { get; init; } = string.Empty;
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}

/// <summary>
/// Domain event raised when a refresh token is created.
/// </summary>
public record RefreshTokenCreatedEvent : IDomainEvent
{
    public int TokenId { get; init; }
    public int UserId { get; init; }
    public string ApiContext { get; init; } = string.Empty;
    public DateTime ExpiresAt { get; init; }
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}

/// <summary>
/// Domain event raised when a refresh token is revoked.
/// </summary>
public record RefreshTokenRevokedEvent : IDomainEvent
{
    public int TokenId { get; init; }
    public int UserId { get; init; }
    public string Reason { get; init; } = string.Empty;
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}

/// <summary>
/// Domain event raised when a configuration is activated or deactivated.
/// </summary>
public record ConfigurationStatusChangedEvent : IDomainEvent
{
    public int ConfigurationId { get; init; }
    public bool IsActive { get; init; }
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}

