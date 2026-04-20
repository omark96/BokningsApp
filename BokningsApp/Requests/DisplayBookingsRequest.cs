namespace BokningsApp.Requests;

internal class DisplayBookingsRequest : PageRequest<(int, int)>
{
    public DisplayBookingsRequest(int year, int week) : base(RequestAction.Get, "bookings", (year, week))
    {
    }
}
