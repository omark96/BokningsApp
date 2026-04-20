namespace BokningsApp.Requests;

internal class DisplayBookingsRequest : PageRequest<(int, int)>
{
    public DisplayBookingsRequest(int year = 0, int week = 0) : base(RequestAction.Get, "bookings", (year, week))
    {
    }
}
