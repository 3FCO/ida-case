using Ida_case.Models.external;

namespace Ida_case.Repository;

public interface IUiDataRepository
{
    Task<List<CompanyDto>> GetCompanies(string query, CompanyAssociation companyAssociation, CancellationToken ct = default);
    Task<CompanyDto?> GetCompany(Guid companyId, CancellationToken ct = default);
    Task<List<CompanyDto>> GetCompanyByParentCompany(Guid parentCompanyId, CancellationToken ct = default);
    
    Task<List<CountryDto>> GetCountries(CancellationToken ct = default);
    
    Task<List<EducationInstitution>> GetEducationInstitutions(bool isStudent, CancellationToken ct = default);
    Task<List<EducationInstitution>> GetEducationInstitutionsByType(bool isStudent, string typeId, string culture, CancellationToken ct = default);
    Task<List<EducationSpecialization>> GetEducationInstitutionsByInstituteAndLevel(string instituteId, string levelId, bool isStudent, bool hasPhdEducation, CancellationToken ct = default);
    Task<List<EducationSpecialization>> GetSpecializationsByType(string instituteId, bool isStudent, string typeId, string culture, CancellationToken ct = default);
    Task<List<EducationType>> GetEducationTypes(CancellationToken ct = default);
    Task<List<EducationLevel>> GetEducationLevels(CancellationToken ct = default);
    
}