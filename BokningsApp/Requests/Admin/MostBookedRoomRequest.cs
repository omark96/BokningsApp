namespace BokningsApp.Requests.Admin;

internal class MostBookedRoomRequest : PageRequest
{
    public int Year;
    public int Week;

    public MostBookedRoomRequest(int year = 0, int week = 0) : base(RequestAction.Get, "most-booked")
    {
        Year = year;
        Week = week;
    }
}