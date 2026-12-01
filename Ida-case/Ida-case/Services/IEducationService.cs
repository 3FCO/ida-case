using Ida_case.Models.Internal.Response.Education;

namespace Ida_case.Services;

public interface IEducationService
{
    public Task<InstitutionOverviewResponse?> GetOverview(Guid institutionId, bool isStudent, CancellationToken ct = default);
}