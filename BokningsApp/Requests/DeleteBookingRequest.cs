namespace BokningsApp.Requests;

internal class DeleteBookingRequest : PageRequest
{
    public int BookingId;

    public DeleteBookingRequest(int bookingId) : base(RequestAction.Delete, "booking")
    {
        BookingId = bookingId;
    }
}