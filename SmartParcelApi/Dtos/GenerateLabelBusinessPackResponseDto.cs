namespace SmartParcelApi.Dtos;

public sealed class GenerateLabelBusinessPackResponseDto
{
    public string? ResultXml { get; set; }          // raw XML with ArrayOfXElement
    public string? LabelDataBase64 { get; set; }    // PDF/label as base64
    public int LabelBytes { get; set; }             // for control
}
