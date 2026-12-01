namespace Ida_case.Models.external;

public class CompanyDto
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string ParentCompanyId { get; set; }
    public string CompanyName { get; set; }
    public string address { get; set; }
    public bool NegotiationCounterpartIsMunicipal { get; set; }
    public bool NegotiationCounterpartIsRegional  { get; set; }
    public bool NegotiationCounterpartIsState { get; set; }
}