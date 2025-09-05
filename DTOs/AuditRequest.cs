public class AuditRequest
{
    public object? Before { get; set; }
    public object? After { get; set; }

    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string UserId { get; set; } = "system";
}

public class AuditResponse
{
    public AuditEntry Entry { get; set; } = new AuditEntry();
}
