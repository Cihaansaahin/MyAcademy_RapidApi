using RapidApi.Web.Models.Booking;

namespace RapidApi.Web.Services;


public interface IBookingService
{

    Task<LocationDto?> FindLocationAsync(
        string query,
        CancellationToken cancellationToken = default);


    Task<HotelSearchResponse> SearchHotelsAsync(
    string locationId,
    StayQuery stay,
    string sortBy = "popularity",
    int page = 1,
    CancellationToken cancellationToken = default);


    Task<HotelDetailDto?> GetHotelDetailAsync(
        long hotelId,
        StayQuery stay,
        CancellationToken cancellationToken = default);

   
    Task<List<HotelDescriptionDto>> GetHotelDescriptionsAsync(
        long hotelId,
        CancellationToken cancellationToken = default);
}