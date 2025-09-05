using System;
using System.Collections.Generic;

public enum AuditAction
{
    Created,
    Updated,
    Deleted
}

public class AuditEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public AuditAction Action { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string UserId { get; set; } = "system";
    public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;
    public List<AuditChange> Changes { get; set; } = new List<AuditChange>();
}

public class AuditChange
{
    public string Column { get; set; } = string.Empty;
    public object? OldValue { get; set; }
    public object? NewValue { get; set; }
}
