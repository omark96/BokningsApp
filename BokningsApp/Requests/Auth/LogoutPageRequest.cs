namespace BokningsApp.Requests.Auth;

internal class LogoutPageRequest : PageRequest
{
    public LogoutPageRequest() : base(RequestAction.Get, "logout")
    {
    }
}
