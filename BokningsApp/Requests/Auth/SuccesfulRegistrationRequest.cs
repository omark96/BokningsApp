using Services.DTOs;

namespace BokningsApp.Requests.Auth;

internal class SuccesfulRegistrationRequest : PageRequest
{
    public SuccesfulRegistrationRequest(UserDto user) : base(RequestAction.Get, "register-confirm")
    {
        User = user;
    }
}