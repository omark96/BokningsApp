namespace BokningsApp.Requests.Admin;

internal class ManageRoomsRequest : PageRequest
{
    public ManageRoomsRequest() : base(RequestAction.Get, "manage-rooms")
    {
    }
}
