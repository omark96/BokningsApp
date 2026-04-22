namespace BokningsApp.Requests;

internal class DisplayUserBookingsRequest : PageRequest
{
    public DisplayUserBookingsRequest() : base(RequestAction.Get, "user-bookings")
    {
    }
}