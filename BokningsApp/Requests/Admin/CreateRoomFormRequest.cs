namespace BokningsApp.Requests.Admin;

internal class CreateRoomFormRequest : PageRequest
{
    public CreateRoomFormRequest() : base(RequestAction.Get, "create-room")
    {
    }
}