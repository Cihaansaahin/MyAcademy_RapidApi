using System.Globalization;
using Microsoft.AspNetCore.Http.Extensions;

namespace RapidApi.Web.Models.ViewModels;

public class HotelListViewModel
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");


    public SearchViewModel Search { get; init; } = new();

    public List<HotelCardViewModel> Hotels { get; init; } = [];
    public int TotalRecords { get; init; }
    public int TotalPages { get; init; }

   
    public string? ErrorMessage { get; init; }

    public bool HasError => ErrorMessage is not null;
    public bool IsEmpty => !HasError && Hotels.Count == 0;

    // ---------- Ekrana hazır metinler ----------

    public string TotalRecordsText => TotalRecords.ToString("N0", Turkish);  // "5.272"

  
    public string DateRangeText =>
        $"{Search.CheckIn.ToString("d MMMM", Turkish)} – {Search.CheckOut.ToString("d MMMM yyyy", Turkish)}, {Search.Nights} gece";

    // "2 Yetişkin, 1 Çocuk"
    public string GuestsText => Search.Children > 0
        ? $"{Search.Adults} Yetişkin, {Search.Children} Çocuk"
        : $"{Search.Adults} Yetişkin";

  
    public IEnumerable<int> VisiblePages =>
        Enumerable.Range(1, TotalPages).Where(page => Math.Abs(page - Search.Page) <= 2);

    // ---------- Link adresleri ----------

   
    public string QueryForPage(int page)
    {
        var query = StayQueryBuilder();
        query.Add(nameof(SearchViewModel.SortBy), Search.SortBy);
        query.Add(nameof(SearchViewModel.Page), page.ToString(CultureInfo.InvariantCulture));
        return query.ToString();
    }

   
    public string StayQuery => StayQueryBuilder().ToString();

    private QueryBuilder StayQueryBuilder()
    {
        var query = new QueryBuilder
        {
            { nameof(SearchViewModel.City), Search.City },
            { nameof(SearchViewModel.CheckIn), Search.CheckIn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) },
            { nameof(SearchViewModel.CheckOut), Search.CheckOut.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) },
            { nameof(SearchViewModel.Adults), Search.Adults.ToString(CultureInfo.InvariantCulture) },
            { nameof(SearchViewModel.Children), Search.Children.ToString(CultureInfo.InvariantCulture) },
            { nameof(SearchViewModel.Rooms), Search.Rooms.ToString(CultureInfo.InvariantCulture) },
            { nameof(SearchViewModel.Currency), Search.Currency }
        };

        
        query.Add(nameof(SearchViewModel.ChildrenAges),
            Search.ChildrenAges.Select(age => age.ToString(CultureInfo.InvariantCulture)));

        if (!string.IsNullOrEmpty(Search.LocationId))
        {
            query.Add(nameof(SearchViewModel.LocationId), Search.LocationId);
        }

        return query;
    }
}