using Microsoft.AspNetCore.Mvc;
using OrlenPaczka.PwR;
using SmartParcelApi.Dtos;

namespace SmartParcelApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SoapDataController : ControllerBase
    {
        [HttpGet("give-me-all-ruch-with-filled-d1")]
        public async Task<IActionResult> GetSoapRuch([FromQuery] RuchRequest request)
        {
            var client = new WebServicePwRSoapClient(
                WebServicePwRSoapClient.EndpointConfiguration.WebServicePwRSoap);

            var result = await client.GiveMeAllRUCHWithFilledD1Async(request.PartnerId, request.PartnerKey);

            if (result.Err != 0)
                return BadRequest(new { result.Err, result.ErrDes });

            IEnumerable<PointPwR> query = result.Data ?? Array.Empty<PointPwR>();

            if (!string.IsNullOrWhiteSpace(request.City))
                query = query.Where(p => string.Equals(p.City, request.City, StringComparison.OrdinalIgnoreCase));

            var dto = query
                .Take(request.Limit)
                .Select(p => new PointPwRDto
                {
                    DestinationCode = p.DestinationCode,
                    StreetName = p.StreetName,
                    BuilingNumber = p.BuilingNumber,
                    City = p.City,
                    District = p.District,
                    Latitude = p.Latitude,
                    Longitude = p.Longitude,
                    Province = p.Province,
                    CashOnDelivery = p.CashOnDelivery,
                    OpeningHours = p.OpeningHours,
                    Location = p.Location,
                    PSD = p.PSD,
                    PointType = p.PointType,
                    Filled = p.Filled,
                    BuildingNumber = p.BuildingNumber,
                    Available = p.Available,
                    ZipCode = p.ZipCode,
                    Suggestions = (p.Suggestions ?? Array.Empty<PointPwRSuggestion>())
                        .Select(s => new PointPwRSuggestionDto
                        {
                            DestinationCode = s.DestinationCode,
                            PSD = s.PSD,
                            Distance = s.Distance
                        })
                        .ToList()
                })
                .ToList();

            return Ok(dto);
        }

    }
}
