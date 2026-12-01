using Ida_case.Models.external;

namespace Ida_case.Repository;

public interface IUiDataRepository
{
    Task<CompanyDto[]> GetCompanies();
    Task<CompanyDto> GetCompany(string companyId);
    Task<CompanyDto> GetCompanyByParentCompany(string parentCompanyId);
    
    Task<CountryDto[]> GetCountries();
}