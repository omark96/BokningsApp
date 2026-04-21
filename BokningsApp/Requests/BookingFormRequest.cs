namespace BokningsApp.Requests;

internal class BookingFormRequest : PageRequest
{
    public int RoomId { get; }
    public DateOnly Date { get; }
    public BookingFormRequest(int roomId, DateOnly date) : base(RequestAction.Get, "booking-form")
    {
        RoomId = roomId;
        Date = date;
    }
}
