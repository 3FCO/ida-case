namespace Ida_case.Models.external;

public class EducationSpecialization
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public Guid LevelId { get; set; }
    public bool ShowOnCandidateEnrollment  { get; set; }
    public bool ShowOnStudentEnrollment  { get; set; }
    public int? Duration  { get; set; }
    public string? GeneralEducationType  { get; set; }
    public string? SpecificEducationType   { get; set; }
    
}