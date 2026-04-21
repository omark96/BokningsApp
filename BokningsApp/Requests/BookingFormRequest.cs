namespace BokningsApp.Requests;

internal class BookingFormRequest : PageRequest<(int, DateOnly)>
{
    public BookingFormRequest(int roomId, DateOnly date) : base(RequestAction.Get, "booking-form", (roomId, date))
    {
    }
}
