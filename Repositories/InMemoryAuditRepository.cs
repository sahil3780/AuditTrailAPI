using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class InMemoryAuditRepository : IAuditRepository
{
    private readonly ConcurrentDictionary<Guid, AuditEntry> _store = new();

    public Task SaveAsync(AuditEntry entry)
    {
        _store[entry.Id] = entry;
        return Task.CompletedTask;
    }

    public Task<IEnumerable<AuditEntry>> GetAllAsync()
    {
        return Task.FromResult(_store.Values.AsEnumerable());
    }
}
