namespace Ida_case.Models.Internal.Response.Company;

public class CompanyResponse
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public string? Address { get; set; }
    public Guid? ParentCompanyId { get; set; }
    public bool NegotiationCounterpartIsMunicipal { get; set; }
    public bool NegotiationCounterpartIsRegional { get; set; }
    public bool NegotiationCounterpartIsState { get; set; }
};
