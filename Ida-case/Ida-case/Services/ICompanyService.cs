using Ida_case.Models.external;
using Ida_case.Models.Internal.Response.Company;

namespace Ida_case.Services;

public interface ICompanyService
{
    Task<List<CompanyResponse>> GetCompanies(string query, CompanyAssociation companyAssociation,
        CancellationToken ct = default);

    Task<CompanyDetailsResponse?> GetCompanyById(Guid id, CancellationToken ct = default);
}