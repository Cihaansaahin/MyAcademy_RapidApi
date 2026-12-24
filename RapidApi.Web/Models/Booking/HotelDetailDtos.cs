using System.Text.Json.Serialization;

namespace RapidApi.Web.Models.Booking;

public class HotelDetailDto
{
    [JsonPropertyName("hotel_id")]
    public long HotelId { get; set; }

    [JsonPropertyName("hotel_name")]
    public string HotelName { get; set; } = string.Empty;

   
    [JsonPropertyName("accommodation_type_name")]
    public string AccommodationType { get; set; } = string.Empty;

  
    public string Address { get; set; } = string.Empty;

   
    [JsonPropertyName("hotel_address_line")]
    public string? AddressLine { get; set; }

    [JsonPropertyName("city_trans")]
    public string City { get; set; } = string.Empty;

    [JsonPropertyName("country_trans")]
    public string Country { get; set; } = string.Empty;

    public string Zip { get; set; } = string.Empty;

    public double Latitude { get; set; }
    public double Longitude { get; set; }

  
    [JsonPropertyName("distance_to_cc")]
    public double DistanceToCenter { get; set; }

    
    [JsonPropertyName("review_nr")]
    public int ReviewCount { get; set; }

  
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("facilities_block")]
    public FacilitiesBlockDto? FacilitiesBlock { get; set; }

    [JsonPropertyName("composite_price_breakdown")]
    public CompositePriceBreakdownDto? PriceBreakdown { get; set; }

    
    public Dictionary<string, DetailRoomDto> Rooms { get; set; } = new();
}


public class FacilitiesBlockDto
{
    public string Name { get; set; } = string.Empty;
    public List<FacilityDto> Facilities { get; set; } = [];
}

public class FacilityDto
{
    public string Name { get; set; } = string.Empty;

    
    public string Icon { get; set; } = string.Empty;
}


public class CompositePriceBreakdownDto
{
  
    [JsonPropertyName("gross_amount")]
    public AmountDto? GrossAmount { get; set; }

    [JsonPropertyName("gross_amount_per_night")]
    public AmountDto? GrossAmountPerNight { get; set; }

    [JsonPropertyName("excluded_amount")]
    public AmountDto? ExcludedAmount { get; set; }

   
    [JsonPropertyName("all_inclusive_amount")]
    public AmountDto? AllInclusiveAmount { get; set; }
}


public class AmountDto
{
    public double Value { get; set; }
    public string Currency { get; set; } = string.Empty;

   
    [JsonPropertyName("amount_rounded")]
    public string? AmountRounded { get; set; }
}


public class DetailRoomDto
{
    public string Description { get; set; } = string.Empty;
    public List<RoomPhotoDto> Photos { get; set; } = [];
}

public class RoomPhotoDto
{
    [JsonPropertyName("photo_id")]
    public long PhotoId { get; set; }

    
    [JsonPropertyName("url_original")]
    public string UrlOriginal { get; set; } = string.Empty;

    [JsonPropertyName("url_max300")]
    public string UrlMax300 { get; set; } = string.Empty;
}