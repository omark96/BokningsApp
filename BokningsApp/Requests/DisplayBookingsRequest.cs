namespace BokningsApp.Requests;

internal class DisplayBookingsRequest : PageRequest
{
    public int Year { get; }
    public int Week { get; }
    public DisplayBookingsRequest(int year = 0, int week = 0) : base(RequestAction.Get, "bookings")
    {
        Year = year;
        Week = week;
    }

}
