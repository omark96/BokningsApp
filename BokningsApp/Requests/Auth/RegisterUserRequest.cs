using Services.DTOs;

namespace BokningsApp.Requests.Auth;

internal class RegisterUserRequest : PageRequest
{
    public UserDetailsDto UserDetails { get; set; }

    public RegisterUserRequest(UserDetailsDto userDetails) : base(RequestAction.Post, "register")
    {
        UserDetails = userDetails;
    }

}