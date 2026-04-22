namespace BokningsApp.Requests.Auth;

internal class LoginPageRequest : PageRequest
{
    public LoginPageRequest() : base(RequestAction.Get, "login")
    {
    }
}
