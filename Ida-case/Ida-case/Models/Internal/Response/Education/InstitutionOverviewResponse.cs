namespace Ida_case.Models.Internal.Response.Education;

public class InstitutionOverviewResponse
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public List<EducationLevelResponse> EducationLevels { get; set; }
    
    public int TotalSpecializations =>
        EducationLevels.Sum(x => x.SpecializationCount);

    public int LevelCount => EducationLevels.Count;
}