using System.Net;
using System.Text.Json;
using Ida_case.Models.external;

namespace Ida_case.Repository;

public class UiDataRepository(HttpClient httpClient)
    : IUiDataRepository
{
    public Task<List<CompanyDto>> GetCompanies(
        string query,
        CompanyAssociation companyAssociation,
        CancellationToken ct = default)
        => GetList(
            $"api/companies?q={Uri.EscapeDataString(query)}" +
            $"&companyAssociation={companyAssociation}", ct);

    public async Task<CompanyDto?> GetCompany(
        Guid companyId,
        CancellationToken ct = default)
    {
        using var response = await httpClient.GetAsync(
            $"api/companies/{companyId}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<CompanyDto>(cancellationToken: ct);
    }

    public Task<List<CompanyDto>> GetCompanyByParentCompany(
        Guid parentCompanyId,
        CancellationToken ct = default)
        => GetList(
            $"api/companies/byparentcompany?id={parentCompanyId}", ct);

    public Task<List<CountryDto>> GetCountries(CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<List<EducationInstitution>> GetEducationInstitutions(bool isStudent, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<List<EducationInstitution>> GetEducationInstitutionsByType(bool isStudent, string typeId, string culture, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<List<EducationSpecialization>> GetEducationInstitutionsByInstituteAndLevel(string instituteId, string levelId, bool isStudent,
        bool hasPhdEducation, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<List<EducationSpecialization>> GetSpecializationsByType(string instituteId, bool isStudent, string typeId, string culture,
        CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<List<EducationType>> GetEducationTypes(CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<List<EducationLevel>> GetEducationLevels(CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    private async Task<List<CompanyDto>> GetList(
        string path, CancellationToken ct)
        => await httpClient.GetFromJsonAsync<List<CompanyDto>>(path, ct)
           ?? throw new JsonException("Empty upstream response.");
}