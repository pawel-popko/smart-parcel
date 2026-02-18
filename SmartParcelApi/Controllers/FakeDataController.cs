using Microsoft.AspNetCore.Mvc;
using SmartParcelApi.Dtos;

namespace SmartParcelApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FakeDataController : ControllerBase
{
    [HttpGet("give-me-all-ruch-with-filled-d1")]
    public IActionResult GetFakeRuch()
    {
        var fakeData = new List<PointPwRDto>
        {
            new PointPwRDto
            {
                DestinationCode = "FA-100001-A1-01",
                StreetName = "1 MAJA",
                BuilingNumber = "32",
                City = "Głogów",
                District = "Głogów",
                Latitude = "51.6681420",
                Longitude = "16.0803780",
                Province = "dolnośląskie",
                CashOnDelivery = false,
                OpeningHours = "Pn-Pt:10:00-18:00",
                Location = "Drogeria Jaśmin",
                PSD = 100001,
                PointType = "PPP",
                Filled = false,
                BuildingNumber = "32",
                Available = true,
                ZipCode = "67-200",
                Suggestions = new List<PointPwRSuggestionDto>
                {
                    new PointPwRSuggestionDto
                    {
                        DestinationCode = "FA-100002-A1-02",
                        PSD = 100002,
                        Distance = 1.2
                    }
                }
            },
            new PointPwRDto
            {
                DestinationCode = "FA-200001-B2-01",
                StreetName = "KOLOROWA",
                BuilingNumber = "19",
                City = "Warszawa",
                District = "Warszawa",
                Latitude = "52.1882000",
                Longitude = "20.8908100",
                Province = "mazowieckie",
                CashOnDelivery = true,
                OpeningHours = "Pn-Pt:09:00-20:00",
                Location = "Sklep Zoologiczny Mini Zoo",
                PSD = 200001,
                PointType = "APM",
                Filled = false,
                BuildingNumber = "19",
                Available = true,
                ZipCode = "02-495",
                Suggestions = new List<PointPwRSuggestionDto>()
            }
        };

        return Ok(fakeData);
    }
}
