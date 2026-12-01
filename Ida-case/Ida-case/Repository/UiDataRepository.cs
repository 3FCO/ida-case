using System.Net;
using System.Text.Json;
using Ida_case.Models.external;

namespace Ida_case.Repository;

public class UiDataRepository(HttpClient _httpClient)
    : IUiDataRepository
{
    public Task<List<CompanyDto>> GetCompanies(
        string query,
        CompanyAssociation companyAssociation,
        CancellationToken ct = default)
    {
        return GetList(
            $"api/companies?q={Uri.EscapeDataString(query)}" +
            $"&companyAssociation={companyAssociation}", ct);
    } 

    public async Task<CompanyDto?> GetCompany(
        Guid companyId,
        CancellationToken ct = default)
    {
        using var response = await _httpClient.GetAsync(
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

    public async Task<List<EducationInstitution>> GetEducationInstitutions(bool isStudent, CancellationToken ct = default)
    {
        return await _httpClient
                   .GetFromJsonAsync<List<EducationInstitution>>(
                       $"api/educations/institutions?isStudent={isStudent}", ct)
               ?? throw new InvalidDataException("Empty response");
    }

    public Task<List<EducationInstitution>> GetEducationInstitutionsByType(bool isStudent, string typeId, string culture, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<List<EducationSpecialization>> GetEducationInstitutionsByInstituteAndLevel(Guid instituteId, string levelId, bool isStudent,
        bool hasPhdEducation, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public async Task<List<EducationSpecialization>> GetSpecializationsByType(Guid instituteId, bool isStudent,
        CancellationToken ct = default)
    {
        return await _httpClient
                   .GetFromJsonAsync<List<EducationSpecialization>>(
                       $"api/educations/specializationsByType" +
                       $"?institutionId={instituteId}&isStudent={isStudent}", ct)
               ?? throw new InvalidDataException("Empty response");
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
        => await _httpClient.GetFromJsonAsync<List<CompanyDto>>(path, ct)
           ?? throw new JsonException("Empty upstream response.");
}