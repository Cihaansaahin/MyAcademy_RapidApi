using System.Text.Json.Serialization;

namespace RapidApi.Web.Models.Booking;


public class HotelDescriptionDtos
{
    [JsonPropertyName("descriptiontype_id")]
    public int DescriptionTypeId { get; set; }

    public string Description { get; set; } = string.Empty;

    
    public string LanguageCode { get; set; } = string.Empty;

    [JsonPropertyName("extra_lines")]
    public DescriptionExtraLinesDto? ExtraLines { get; set; }
}

public class DescriptionExtraLinesDto
{
    [JsonPropertyName("imp_info")]
    public string ImportantInfo { get; set; } = string.Empty;
}