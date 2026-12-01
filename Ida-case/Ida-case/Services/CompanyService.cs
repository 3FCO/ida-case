using Ida_case.Models.external;
using Ida_case.Models.Internal.Response.Company;
using Ida_case.Repository;

namespace Ida_case.Services;

public class CompanyService(IUiDataRepository repository)
    : ICompanyService
{
    public async Task<List<CompanyResponse>> GetCompanies(
        string query,
        CompanyAssociation companyAssociation,
        CancellationToken ct = default)
    {
        var companies = await repository
            .GetCompanies(query, companyAssociation, ct);

        return companies.Select(Map).ToList();
    }

    public async Task<CompanyDetailsResponse?> GetCompanyById(
        Guid id,
        CancellationToken ct = default)
    {
        var company = await repository.GetCompany(id, ct);

        if (company is null)
            return null;

        var children = await repository
            .GetCompanyByParentCompany(id, ct);

        return new CompanyDetailsResponse(
            Map(company),
            children.Select(Map).ToArray());
    }

    private static CompanyResponse Map(CompanyDto company) => new()
    {
        Id = company.Id,
        Name = company.CompanyName ?? company.Name,
        Address = company.Address,
        ParentCompanyId = company.ParentCompanyId,
        NegotiationCounterpartIsMunicipal =  company.NegotiationCounterpartIsMunicipal,
        NegotiationCounterpartIsRegional =  company.NegotiationCounterpartIsRegional,
        NegotiationCounterpartIsState =   company.NegotiationCounterpartIsState,
    };
}