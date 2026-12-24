namespace RapidApi.Web.Models.Booking;


public class HotelSearchResponse : ApiResponse<List<HotelItemDto>>
{
    public SearchMetaDto? Meta { get; set; }
}


public class SearchMetaDto
{
    public int CurrentPage { get; set; }
    public int Limit { get; set; }
    public int TotalPage { get; set; }
    public int TotalRecords { get; set; }
}

public class HotelItemDto
{
    
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    
    public List<string> PhotoUrls { get; set; } = [];

    
    public double ReviewScore { get; set; }
    public string ReviewScoreWord { get; set; } = string.Empty;
    public int ReviewCount { get; set; }

   
    public int PropertyClass { get; set; }

    public string Currency { get; set; } = string.Empty;

    public PriceBreakdownDto? PriceBreakdown { get; set; }
}

public class PriceBreakdownDto
{
   
    public PriceDto? GrossPrice { get; set; }

  
    public PriceDto? StrikethroughPrice { get; set; }

   
    public PriceDto? ExcludedPrice { get; set; }

    public List<BenefitBadgeDto> BenefitBadges { get; set; } = [];
}


public class PriceDto
{
    public double Value { get; set; }
    public string AmountRounded { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
}


public class BenefitBadgeDto
{
    public string Text { get; set; } = string.Empty;
}