using Services.DTOs;

namespace BokningsApp.Requests.Auth;

internal class RegisterPageRequest : PageRequest
{
    public UserDetailsDto? UserDetails { get; }
    public string? ErrorMessage { get; }
    public RegisterPageRequest(UserDetailsDto? userDetails = null, string? errorMessage = null) : base(RequestAction.Get, "register")
    {
        UserDetails = userDetails;
        ErrorMessage = errorMessage;
    }

}
