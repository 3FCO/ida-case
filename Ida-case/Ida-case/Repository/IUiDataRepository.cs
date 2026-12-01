using Ida_case.Models.external;

namespace Ida_case.Repository;

public interface IUiDataRepository
{
    Task<CompanyDto[]> GetCompanies(string query, CompanyAssociation companyAssociation);
    Task<CompanyDto> GetCompany(Guid companyId);
    Task<CompanyDto> GetCompanyByParentCompany(Guid parentCompanyId);
    
    Task<CountryDto[]> GetCountries();
    
    Task<EducationInstitution[]?> GetEducationInstitutions(bool isStudent);
    Task<EducationInstitution[]?> GetEducationInstitutionsByType(bool isStudent, string typeId, string culture);
    Task<EducationSpecialization[]?> GetEducationInstitutionsByInstituteAndLevel(string instituteId, string levelId, bool isStudent, bool hasPhdEducation);
    Task<EducationSpecialization[]?> GetSpecializationsByType(string instituteId, bool isStudent, string typeId, string culture);
    Task<EducationType[]?> GetEducationTypes();
    Task<EducationLevel[]?> GetEducationLevels();
    
}