using System.Globalization;
using RapidApi.Web.Models.Booking;

namespace RapidApi.Web.Models.ViewModels;


public class HotelCardViewModel
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    public long Id { get; init; }
    public string Name { get; init; } = string.Empty;

   
    public string? PhotoUrl { get; init; }

 
    public int Stars { get; init; }

    public bool HasReview { get; init; }
    public string ScoreText { get; init; } = string.Empty;       // "8,4"
    public string ScoreWord { get; init; } = string.Empty;       // "Çok iyi" / "Henüz puan yok"
    public string ReviewCountText { get; init; } = string.Empty; // "5.742 değerlendirme"

    public string PriceText { get; init; } = string.Empty;       // "€ 569"
    public string? OldPriceText { get; init; }                   // indirim öncesi fiyat (varsa)
    public string TaxNote { get; init; } = string.Empty;         // "+ € 30 vergi ve ücret"
    public string? Badge { get; init; }                          // "Mobile özel fiyat" (varsa)

    
    public string? DetailUrl { get; init; }

    public static HotelCardViewModel FromDto(HotelItemDto dto, string? detailUrl)
    {
        var price = dto.PriceBreakdown;
        var hasReview = dto.ReviewScore > 0;
        var symbol = CurrencySymbol(dto.Currency);
        var excluded = price?.ExcludedPrice?.Value ?? 0;

        return new HotelCardViewModel
        {
            Id = dto.Id,
            Name = dto.Name,
            // API 60x60 küçük resim veriyor; aynı adresin büyük boyu "max500"
            PhotoUrl = dto.PhotoUrls.FirstOrDefault()?.Replace("/square60/", "/max500/"),
            Stars = dto.PropertyClass,
            HasReview = hasReview,
            ScoreText = hasReview ? dto.ReviewScore.ToString("0.#", Turkish) : string.Empty,
            ScoreWord = hasReview && dto.ReviewScoreWord.Length > 0 ? dto.ReviewScoreWord : "Henüz puan yok",
            ReviewCountText = dto.ReviewCount > 0 ? $"{dto.ReviewCount.ToString("N0", Turkish)} değerlendirme" : "Yeni ilan",
            PriceText = price?.GrossPrice?.AmountRounded ?? string.Empty,
            OldPriceText = price?.StrikethroughPrice?.Value > price?.GrossPrice?.Value
                ? price.StrikethroughPrice.AmountRounded
                : null,
            TaxNote = excluded >= 1
                ? $"+ {symbol} {Math.Round(excluded).ToString("N0", Turkish)} vergi ve ücret"
                : "Vergiler ve ücretler dahil",
            Badge = price?.BenefitBadges.FirstOrDefault(b => b.Text.Length > 0)?.Text,
            DetailUrl = detailUrl
        };
    }

    private static string CurrencySymbol(string currency) => currency switch
    {
        "EUR" => "€",
        "USD" => "$",
        "GBP" => "£",
        "TRY" => "₺",
        _ => currency
    };
}