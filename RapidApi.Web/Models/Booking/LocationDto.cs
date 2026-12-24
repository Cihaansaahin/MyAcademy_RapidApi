using System.Text.Json.Serialization;

namespace RapidApi.Web.Models.Booking
{
    public class LocationDto
    {
       
        public string Id { get; set; } = string.Empty;

        
        [JsonPropertyName("dest_id")]
        public string DestId { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;

       
        [JsonPropertyName("dest_type")]
        public string DestType { get; set; } = string.Empty;

        [JsonPropertyName("city_name")]
        public string CityName { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        [JsonPropertyName("nr_hotels")]
        public int HotelCount { get; set; }
    }
}
