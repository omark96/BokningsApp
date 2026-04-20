namespace BokningsApp.Requests;

internal class DisplayRoomsRequest : PageRequest
{
    public DisplayRoomsRequest() : base(RequestAction.Get, "rooms")
    {
    }
}
