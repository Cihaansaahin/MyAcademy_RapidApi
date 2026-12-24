using Microsoft.AspNetCore.Mvc;
using RapidApi.Web.Models.ViewModels;
using RapidApi.Web.Services;

namespace RapidApi.Web.Controllers;

public class HotelController(IBookingService bookingService) : Controller
{
    
    private const string SearchFormView = "~/Views/Home/Index.cshtml";

  
    public async Task<IActionResult> HotelList(SearchViewModel search, CancellationToken cancellationToken)
    {
        if (Request.Query.Count == 0)
        {
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        search.NormalizeListOptions();

        if (!ModelState.IsValid)
        {
            return View(SearchFormView, search);
        }

        try
        {
            
            if (string.IsNullOrWhiteSpace(search.LocationId))
            {
                var location = await bookingService.FindLocationAsync(search.City, cancellationToken);

                if (location is null)
                {
                    ModelState.AddModelError(string.Empty,
                        $"\"{search.City}\" için bir konum bulamadık. Şehir adını kontrol edip tekrar deneyin.");
                    return View(SearchFormView, search);
                }

                search.LocationId = location.Id;
            }

            // ② Oteller
            var result = await bookingService.SearchHotelsAsync(
                search.LocationId, search.ToStayQuery(), search.SortBy, search.Page, cancellationToken);

            var model = new HotelListViewModel
            {
                Search = search,
                TotalRecords = result.Meta?.TotalRecords ?? 0,
                TotalPages = result.Meta?.TotalPage ?? 0
            };

         
            model.Hotels.AddRange((result.Data ?? []).Select(dto =>
                HotelCardViewModel.FromDto(dto, $"{Url.Action("HotelDetail", new { id = dto.Id })}{model.StayQuery}")));

            return View(model);
        }
        catch (BookingApiException ex)
        {
            var message = ex.IsRateLimited
                ? "Aylık arama limitine ulaşıldı. Lütfen daha sonra tekrar deneyin."
                : "Şu anda otel sonuçlarını getiremiyoruz. Lütfen biraz sonra tekrar deneyin.";

            return View(new HotelListViewModel { Search = search, ErrorMessage = message });
        }
    }
}