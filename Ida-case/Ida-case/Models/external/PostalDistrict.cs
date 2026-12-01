namespace Ida_case.Models.external;

public class PostalDistrict
{
    public string Id { get; set; }
    public string? Name { get; set; }
    public string? SearchName  { get; set; }
    public string? ZipCode { get; set; }
    public string? SearchZipCode { get; set; }
    public string? Fullname;
    public string? CityId { get; set; }
    public string? KommuneId { get; set; }
    public string? KredsId { get; set; }
    public string? KredsName  { get; set; }
    public string? CountryId { get; set; }
}