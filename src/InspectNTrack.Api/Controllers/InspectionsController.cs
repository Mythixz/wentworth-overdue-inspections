using InspectNTrack.Api.Models;
using InspectNTrack.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace InspectNTrack.Api.Controllers;

[ApiController]
[Route("api/inspections")]
public class InspectionsController : ControllerBase
{
    private readonly IInspectionService _service;

    public InspectionsController(IInspectionService service)
    {
        _service = service;
    }

    [HttpGet("overdue")]
    public ActionResult<IEnumerable<OverdueInspection>> GetOverdue(
        [FromQuery] int? siteId,
        [FromQuery] int? minDaysOverdue)
    {
        if (siteId is <= 0)
            return BadRequest("siteId must be a positive integer.");

        if (minDaysOverdue is < 0)
            return BadRequest("minDaysOverdue must be zero or a positive integer.");

        var results = _service.GetOverdueInspections(siteId, minDaysOverdue);
        return Ok(results);
    }
}