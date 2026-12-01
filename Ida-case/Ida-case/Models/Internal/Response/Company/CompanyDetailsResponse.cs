
namespace Ida_case.Models.Internal.Response.Company;

public class CompanyDetailsResponse(CompanyResponse Company, IReadOnlyList<CompanyResponse> subsidiaries)
{
    public int SubsidiaryCount => subsidiaries.Count;
    
    public int MunicipalCount => subsidiaries.Count(
        x => x.NegotiationCounterpartIsMunicipal);

    public int RegionalCount => subsidiaries.Count(
        x => x.NegotiationCounterpartIsRegional);

    public int StateCount => subsidiaries.Count(
        x => x.NegotiationCounterpartIsState);
}