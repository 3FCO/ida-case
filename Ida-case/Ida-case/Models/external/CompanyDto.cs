namespace Ida_case.Models.external;

public class CompanyDto
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public Guid? ParentCompanyId { get; set; }
    public string? CompanyName { get; set; }
    public string? Address { get; set; }
    public bool NegotiationCounterpartIsMunicipal { get; set; }
    public bool NegotiationCounterpartIsRegional { get; set; }
    public bool NegotiationCounterpartIsState { get; set; }
}