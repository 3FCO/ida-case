using Ida_case.Models.external;

namespace Ida_case.Repository;

public class UiDataRepository : IUiDataRepository
{
    public Task<CompanyDto[]> GetCompanies()
    {
        throw new NotImplementedException();
    }

    public Task<CompanyDto> GetCompany(string companyId)
    {
        throw new NotImplementedException();
    }

    public Task<CompanyDto> GetCompanyByParentCompany(string parentCompanyId)
    {
        throw new NotImplementedException();
    }

    public Task<CountryDto[]> GetCountries()
    {
        throw new NotImplementedException();
    }
}