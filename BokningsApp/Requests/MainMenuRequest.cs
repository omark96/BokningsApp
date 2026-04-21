namespace BokningsApp.Requests;

internal class MainMenuPageRequest : PageRequest
{
    public MainMenuPageRequest() : base(RequestAction.Get, "main-menu")
    {
    }
}