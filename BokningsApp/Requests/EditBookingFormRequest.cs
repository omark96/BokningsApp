namespace BokningsApp.Requests;

internal class EditBookingFormRequest : PageRequest
{
    public int RoomId { get; set; }
    public DateOnly Date { get; set; }

    public EditBookingFormRequest(int roomId, DateOnly date) : base(RequestAction.Get, "booking")
    {
        RoomId = roomId;
        Date = date;
    }
}