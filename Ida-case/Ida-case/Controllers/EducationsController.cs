using Ida_case.Models.Internal.Response.Education;
using Ida_case.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ida_case.Controllers;

[ApiController]
[Route("api/v1/educations")]
public class EducationController(IEducationService service) : ControllerBase
{
    [HttpGet("institutions/{id:guid}/overview")]
    public async Task<ActionResult<InstitutionOverviewResponse>>
        GetOverview(
            Guid id,
            CancellationToken ct,
            [FromQuery] bool isStudent = true)
    {
        var result = await service.GetOverview(id, isStudent, ct);

        if (result is null)
        {
            return NotFound();
        }
        
        return Ok(result);
    }
}