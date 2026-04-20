namespace BokningsApp.Requests;

internal class MainMenuPageRequest : PageRequest
{
    public MainMenuPageRequest() : base(RequestAction.Get, "main-menu")
    {
    }
}

internal class DisplayUserRequest : PageRequest<int>
{
    public DisplayUserRequest(int data) : base(RequestAction.Get, "users", data)
    {
    }
}