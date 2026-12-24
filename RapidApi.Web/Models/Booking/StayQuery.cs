namespace RapidApi.Web.Models.Booking;


public record StayQuery(
    DateOnly CheckIn,
    DateOnly CheckOut,
    int Adults,
    IReadOnlyList<int> ChildrenAges,
    int Rooms,
    string Currency)
{

    public int Nights => CheckOut.DayNumber - CheckIn.DayNumber;
}