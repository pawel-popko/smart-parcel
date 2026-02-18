namespace SmartParcelApi.Dtos;

public sealed class GenerateLabelBusinessPackResultDto
{
    public long ShipmentId { get; set; }
    public long ParcelNumber { get; set; }
    public string PdfBase64 { get; set; } = default!;
}
