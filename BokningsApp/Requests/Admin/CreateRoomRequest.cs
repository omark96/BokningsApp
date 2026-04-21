namespace BokningsApp.Requests.Admin;

internal class CreateRoomRequest : PageRequest
{
    public string Name { get; set; }
    public CreateRoomRequest(string name) : base(RequestAction.Post, "rooms")
    {
        Name = name;
    }
}
