namespace SmartParcelApi.Dtos;

public sealed class PointPwRSuggestionDto
{
    public string DestinationCode { get; set; } = default!;
    public int PSD { get; set; }
    public double Distance { get; set; }
}
