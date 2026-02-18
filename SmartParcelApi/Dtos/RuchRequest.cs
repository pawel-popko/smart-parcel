using System.ComponentModel.DataAnnotations;

namespace SmartParcelApi.Dtos;

public sealed class RuchRequest
{
    [Required]
    [MinLength(1)]
    public string PartnerId { get; set; } = default!;

    [Required]
    [MinLength(1)]
    public string PartnerKey { get; set; } = default!;

    public string? City { get; set; }

    [Range(1, 200)]
    public int Limit { get; set; } = 20;
}
