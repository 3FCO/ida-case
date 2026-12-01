using Ida_case.Models.Internal.Response.Education;
using Ida_case.Repository;

namespace Ida_case.Services;

public class EducationService(IUiDataRepository _repository) : IEducationService
{
    public async Task<InstitutionOverviewResponse?> GetOverview(Guid institutionId, bool isStudent, CancellationToken ct = default)
    {
        var institutions = await _repository
            .GetEducationInstitutions(isStudent, ct);

        var institution = institutions.FirstOrDefault(
            x => x.Id == institutionId);

        if (institution is null)
            return null;

        var specializations = await _repository
            .GetSpecializationsByType(institutionId, isStudent, ct);

        var levels = specializations
            .GroupBy(x => x.LevelId)
            .Select(group => new EducationLevelResponse
            {
                Id = group.Key,
                Name = institution.EducationLevels?
                    .FirstOrDefault(x => x.Id == group.Key)?.Name,
                Specializations = group.Select(x => new SpecializationResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    Duration = x.Duration
                }).ToList()
            }).ToList();

        return new InstitutionOverviewResponse
        {
            Id = institution.Id,
            Name = institution.Name,
            EducationLevels = levels
        };
    }
}