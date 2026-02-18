using Microsoft.AspNetCore.Mvc;
using OrlenPaczka.PwR;
using SmartParcelApi.Dtos;
using System.Xml.Linq;

namespace SmartParcelApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SoapLabelController : ControllerBase
{
    // 1) Returns JSON (base64)
    [HttpPost("generate-label-business-pack")]
    public async Task<IActionResult> GenerateLabel([FromBody] GenerateLabelBusinessPackRequestDto dto)
    {
        var client = new WebServicePwRSoapClient(
            WebServicePwRSoapClient.EndpointConfiguration.WebServicePwRSoap);

        var soapRequest = Map(dto);

        var soapResponse = await client.GenerateLabelBusinessPackAsync(soapRequest);

        var bytes = soapResponse?.LabelData ?? Array.Empty<byte>();

        var responseDto = new GenerateLabelBusinessPackResponseDto
        {
            ResultXml = ToXmlString(soapResponse?.GenerateLabelBusinessPackResult),
            LabelDataBase64 = bytes.Length > 0 ? Convert.ToBase64String(bytes) : null,
            LabelBytes = bytes.Length
        };

        return Ok(responseDto);
    }

    // 2) Returns PDF file (application/pdf)
    [HttpPost("generate-label-business-pack/pdf")]
    public async Task<IActionResult> GenerateLabelPdf([FromBody] GenerateLabelBusinessPackRequestDto dto)
    {
        var client = new WebServicePwRSoapClient(
            WebServicePwRSoapClient.EndpointConfiguration.WebServicePwRSoap);

        var soapRequest = Map(dto);
        var soapResponse = await client.GenerateLabelBusinessPackAsync(soapRequest);

        var bytes = soapResponse?.LabelData ?? Array.Empty<byte>();
        if (bytes.Length == 0)
            return BadRequest(new { message = "LabelData is empty." });

        return File(bytes, "application/pdf", "label.pdf");
    }

    private static GenerateLabelBusinessPackRequest Map(GenerateLabelBusinessPackRequestDto dto)
        => new GenerateLabelBusinessPackRequest
        {
            PartnerID = dto.PartnerID,
            PartnerKey = dto.PartnerKey,
            DestinationCode = dto.DestinationCode,
            AlternativeDestinationCode = dto.AlternativeDestinationCode ?? "",
            BoxSize = dto.BoxSize ?? "",
            PackValue = dto.PackValue ?? "",
            CashOnDelivery = dto.CashOnDelivery ?? "",
            AmountCashOnDelivery = dto.AmountCashOnDelivery ?? "",
            Insurance = dto.Insurance ?? "",
            EMail = dto.EMail ?? "",
            FirstName = dto.FirstName ?? "",
            LastName = dto.LastName ?? "",
            CompanyName = dto.CompanyName ?? "",
            StreetName = dto.StreetName ?? "",
            BuildingNumber = dto.BuildingNumber ?? "",
            FlatNumber = dto.FlatNumber ?? "",
            City = dto.City ?? "",
            PostCode = dto.PostCode ?? "",
            PhoneNumber = dto.PhoneNumber ?? "",
            SenderEMail = dto.SenderEMail ?? "",
            SenderFirstName = dto.SenderFirstName ?? "",
            SenderLastName = dto.SenderLastName ?? "",
            SenderCompanyName = dto.SenderCompanyName ?? "",
            SenderStreetName = dto.SenderStreetName ?? "",
            SenderBuildingNumber = dto.SenderBuildingNumber ?? "",
            SenderFlatNumber = dto.SenderFlatNumber ?? "",
            SenderCity = dto.SenderCity ?? "",
            SenderPostCode = dto.SenderPostCode ?? "",
            SenderPhoneNumber = dto.SenderPhoneNumber ?? "",
            SenderOrders = dto.SenderOrders ?? "",
            ReturnDestinationCode = dto.ReturnDestinationCode ?? "",
            ReturnEMail = dto.ReturnEMail ?? "",
            ReturnFirstName = dto.ReturnFirstName ?? "",
            ReturnLastName = dto.ReturnLastName ?? "",
            ReturnCompanyName = dto.ReturnCompanyName ?? "",
            ReturnStreetName = dto.ReturnStreetName ?? "",
            ReturnBuildingNumber = dto.ReturnBuildingNumber ?? "",
            ReturnFlatNumber = dto.ReturnFlatNumber ?? "",
            ReturnCity = dto.ReturnCity ?? "",
            ReturnPostCode = dto.ReturnPostCode ?? "",
            ReturnPhoneNumber = dto.ReturnPhoneNumber ?? "",
            ReturnPack = dto.ReturnPack ?? "",
            TransferDescription = dto.TransferDescription ?? "",
            PrintAdress = dto.PrintAdress ?? "",
            ReturnAvailable = dto.ReturnAvailable ?? "",
            ReturnQuantity = dto.ReturnQuantity ?? "",
            PrintType = dto.PrintType ?? ""
        };

    private static string? ToXmlString(ArrayOfXElement? arr)
    {
        try
        {
            var elements = arr?.Nodes;
            if (elements == null) return null;

            return new XElement("Result", elements.Cast<XElement>()).ToString(SaveOptions.DisableFormatting);
        }
        catch
        {
            return null;
        }
    }
}
