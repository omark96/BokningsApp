namespace BokningsApp.Requests.Admin;

internal class RoomFillrateRequest : PageRequest
{
    public int Year { get; set; }
    public int Week { get; set; }

    public RoomFillrateRequest(int year = 0, int week = 0) : base(RequestAction.Get, "room-fillrate")
    {
        Year = year;
        Week = week;
    }
}