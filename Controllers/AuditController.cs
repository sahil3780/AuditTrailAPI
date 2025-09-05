using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

[ApiController]
[Route("api/[controller]")]
public class AuditController : ControllerBase
{
    private readonly IAuditService _auditService;
    private readonly ILogger<AuditController> _logger;

    public AuditController(IAuditService auditService, ILogger<AuditController> logger)
    {
        _auditService = auditService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<AuditEntry>> Post([FromBody] AuditRequest request)
    {
        try
        {
            _logger.LogInformation("Received audit request for entity: {EntityName}", request.EntityName);
            var entry = await _auditService.CreateAuditAsync(request);
            _logger.LogInformation("Audit entry created with ID: {Id}", entry.Id);
            return Ok(entry);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating audit entry for entity: {EntityName}", request.EntityName);
            return StatusCode(500, "An error occurred while processing the request.");
        }
    }
}