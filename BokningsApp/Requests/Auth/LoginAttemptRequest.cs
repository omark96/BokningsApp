namespace BokningsApp.Requests.Auth;

internal class LoginAttemptRequest : PageRequest
{
    public string UserName { get; set; }
    public string Password { get; set; }
    public LoginAttemptRequest(string userName, string password) : base(RequestAction.Post, "login")
    {
        UserName = userName;
        Password = password;
    }
}
