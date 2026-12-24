using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using RapidApi.Web.Models.Booking;

namespace RapidApi.Web.Services;


public class BookingApiService(HttpClient httpClient, ILogger<BookingApiService> logger)
    : IBookingService
{
    
    private const string LanguageCode = "tr";

   
    public async Task<LocationDto?> FindLocationAsync(
        string query,
        CancellationToken cancellationToken = default)
    {
        var url = $"stays/auto-complete?query={Uri.EscapeDataString(query)}";

        var response = await GetAsync<ApiResponse<List<LocationDto>>>(url, cancellationToken);
        var locations = response.Data ?? [];

       
        return locations.FirstOrDefault(l => l.DestType == "city") ?? locations.FirstOrDefault();
    }

   
    public async Task<HotelSearchResponse> SearchHotelsAsync(
        string locationId,
        StayQuery stay,
        int page = 1,
        CancellationToken cancellationToken = default)
    {
        var url = $"stays/search?locationId={Uri.EscapeDataString(locationId)}"
                + StayParameters(stay)
                + $"&page={page}&languageCode={LanguageCode}";

        var response = await GetAsync<HotelSearchResponse>(url, cancellationToken);
        response.Data ??= [];
        return response;
    }

   
    public async Task<HotelDetailDto?> GetHotelDetailAsync(
        long hotelId,
        StayQuery stay,
        CancellationToken cancellationToken = default)
    {
        var url = $"stays/detail?hotelId={hotelId}"
                + StayParameters(stay)
                + $"&languageCode={LanguageCode}";

        var response = await GetAsync<ApiResponse<HotelDetailDto>>(url, cancellationToken);
        return response.Data;
    }

   
    public async Task<List<HotelDescriptionDtos>> GetHotelDescriptionsAsync(
        long hotelId,
        CancellationToken cancellationToken = default)
    {
        var url = $"stays/get-description?hotelId={hotelId}&languageCode={LanguageCode}";

        var response = await GetAsync<ApiResponse<List<HotelDescriptionDtos>>>(url, cancellationToken);
        return response.Data ?? [];
    }


    private static string StayParameters(StayQuery stay)
    {
        var parameters =
            $"&checkinDate={stay.CheckIn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}" +
            $"&checkoutDate={stay.CheckOut.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}" +
            $"&adults={stay.Adults}" +
            $"&rooms={stay.Rooms}" +
            $"&currencyCode={Uri.EscapeDataString(stay.Currency)}";

        
        return stay.ChildrenAges.Count > 0
            ? parameters + $"&children={string.Join(',', stay.ChildrenAges)}"
            : parameters;
    }

   
    private async Task<T> GetAsync<T>(string url, CancellationToken cancellationToken)
    {
        HttpResponseMessage response;

        try
        {
            response = await httpClient.GetAsync(url, cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            
            logger.LogError(ex, "Booking API'ye ulaşılamadı: {Url}", url);
            throw new BookingApiException("Booking API'ye ulaşılamadı.", innerException: ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            
            logger.LogError(ex, "Booking API zamanında cevap vermedi: {Url}", url);
            throw new BookingApiException("Booking API zamanında cevap vermedi.", innerException: ex);
        }

        using (response)
        {
            
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Booking API hata döndürdü: {StatusCode} {Url}",
                    (int)response.StatusCode, url);
                throw new BookingApiException(
                    $"Booking API hata döndürdü ({(int)response.StatusCode}).",
                    response.StatusCode);
            }

            try
            {
                var result = await response.Content.ReadFromJsonAsync<T>(cancellationToken);
                return result ?? throw new BookingApiException("Booking API boş cevap döndürdü.");
            }
            catch (JsonException ex)
            {
         
                logger.LogError(ex, "Booking API cevabı okunamadı: {Url}", url);
                throw new BookingApiException("Booking API cevabı beklenen biçimde değil.", innerException: ex);
            }
        }
    }

    Task<List<HotelDescriptionDtos>> IBookingService.GetHotelDescriptionsAsync(long hotelId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}