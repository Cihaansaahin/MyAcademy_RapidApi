using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using RapidApi.Web.Models.Booking;

namespace RapidApi.Web.Models.ViewModels;

// Detay sayfasının modeli: ③ stays/detail + ④ stays/get-description + listeden gelen puan/yıldız
public partial class HotelDetailViewModel
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    private const int IntroDescriptionType = 6;      // get-description: otel tanıtımı
    private const int ImportantInfoType = 7;         // get-description: önemli bilgiler

    public SearchViewModel Search { get; init; } = new();

    // Breadcrumb'daki şehir linki: aynı aramayla listeye geri döner
    public string ListUrl { get; init; } = string.Empty;

    // ---------- Başlık ----------
    public long Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string AccommodationType { get; init; } = string.Empty;  // "Otel", "Daire"...
    public string AddressText { get; init; } = string.Empty;        // "Via Tortona 35, 20144, Milano, İtalya"

    // Detay endpoint'inde genel puan ve yıldız yok → listeden adresle taşınır
    public int Stars { get; init; }
    public bool HasReview { get; init; }
    public string ScoreText { get; init; } = string.Empty;
    public string ScoreWord { get; init; } = string.Empty;
    public string ReviewCountText { get; init; } = string.Empty;

    // ---------- İçerik ----------
    public List<string> PhotoUrls { get; init; } = [];
    public List<string> DescriptionParagraphs { get; init; } = [];
    public List<string> ImportantInfo { get; init; } = [];
    public List<(string Name, string Icon)> Facilities { get; init; } = [];

    // ---------- Konum ----------
    public string DistanceText { get; init; } = string.Empty;       // "Şehir merkezine 2,8 km"
    public string MapUrl { get; init; } = string.Empty;             // Google Haritalar linki

    // ---------- Konaklama özeti ----------
    public string PriceText { get; init; } = string.Empty;          // "€ 428" (tüm konaklama)
    public string? TaxText { get; init; }                           // "€ 48"
    public string? TotalText { get; init; }                         // "€ 476"
    public string BookingUrl { get; init; } = string.Empty;         // otelin booking.com sayfası

    // ---------- Hata ----------
    public string? ErrorMessage { get; init; }
    public bool HasError => ErrorMessage is not null;

    // ---------- Ekrana hazır metinler ----------
    public string CheckInText => Search.CheckIn.ToString("d MMMM yyyy", Turkish);
    public string CheckOutText => Search.CheckOut.ToString("d MMMM yyyy", Turkish);

    public string GuestsText => Search.Children > 0
        ? $"{Search.Adults} Yetişkin, {Search.Children} Çocuk"
        : $"{Search.Adults} Yetişkin";

    public static HotelDetailViewModel FromDto(
        HotelDetailDto dto,
        List<HotelDescriptionDto> descriptions,
        SearchViewModel search,
        string listUrl,
        double score,
        int stars,
        string? scoreWord)
    {
        var price = dto.PriceBreakdown;
        var currency = price?.GrossAmount?.Currency ?? search.Currency;
        var hasReview = score > 0;

        var intro = descriptions.FirstOrDefault(d => d.DescriptionTypeId == IntroDescriptionType)
                    ?? descriptions.FirstOrDefault(d => d.DescriptionTypeId != ImportantInfoType);
        var important = descriptions.FirstOrDefault(d => d.DescriptionTypeId == ImportantInfoType);

        return new HotelDetailViewModel
        {
            Search = search,
            ListUrl = listUrl,

            Id = dto.HotelId,
            Name = dto.HotelName,
            AccommodationType = dto.AccommodationType,
            // hotel_address_line zaten "sokak, posta kodu şehir, ülke" içeriyor; yoksa parçalardan kurulur
            AddressText = !string.IsNullOrWhiteSpace(dto.AddressLine)
                ? dto.AddressLine.Trim()
                : string.Join(", ",
                    new[] { dto.Address, dto.Zip, dto.City, dto.Country }
                        .Select(part => part?.Trim())
                        .Where(part => !string.IsNullOrEmpty(part))),

            Stars = stars,
            HasReview = hasReview,
            ScoreText = hasReview ? score.ToString("0.#", Turkish) : string.Empty,
            ScoreWord = hasReview && !string.IsNullOrWhiteSpace(scoreWord) ? scoreWord : "Henüz puan yok",
            ReviewCountText = dto.ReviewCount > 0
                ? $"{dto.ReviewCount.ToString("N0", Turkish)} değerlendirme"
                : "Yeni ilan",

            // Galeri: tüm odaların fotoğrafları, aynı fotoğraf bir kez
            PhotoUrls = dto.Rooms.Values
                .SelectMany(room => room.Photos)
                .DistinctBy(photo => photo.PhotoId)
                .Select(photo => photo.UrlOriginal)
                .Where(url => url.Length > 0)
                .ToList(),

            DescriptionParagraphs = ToParagraphs(intro?.Description),
            ImportantInfo = ToParagraphs(important?.ExtraLines?.ImportantInfo ?? important?.Description),

            Facilities = (dto.FacilitiesBlock?.Facilities ?? [])
                .DistinctBy(f => f.Name)
                .Select(f => (f.Name, FacilityIcon(f.Icon)))
                .ToList(),

            DistanceText = dto.DistanceToCenter > 0
                ? $"Şehir merkezine {dto.DistanceToCenter.ToString("0.#", Turkish)} km"
                : string.Empty,
            MapUrl = string.Create(CultureInfo.InvariantCulture,
                $"https://www.google.com/maps/search/?api=1&query={dto.Latitude},{dto.Longitude}"),

            PriceText = FormatMoney(price?.GrossAmount?.Value, currency) ?? string.Empty,
            TaxText = price?.ExcludedAmount?.Value >= 1 ? FormatMoney(price.ExcludedAmount.Value, currency) : null,
            TotalText = price?.AllInclusiveAmount?.Value > price?.GrossAmount?.Value
                ? FormatMoney(price.AllInclusiveAmount.Value, currency)
                : null,
            BookingUrl = dto.Url
        };
    }

    // "€ 1.234" (kuruş yok, tasarımdaki gibi)
    private static string? FormatMoney(double? value, string currency) =>
        value is > 0
            ? $"{HotelCardViewModel.CurrencySymbol(currency)} {Math.Round(value.Value).ToString("N0", Turkish)}"
            : null;

    // API metni: "\n" ile ayrılmış satırlar + <b>, <br> gibi etiketler → düz paragraf listesi
    // <br>, <p>, <li> satır sonu olur; <b>, <strong> gibi satır içi etiketler sadece silinir
    private static List<string> ToParagraphs(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return [];

        var withBreaks = LineBreakTagRegex().Replace(text, "\n");
        var plain = WebUtility.HtmlDecode(HtmlTagRegex().Replace(withBreaks, string.Empty));

        return plain.Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToList();
    }

    [GeneratedRegex(@"<br\s*/?>|</?(p|li|div|ul|ol)\b[^>]*>", RegexOptions.IgnoreCase)]
    private static partial Regex LineBreakTagRegex();

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex HtmlTagRegex();

    // API'nin ikon adı → Bootstrap Icons
    private static string FacilityIcon(string icon) => icon switch
    {
        "wifi" => "bi-wifi",
        "parking_sign" or "parking" => "bi-p-circle",
        "fitness" => "bi-heart-pulse",
        "food_and_drink" or "restaurant" => "bi-egg-fried",
        "coffee" or "breakfast" => "bi-cup-hot",
        "bar" => "bi-cup-straw",
        "clean" or "room_service" => "bi-bell",
        "nosmoking" => "bi-slash-circle",
        "disabled" => "bi-universal-access",
        "family" => "bi-people",
        "pool" or "swimming_pool" => "bi-water",
        "spa" => "bi-flower1",
        "airport_shuttle" or "shuttle" => "bi-airplane",
        "snowflake" or "air_conditioning" => "bi-snow",
        "pets" => "bi-heart",
        "frontdesk" or "24_hour_front_desk" => "bi-clock",
        _ => "bi-check2-circle"
    };
}
