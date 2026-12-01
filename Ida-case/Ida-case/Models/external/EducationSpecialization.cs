namespace Ida_case.Models.external;

public class EducationSpecialization
{
    public string Id { get; set; }
    public string? Name { get; set; }
    public string LevelId { get; set; }
    public bool ShowOnCandidateEnrollment  { get; set; }
    public bool ShowOnStudentEnrollment  { get; set; }
    public int? Duration  { get; set; }
    public string? GeneralEducationType  { get; set; }
    public string? SpecificEducationType   { get; set; }
    
}