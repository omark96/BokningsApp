namespace BokningsApp.Requests.Auth;

internal class LogoutRequest : PageRequest
{
    public LogoutRequest() : base(RequestAction.Post, "logout")
    {
    }
}
