using Services.DTOs;

namespace BokningsApp.Requests.Auth;

internal class SuccessfulLoginRequest : PageRequest
{
    public SuccessfulLoginRequest(UserDto userDto) : base(RequestAction.Get, "login-confirmation")
    {
        User = userDto;
    }
}
