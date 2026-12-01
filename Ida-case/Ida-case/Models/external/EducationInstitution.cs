namespace Ida_case.Models.external;

public class EducationInstitution
{
    public string Id { get; set; }
    public string? Name { get; set; }
    public bool ShowOnStudentEnrollment { get; set; }
    public bool ShowOnGraduateEnrollment { get; set; }
    public List<EducationType>?  EducationLevels { get; set; }
    public List<EducationType>? EducationLevelsForGraduateEnrollment { get; set; }
    public List<EducationType>? EducationLevelsForStudentEnrollment { get; set; }
    public List<string>? SpecialtiesIds { get; set; }
}