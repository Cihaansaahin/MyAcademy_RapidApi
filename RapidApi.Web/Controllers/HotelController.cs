using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using RapidApi.Web.Models.Booking;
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

            // Detay linki: konaklama bilgileri + listedeki puan ve yıldız (detay endpoint'inde yok)
            model.Hotels.AddRange((result.Data ?? []).Select(dto =>
                HotelCardViewModel.FromDto(dto,
                    $"{Url.Action(nameof(HotelDetail), new { id = dto.Id })}{model.StayQuery}{RatingQuery(dto)}")));

            return View(model);
        }
        catch (BookingApiException ex)
        {
            return View(new HotelListViewModel { Search = search, ErrorMessage = ErrorMessageFor(ex) });
        }
    }

   
    public async Task<IActionResult> HotelDetail(
        long id,
        SearchViewModel search,
        double score,
        int stars,
        string? scoreWord,
        CancellationToken cancellationToken)
    {
        // Adres elle bozulduysa (id yok, tarih geçmiş vb.) aramaya baştan başlanır
        if (id <= 0 || !ModelState.IsValid)
        {
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

     
        var listUrl = $"{Url.Action(nameof(HotelList))}{Request.QueryString}";

        try
        {
            var stay = search.ToStayQuery();

            // ③ ve ④ birbirini beklemez: ikisi aynı anda gönderilir
            var detailTask = bookingService.GetHotelDetailAsync(id, stay, cancellationToken);
            var descriptionsTask = bookingService.GetHotelDescriptionsAsync(id, cancellationToken);

            await Task.WhenAll(detailTask, descriptionsTask);

            var detail = await detailTask;
            var descriptions = await descriptionsTask;

            if (detail is null)
            {
                return View(new HotelDetailViewModel
                {
                    Search = search,
                    ListUrl = listUrl,
                    ErrorMessage = "Bu otelin bilgilerini bulamadık. Listeye dönüp başka bir otel seçebilirsiniz."
                });
            }

            return View(HotelDetailViewModel.FromDto(detail, descriptions, search, listUrl, score, stars, scoreWord));
        }
        catch (BookingApiException ex)
        {
            return View(new HotelDetailViewModel { Search = search, ListUrl = listUrl, ErrorMessage = ErrorMessageFor(ex) });
        }
    }

    
    private static string RatingQuery(HotelItemDto dto) => string.Create(CultureInfo.InvariantCulture,
        $"&Score={dto.ReviewScore}&Stars={dto.PropertyClass}&ScoreWord={Uri.EscapeDataString(dto.ReviewScoreWord ?? string.Empty)}");

    private static string ErrorMessageFor(BookingApiException ex) => ex.IsRateLimited
        ? "Aylık arama limitine ulaşıldı. Lütfen daha sonra tekrar deneyin."
        : "Şu anda otel bilgilerini getiremiyoruz. Lütfen biraz sonra tekrar deneyin.";
}