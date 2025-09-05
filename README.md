# AuditTrailApi

Reference .NET 7 Web API that accepts `before` and `after` JSON objects and produces an audit entry
describing created/updated/deleted fields.

## Run locally

Prerequisites:
- .NET 7 SDK installed: https://dotnet.microsoft.com/en-us/download/dotnet/7.0

Steps:
1. Extract the zip and open a terminal in the project root.
2. `dotnet restore`
3. `dotnet run`
4. Open `https://localhost:5001/swagger` (or the address printed) and test `POST /api/audit`.

Example payloads:

- Created:
```json
{
  "before": null,
  "after": { "Id": 1, "Name": "Alice", "Department": "Finance" },
  "entityName": "Employee",
  "entityId": "1",
  "userId": "sahil"
}
```

- Updated:
```json
{
  "before": { "Id": 1, "Name": "Alice", "Department": "Finance" },
  "after": { "Id": 1, "Name": "Alicia", "Department": "Finance" },
  "entityName": "Employee",
  "entityId": "1",
  "userId": "sahil"
}
```

- Deleted:
```json
{
  "before": { "Id": 1, "Name": "Alicia", "Department": "Finance" },
  "after": null,
  "entityName": "Employee",
  "entityId": "1",
  "userId": "sahil"
}
```
