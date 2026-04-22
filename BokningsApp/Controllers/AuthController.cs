using BokningsApp.Pages.Auth;
using BokningsApp.Pages.System;
using BokningsApp.Requests;
using BokningsApp.Requests.Auth;
using BokningsApp.Requests.System;
using BokningsApp.Router;
using Services.DTOs;
using Services.Interfaces;

namespace BokningsApp.Controllers;

internal class AuthController : IPageController
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<RouteResult?> HandleRequest(PageRequest request) => request switch
    {
        LoginPageRequest loginPageRequest => await HandleLoginPage(loginPageRequest),
        LoginAttemptRequest loginAttemptRequest => await HandleLoginAttempt(loginAttemptRequest),
        LogoutPageRequest logoutPageRequest => await HandleLogoutPage(logoutPageRequest),
        RegisterPageRequest registerPageRequest => await HandleRegisterPage(registerPageRequest),
        RegisterUserRequest registerUserRequest => await HandleRegisterUser(registerUserRequest),
        _ => new PageResult(new ErrorPage(request))
    };

    private async Task<RouteResult?> HandleRegisterPage(RegisterPageRequest request)
    {
        UserDetailsDto? userDetails = request.UserDetails;
        string errorMessage = request.ErrorMessage ?? "";
        return new PageResult(new RegistrationPage(userDetails, errorMessage));
    }

    private async Task<RouteResult?> HandleRegisterUser(RegisterUserRequest request)
    {
        UserDetailsDto userDetails = request.UserDetails;
        try
        {
            UserDto user = await _authService.CreateUserAsync(userDetails);
            return new RedirectResult(new SuccesfulRegistrationRequest(user));
        }
        catch (Exception e)
        {
            return new RedirectResult(new RegisterPageRequest(userDetails, e.Message));
        }
    }

    private async Task<RouteResult?> HandleLogoutPage(LogoutPageRequest request)
    {
        return new PageResult(new LogoutPage());
    }

    private async Task<RouteResult?> HandleLoginAttempt(LoginAttemptRequest request)
    {
        string userName = request.UserName;
        string password = request.Password;
        UserDto? user = await _authService.LoginUser(userName, password);
        if (user == null)
        {
            return new RedirectResult(new MessageRequest("Failed to sign in."));
        }
        return new RedirectResult(new SuccessfulLoginRequest(user));
    }

    private async Task<RouteResult?> HandleLoginPage(LoginPageRequest request)
    {
        return new PageResult(new LoginPage());
    }
}
