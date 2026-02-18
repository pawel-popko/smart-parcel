using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SmartParcelApi.Data;
using SmartParcelApi.Dtos;

namespace SmartParcelApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FakeLabelController : ControllerBase
{
    private readonly ParcelDbContext _db;

    public FakeLabelController(ParcelDbContext db) => _db = db;

    [HttpPost("generate-label-business-pack")]
    public async Task<ActionResult<GenerateLabelBusinessPackResultDto>> GenerateLabelBusinessPack(
        [FromBody] GenerateLabelBusinessPackRequestDto request)
    {
        // 1) Output parameters
        var shipmentIdParam = new SqlParameter("@ShipmentId", System.Data.SqlDbType.BigInt)
        {
            Direction = System.Data.ParameterDirection.Output
        };

        var parcelNumberParam = new SqlParameter("@ParcelNumber", System.Data.SqlDbType.BigInt)
        {
            Direction = System.Data.ParameterDirection.Output
        };

        // 2) Input parameters
        var parameters = new List<SqlParameter>
        {
            new("@PartnerId", request.PartnerID),
            new("@PartnerKey", request.PartnerKey),

            new("@DestinationCode", request.DestinationCode),
            new("@AlternativeDestinationCode", (object?)request.AlternativeDestinationCode ?? DBNull.Value),

            new("@BoxSize", (object?)request.BoxSize ?? DBNull.Value),
            new("@PackValue", (object?)request.PackValue ?? DBNull.Value),
            new("@CashOnDelivery", (object?)request.CashOnDelivery ?? DBNull.Value),
            new("@AmountCashOnDelivery", (object?)request.AmountCashOnDelivery ?? DBNull.Value),
            new("@Insurance", (object?)request.Insurance ?? DBNull.Value),

            // Receiver
            new("@ReceiverEmail", (object?)request.EMail ?? DBNull.Value),
            new("@ReceiverFirstName", (object?)request.FirstName ?? DBNull.Value),
            new("@ReceiverLastName", (object?)request.LastName ?? DBNull.Value),
            new("@ReceiverCompanyName", (object?)request.CompanyName ?? DBNull.Value),
            new("@ReceiverStreetName", (object?)request.StreetName ?? DBNull.Value),
            new("@ReceiverBuildingNumber", (object?)request.BuildingNumber ?? DBNull.Value),
            new("@ReceiverFlatNumber", (object?)request.FlatNumber ?? DBNull.Value),
            new("@ReceiverCity", (object?)request.City ?? DBNull.Value),
            new("@ReceiverPostCode", (object?)request.PostCode ?? DBNull.Value),
            new("@ReceiverPhoneNumber", (object?)request.PhoneNumber ?? DBNull.Value),

            // Sender
            new("@SenderEmail", (object?)request.SenderEMail ?? DBNull.Value),
            new("@SenderFirstName", (object?)request.SenderFirstName ?? DBNull.Value),
            new("@SenderLastName", (object?)request.SenderLastName ?? DBNull.Value),
            new("@SenderCompanyName", (object?)request.SenderCompanyName ?? DBNull.Value),
            new("@SenderStreetName", (object?)request.SenderStreetName ?? DBNull.Value),
            new("@SenderBuildingNumber", (object?)request.SenderBuildingNumber ?? DBNull.Value),
            new("@SenderFlatNumber", (object?)request.SenderFlatNumber ?? DBNull.Value),
            new("@SenderCity", (object?)request.SenderCity ?? DBNull.Value),
            new("@SenderPostCode", (object?)request.SenderPostCode ?? DBNull.Value),
            new("@SenderPhoneNumber", (object?)request.SenderPhoneNumber ?? DBNull.Value),
            new("@SenderOrders", (object?)request.SenderOrders ?? DBNull.Value),

            // Return
            new("@ReturnDestinationCode", (object?)request.ReturnDestinationCode ?? DBNull.Value),
            new("@ReturnEmail", (object?)request.ReturnEMail ?? DBNull.Value),
            new("@ReturnFirstName", (object?)request.ReturnFirstName ?? DBNull.Value),
            new("@ReturnLastName", (object?)request.ReturnLastName ?? DBNull.Value),
            new("@ReturnCompanyName", (object?)request.ReturnCompanyName ?? DBNull.Value),
            new("@ReturnStreetName", (object?)request.ReturnStreetName ?? DBNull.Value),
            new("@ReturnBuildingNumber", (object?)request.ReturnBuildingNumber ?? DBNull.Value),
            new("@ReturnFlatNumber", (object?)request.ReturnFlatNumber ?? DBNull.Value),
            new("@ReturnCity", (object?)request.ReturnCity ?? DBNull.Value),
            new("@ReturnPostCode", (object?)request.ReturnPostCode ?? DBNull.Value),
            new("@ReturnPhoneNumber", (object?)request.ReturnPhoneNumber ?? DBNull.Value),
            new("@ReturnPack", (object?)request.ReturnPack ?? DBNull.Value),

            // Other
            new("@TransferDescription", (object?)request.TransferDescription ?? DBNull.Value),
            new("@PrintAdress", (object?)request.PrintAdress ?? DBNull.Value),
            new("@ReturnAvailable", (object?)request.ReturnAvailable ?? DBNull.Value),
            new("@ReturnQuantity", (object?)request.ReturnQuantity ?? DBNull.Value),
            new("@PrintType", (object?)request.PrintType ?? DBNull.Value),

            // OUTPUT
            shipmentIdParam,
            parcelNumberParam
        };

        // 3) Execute stored procedure
        var sql = @"
            EXEC parcel.CreateShipmentFromGenerateLabelRequest
                @PartnerId,
                @PartnerKey,
                @DestinationCode,
                @AlternativeDestinationCode,
                @BoxSize,
                @PackValue,
                @CashOnDelivery,
                @AmountCashOnDelivery,
                @Insurance,

                @ReceiverEmail,
                @ReceiverFirstName,
                @ReceiverLastName,
                @ReceiverCompanyName,
                @ReceiverStreetName,
                @ReceiverBuildingNumber,
                @ReceiverFlatNumber,
                @ReceiverCity,
                @ReceiverPostCode,
                @ReceiverPhoneNumber,

                @SenderEmail,
                @SenderFirstName,
                @SenderLastName,
                @SenderCompanyName,
                @SenderStreetName,
                @SenderBuildingNumber,
                @SenderFlatNumber,
                @SenderCity,
                @SenderPostCode,
                @SenderPhoneNumber,
                @SenderOrders,

                @ReturnDestinationCode,
                @ReturnEmail,
                @ReturnFirstName,
                @ReturnLastName,
                @ReturnCompanyName,
                @ReturnStreetName,
                @ReturnBuildingNumber,
                @ReturnFlatNumber,
                @ReturnCity,
                @ReturnPostCode,
                @ReturnPhoneNumber,
                @ReturnPack,

                @TransferDescription,
                @PrintAdress,
                @ReturnAvailable,
                @ReturnQuantity,
                @PrintType,

                @ShipmentId OUTPUT,
                @ParcelNumber OUTPUT;
            ";

        await _db.Database.ExecuteSqlRawAsync(sql, parameters.ToArray());

        var shipmentId = (long)(shipmentIdParam.Value ?? 0L);
        var parcelNumber = (long)(parcelNumberParam.Value ?? 0L);

        // 4) Generate PDF
        var pdfBytes = MinimalPdfBytes();
        var pdfBase64 = Convert.ToBase64String(pdfBytes);

        return Ok(new GenerateLabelBusinessPackResultDto
        {
            ShipmentId = shipmentId,
            ParcelNumber = parcelNumber,
            PdfBase64 = pdfBase64
        });
    }

    private static byte[] MinimalPdfBytes()
    {
        // Minimal PDF content with "Hello from SmartParcel" text
        const string pdf =
            "%PDF-1.4\n" +
            "1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n" +
            "2 0 obj\n<< /Type /Pages /Kids [3 0 R] /Count 1 >>\nendobj\n" +
            "3 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 300 144] /Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >>\nendobj\n" +
            "4 0 obj\n<< /Length 55 >>\nstream\nBT /F1 18 Tf 30 80 Td (Hello from SmartParcel) Tj ET\nendstream\nendobj\n" +
            "5 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>\nendobj\n" +
            "xref\n0 6\n0000000000 65535 f \n" +
            "0000000010 00000 n \n" +
            "0000000060 00000 n \n" +
            "0000000117 00000 n \n" +
            "0000000256 00000 n \n" +
            "0000000371 00000 n \n" +
            "trailer\n<< /Size 6 /Root 1 0 R >>\n" +
            "startxref\n450\n%%EOF\n";

        return System.Text.Encoding.ASCII.GetBytes(pdf);
    }
}
