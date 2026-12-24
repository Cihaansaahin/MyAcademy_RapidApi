using System.ComponentModel.DataAnnotations;
using RapidApi.Web.Models.Booking;

namespace RapidApi.Web.Models.ViewModels;


public class SearchViewModel : IValidatableObject
{
    
    public static readonly string[] Currencies = ["EUR", "USD", "TRY", "GBP"];

    public const int MaxNights = 30;

    [Required(ErrorMessage = "Lütfen gitmek istediğiniz şehri yazın.")]
    [StringLength(80, ErrorMessage = "Şehir adı en fazla 80 karakter olabilir.")]
    [Display(Name = "Nereye gidiyorsunuz?")]
    public string City { get; set; } = string.Empty;

   
    [Display(Name = "Giriş")]
    public DateOnly CheckIn { get; set; } = DateOnly.FromDateTime(DateTime.Today).AddDays(30);

    [Display(Name = "Çıkış")]
    public DateOnly CheckOut { get; set; } = DateOnly.FromDateTime(DateTime.Today).AddDays(33);

    [Range(1, 10, ErrorMessage = "Yetişkin sayısı 1 ile 10 arasında olmalı.")]
    [Display(Name = "Yetişkin")]
    public int Adults { get; set; } = 2;

    [Range(0, 6, ErrorMessage = "Çocuk sayısı 0 ile 6 arasında olmalı.")]
    [Display(Name = "Çocuk")]
    public int Children { get; set; }

   
    public List<int> ChildrenAges { get; set; } = [];

    [Range(1, 5, ErrorMessage = "Oda sayısı 1 ile 5 arasında olmalı.")]
    [Display(Name = "Oda")]
    public int Rooms { get; set; } = 1;

    [Display(Name = "Para Birimi")]
    public string Currency { get; set; } = "EUR";

   
    public int Page { get; set; } = 1;

    public int Nights => CheckOut.DayNumber - CheckIn.DayNumber;

    
    public StayQuery ToStayQuery() => new(CheckIn, CheckOut, Adults, ChildrenAges, Rooms, Currency);

    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        if (CheckIn < today)
        {
            yield return new ValidationResult("Giriş tarihi bugünden önce olamaz.", [nameof(CheckIn)]);
        }

        if (CheckOut <= CheckIn)
        {
            yield return new ValidationResult("Çıkış tarihi giriş tarihinden sonra olmalı.", [nameof(CheckOut)]);
        }
        else if (Nights > MaxNights)
        {
            yield return new ValidationResult($"En fazla {MaxNights} gecelik arama yapabilirsiniz.", [nameof(CheckOut)]);
        }

        if (ChildrenAges.Count != Children || ChildrenAges.Any(age => age is < 0 or > 17))
        {
            yield return new ValidationResult("Her çocuk için 0-17 arasında bir yaş seçin.", [nameof(ChildrenAges)]);
        }

        if (!Currencies.Contains(Currency))
        {
            yield return new ValidationResult("Geçersiz para birimi.", [nameof(Currency)]);
        }

        if (Page < 1)
        {
            yield return new ValidationResult("Geçersiz sayfa numarası.", [nameof(Page)]);
        }
    }
}
