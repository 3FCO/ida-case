using Ida_case.Models.external;

namespace Ida_case.Repository;

public class UiDataRepository : IUiDataRepository
{
    public Task<CompanyDto[]> GetCompanies(string query, CompanyAssociation companyAssociation)
    {
        throw new NotImplementedException();
    }

    public Task<CompanyDto> GetCompany(Guid companyId)
    {
        throw new NotImplementedException();
    }

    public Task<CompanyDto> GetCompanyByParentCompany(Guid parentCompanyId)
    {
        throw new NotImplementedException();
    }

    public Task<CountryDto[]> GetCountries()
    {
        throw new NotImplementedException();
    }

    public Task<EducationInstitution[]?> GetEducationInstitutions(bool isStudent)
    {
        throw new NotImplementedException();
    }

    public Task<EducationInstitution[]?> GetEducationInstitutionsByType(bool isStudent, string typeId, string culture)
    {
        throw new NotImplementedException();
    }

    public Task<EducationSpecialization[]?> GetEducationInstitutionsByInstituteAndLevel(string instituteId, string levelId, bool isStudent,
        bool hasPhdEducation)
    {
        throw new NotImplementedException();
    }

    public Task<EducationSpecialization[]?> GetSpecializationsByType(string instituteId, bool isStudent, string typeId, string culture)
    {
        throw new NotImplementedException();
    }

    public Task<EducationType[]?> GetEducationTypes()
    {
        throw new NotImplementedException();
    }

    public Task<EducationLevel[]?> GetEducationLevels()
    {
        throw new NotImplementedException();
    }
}