namespace BokningsApp.Requests;

internal class CreateBookingRequest : PageRequest
{
    public int RoomId { get; set; }
    public DateOnly Date { get; set; }
    public string BookerName { get; set; }
    public CreateBookingRequest(int roomId, DateOnly date, string bookerName) : base(RequestAction.Post, "booking")
    {
        RoomId = roomId;
        Date = date;
        BookerName = bookerName;
    }
}
