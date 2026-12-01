using Ida_case.Models.external;
using Ida_case.Models.Internal.Response.Company;
using Ida_case.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ida_case.Controllers;

[ApiController]
[Route("api/v1/companies")]
public class CompanyController(ICompanyService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CompanyResponse>>> GetCompanies(
        [FromQuery] string q, CancellationToken ct,
        [FromQuery] CompanyAssociation companyAssociation = CompanyAssociation.ALL)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return BadRequest(new ProblemDetails { Title = "Search query must be not empty", Status = 400 });
        }

        return Ok(await service.GetCompanies(q, companyAssociation, ct));
    }

    [HttpGet("{companyId:guid}")]
    public async Task<ActionResult<CompanyDetailsResponse>> GetCompany(Guid companyId, CancellationToken ct)
    {
        if (companyId == Guid.Empty)
            return BadRequest(new ProblemDetails { Title = "Company ID must not be empty.", Status = 400 });

        var result = await service.GetCompanyById(companyId, ct);
        if (result is null)
        {
            return NotFound();
        }

        return Ok(result);
    }
}