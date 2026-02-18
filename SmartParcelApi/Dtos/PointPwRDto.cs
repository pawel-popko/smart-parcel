namespace SmartParcelApi.Dtos;

public sealed class PointPwRDto
{
    public string DestinationCode { get; set; } = default!;
    public string StreetName { get; set; } = default!;
    public string BuilingNumber { get; set; } = default!;   // error in original, but we want to keep it for compatibility with the SOAP response
    public string City { get; set; } = default!;
    public string District { get; set; } = default!;
    public string Latitude { get; set; } = default!;
    public string Longitude { get; set; } = default!;
    public string Province { get; set; } = default!;
    public bool CashOnDelivery { get; set; }
    public string OpeningHours { get; set; } = default!;
    public string Location { get; set; } = default!;
    public int PSD { get; set; }
    public string PointType { get; set; } = default!;
    public bool Filled { get; set; }
    public string BuildingNumber { get; set; } = default!;
    public bool Available { get; set; }
    public string ZipCode { get; set; } = default!;
    public List<PointPwRSuggestionDto> Suggestions { get; set; } = new();
}
