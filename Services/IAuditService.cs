public interface IAuditService
{
    Task<AuditEntry> CreateAuditAsync(AuditRequest request);
}
