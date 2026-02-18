using System.ComponentModel.DataAnnotations;

namespace SmartParcelApi.Dtos;

public sealed class GenerateLabelBusinessPackRequestDto
{
    [Required, MinLength(1)]
    public string PartnerID { get; set; } = default!;

    [Required, MinLength(1)]
    public string PartnerKey { get; set; } = default!;

    [Required, MinLength(1)]
    public string DestinationCode { get; set; } = default!;

    public string? AlternativeDestinationCode { get; set; }
    public string? BoxSize { get; set; }
    public string? PackValue { get; set; }
    public string? CashOnDelivery { get; set; }
    public string? AmountCashOnDelivery { get; set; }
    public string? Insurance { get; set; }

    public string? EMail { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? CompanyName { get; set; }
    public string? StreetName { get; set; }
    public string? BuildingNumber { get; set; }
    public string? FlatNumber { get; set; }
    public string? City { get; set; }
    public string? PostCode { get; set; }
    public string? PhoneNumber { get; set; }

    public string? SenderEMail { get; set; }
    public string? SenderFirstName { get; set; }
    public string? SenderLastName { get; set; }
    public string? SenderCompanyName { get; set; }
    public string? SenderStreetName { get; set; }
    public string? SenderBuildingNumber { get; set; }
    public string? SenderFlatNumber { get; set; }
    public string? SenderCity { get; set; }
    public string? SenderPostCode { get; set; }
    public string? SenderPhoneNumber { get; set; }
    public string? SenderOrders { get; set; }

    public string? ReturnDestinationCode { get; set; }
    public string? ReturnEMail { get; set; }
    public string? ReturnFirstName { get; set; }
    public string? ReturnLastName { get; set; }
    public string? ReturnCompanyName { get; set; }
    public string? ReturnStreetName { get; set; }
    public string? ReturnBuildingNumber { get; set; }
    public string? ReturnFlatNumber { get; set; }
    public string? ReturnCity { get; set; }
    public string? ReturnPostCode { get; set; }
    public string? ReturnPhoneNumber { get; set; }
    public string? ReturnPack { get; set; }

    public string? TransferDescription { get; set; }
    public string? PrintAdress { get; set; }
    public string? ReturnAvailable { get; set; }
    public string? ReturnQuantity { get; set; }
    public string? PrintType { get; set; }
}
