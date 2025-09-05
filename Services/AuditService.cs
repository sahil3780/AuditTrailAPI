using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

public class AuditService : IAuditService
{
    private readonly IAuditRepository _repo;

    public AuditService(IAuditRepository repo)
    {
        _repo = repo;
    }

    public async Task<AuditEntry> CreateAuditAsync(AuditRequest request)
    {
        if (request.Before == null && request.After == null)
            throw new ArgumentException("Both Before and After cannot be null.");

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
        return entry;
    }

    private static AuditAction DetermineAction(object? before, object? after)
    {
        if (before == null && after != null) return AuditAction.Created;
        if (before != null && after == null) return AuditAction.Deleted;
        return AuditAction.Updated;
    }

    private static List<AuditChange> CompareObjects(object? before, object? after)
    {
        var changes = new List<AuditChange>();

        if (before == null && after != null)
        {
            foreach (var kv in ObjectToDictionary(after))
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
            foreach (var kv in ObjectToDictionary(before))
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

        var beforeDict = ObjectToDictionary(before!);
        var afterDict = ObjectToDictionary(after!);

        var keys = new HashSet<string>(beforeDict.Keys, StringComparer.OrdinalIgnoreCase);
        keys.UnionWith(afterDict.Keys);

        foreach (var key in keys)
        {
            beforeDict.TryGetValue(key, out var bVal);
            afterDict.TryGetValue(key, out var aVal);

            if (AreEqual(bVal, aVal)) continue;

            changes.Add(new AuditChange
            {
                Column = key,
                OldValue = bVal,
                NewValue = aVal
            });
        }

        return changes;
    }

    private static bool AreEqual(object? a, object? b)
    {
        if (a == null && b == null) return true;
        if (a == null || b == null) return false;

        if (a is IEnumerable aEnum && b is IEnumerable bEnum && !(a is string) && !(b is string))
        {
            var aList = aEnum.Cast<object?>().ToList();
            var bList = bEnum.Cast<object?>().ToList();
            if (aList.Count != bList.Count) return false;
            for (int i = 0; i < aList.Count; i++)
            {
                if (!AreEqual(aList[i], bList[i])) return false;
            }
            return true;
        }

        return a.Equals(b);
    }

    private static Dictionary<string, object?> ObjectToDictionary(object obj)
    {
        if (obj is IDictionary<string, object?> dict)
            return new Dictionary<string, object?>(dict, StringComparer.OrdinalIgnoreCase);

        var result = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        var type = obj.GetType();

        if (type.FullName == "System.Text.Json.JsonElement")
        {
            result["Value"] = obj.ToString();
            return result;
        }

        var props = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        foreach (var p in props)
        {
            if (p.GetIndexParameters().Length > 0) continue;
            object? val;
            try { val = p.GetValue(obj); } catch { val = null; }
            result[p.Name] = val;
        }

        var fields = type.GetFields(BindingFlags.Public | BindingFlags.Instance);
        foreach (var f in fields)
        {
            try { result[f.Name] = f.GetValue(obj); } catch { result[f.Name] = null; }
        }

        return result;
    }
}
