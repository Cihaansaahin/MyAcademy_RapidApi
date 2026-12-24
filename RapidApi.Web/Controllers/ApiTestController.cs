using Microsoft.AspNetCore.Mvc;
using RapidApi.Web.Models.Booking;
using RapidApi.Web.Services;

namespace RapidApi.Web.Controllers;


public class ApiTestController(IBookingService bookingService) : Controller
{
    public async Task<IActionResult> Index(string city = "Milano", CancellationToken cancellationToken = default)
    {
        try
        {
          
            var location = await bookingService.FindLocationAsync(city, cancellationToken);
            if (location is null)
            {
                return Json(new { error = $"'{city}' bulunamadı." });
            }

          
            var checkIn = DateOnly.FromDateTime(DateTime.Today.AddDays(30));
            var stay = new StayQuery(checkIn, checkIn.AddDays(3),
                Adults: 2, ChildrenAges: [7], Rooms: 1, Currency: "EUR");

            var result = await bookingService.SearchHotelsAsync(location.Id, stay,
                cancellationToken: cancellationToken);

           
            return Json(new
            {
                location = new { location.Name, location.Label, location.DestId, location.DestType },
                totalRecords = result.Meta?.TotalRecords,
                nights = stay.Nights,
                hotels = (result.Data ?? []).Take(5).Select(h => new
                {
                    h.Id,
                    h.Name,
                    h.ReviewScore,
                    h.ReviewScoreWord,
                    price = h.PriceBreakdown?.GrossPrice?.AmountRounded,
                    photo = h.PhotoUrls.FirstOrDefault()
                })
            });
        }
        catch (BookingApiException ex)
        {
            
            return Json(new { error = ex.Message, status = (int?)ex.StatusCode, ex.IsRateLimited });
        }
    }
}