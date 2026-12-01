namespace Ida_case.Models.Internal.Response.Education;

public class EducationLevelResponse
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public List<SpecializationResponse>  Specializations { get; set; }
    
    public int SpecializationCount => Specializations.Count;
}