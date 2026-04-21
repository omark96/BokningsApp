namespace BokningsApp.Requests.Admin;

internal class DisplayRoomsRequest : PageRequest
{
    public DisplayRoomsRequest() : base(RequestAction.Get, "rooms")
    {
    }
}
