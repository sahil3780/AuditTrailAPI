using System.Collections.Generic;
using System.Threading.Tasks;

public interface IAuditRepository
{
    Task SaveAsync(AuditEntry entry);
    Task<IEnumerable<AuditEntry>> GetAllAsync();
}
