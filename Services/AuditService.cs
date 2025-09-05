using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

public class AuditService : IAuditService
{
    private readonly IAuditRepository _repo;
    private readonly ILogger<AuditService> _logger;

    public AuditService(IAuditRepository repo, ILogger<AuditService> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<AuditEntry> CreateAuditAsync(AuditRequest request)
    {
        try
        {
            _logger.LogInformation("Starting audit creation for entity: {EntityName}, User: {UserId}", request.EntityName, request.UserId);

            if (request.Before == null && request.After == null)
            {
                _logger.LogWarning("Both Before and After are null for entity: {EntityName}", request.EntityName);
                throw new ArgumentException("Both Before and After cannot be null.");
            }

            var entry = new AuditEntry
            {
                Action = DetermineAction(request.Before, request.After),
                EntityName = request.EntityName,
                EntityId = request.EntityId,
                UserId = string.IsNullOrWhiteSpace(request.UserId) ? "system" : request.UserId,
                TimestampUtc = DateTime.UtcNow
            };

            if (entry.Action == AuditAction.Created)
            {
                entry.Changes = CompareObjects(null, request.After);
            }
            else if (entry.Action == AuditAction.Deleted)
            {
                entry.Changes = CompareObjects(request.Before, null);
            }
            else // Updated
            {
                entry.Changes = CompareObjects(request.Before, request.After);
            }

            await _repo.SaveAsync(entry);
            _logger.LogInformation("Audit entry created and saved. ID: {Id}, Action: {Action}", entry.Id, entry.Action);
            return entry;
        }
        catch (ArgumentException ex)
        {
            _logger.LogError(ex, "Invalid audit request for entity: {EntityName}", request.EntityName);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during audit creation for entity: {EntityName}", request.EntityName);
            throw;
        }
    }

    private static AuditAction DetermineAction(object? before, object? after)
    {
        return (before == null && after != null) ? AuditAction.Created
             : (before != null && after == null) ? AuditAction.Deleted
             : AuditAction.Updated;
    }

    private static List<AuditChange> CompareObjects(object? before, object? after)
    {
        var changes = new List<AuditChange>();
        try
        {
            if (before == null && after != null)
            {
                foreach (var kv in JsonConvert.DeserializeObject<Dictionary<string, string>>(after.ToString()))
                {
                    changes.Add(new AuditChange
                    {
                        Column = kv.Key,
                        OldValue = null,
                        NewValue = kv.Value
                    });
                }
                return changes;
            }

            if (before != null && after == null)
            {
                foreach (var kv in JsonConvert.DeserializeObject<Dictionary<string, string>>(before.ToString()))
                {
                    changes.Add(new AuditChange
                    {
                        Column = kv.Key,
                        OldValue = kv.Value,
                        NewValue = null
                    });
                }
                return changes;
            }

            var beforeDict = JsonConvert.DeserializeObject<Dictionary<string, string>>(before.ToString());
            var afterDict = JsonConvert.DeserializeObject<Dictionary<string, string>>(after.ToString());

            foreach (var key in beforeDict.Keys.Union(afterDict.Keys))
            {
                beforeDict.TryGetValue(key, out var oldValue);
                afterDict.TryGetValue(key, out var newValue);

                if (oldValue != newValue)
                {
                    changes.Add(new AuditChange
                    {
                        Column = key,
                        OldValue = oldValue,
                        NewValue = newValue
                    });
                }
            }
        }
        catch (Exception ex)
        {
            
            throw new Exception("Error comparing objects for audit changes.", ex);
        }
        return changes;
    }

}
