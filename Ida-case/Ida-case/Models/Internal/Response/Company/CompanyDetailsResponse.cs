
namespace Ida_case.Models.Internal.Response.Company;

public class CompanyDetailsResponse(CompanyResponse Company, IReadOnlyList<CompanyResponse> Subsidiaries)
{
    public int SubsidiaryCount => Subsidiaries.Count;
}