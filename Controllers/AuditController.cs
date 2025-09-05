using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuditController : ControllerBase
{
    private readonly IAuditService _auditService;

    public AuditController(IAuditService auditService)
    {
        _auditService = auditService;
    }

    // POST api/audit
    [HttpPost]
    public async Task<ActionResult<AuditResponse>> Post([FromBody] AuditRequest request)
    {
        var entry = await _auditService.CreateAuditAsync(request);
        return Ok(new AuditResponse { Entry = entry });
    }

    // GET api/audit
    [HttpGet]
    public async Task<ActionResult> GetAll([FromServices] IAuditRepository repo)
    {
        var items = await repo.GetAllAsync();
        return Ok(items);
    }
}
