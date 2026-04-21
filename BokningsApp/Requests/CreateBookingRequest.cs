namespace BokningsApp.Requests;

internal class CreateBookingRequest : PageRequest
{
    public int RoomId { get; set; }
    public DateOnly Date { get; set; }
    public string UserName { get; set; }
    public CreateBookingRequest(int roomId, DateOnly date, string userName) : base(RequestAction.Post, "booking")
    {
        RoomId = roomId;
        Date = date;
        UserName = userName;
    }
}
