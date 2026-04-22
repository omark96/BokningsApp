using BokningsApp.Controllers;
using BokningsApp.Pages;
using BokningsApp.Pages.System;
using BokningsApp.Requests;
using BokningsApp.Requests.Admin;
using BokningsApp.Requests.Auth;
using Microsoft.Extensions.DependencyInjection;
using Services.DTOs;

namespace BokningsApp.Router;

internal class PageRouter
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly Dictionary<Type, Type> _routes;
    private UserDto? _user;

    public PageRouter(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;

        _routes = new Dictionary<Type, Type>
        {
            {typeof(MainMenuPageRequest), typeof(MenuController)},
            {typeof(DisplayRoomsRequest), typeof(RoomController)},
            {typeof(DisplayBookingsRequest), typeof(BookingController)},
            {typeof(DisplayUserBookingsRequest), typeof(BookingController)},
            {typeof(BookingFormRequest), typeof(BookingController)},
            {typeof(CreateBookingRequest), typeof(BookingController)},
            {typeof(EditBookingFormRequest), typeof(BookingController)},
            {typeof(DeleteBookingRequest), typeof(BookingController)},
            {typeof(TestPageRequest), typeof(TestController)},
            {typeof(AdminMenuRequest), typeof(AdminController)},
            {typeof(MostBookedRoomRequest), typeof(AdminController)},
            {typeof(RoomFillrateRequest), typeof(AdminController)},
            {typeof(MostValuableBookerRequest), typeof(AdminController)},
            {typeof(ManageRoomsRequest), typeof(RoomController)},
            {typeof(CreateRoomFormRequest), typeof(RoomController)},
            {typeof(CreateRoomRequest), typeof(RoomController)},
            {typeof(LoginAttemptRequest), typeof(AuthController)},
            {typeof(LoginPageRequest), typeof(AuthController)},
            {typeof(LogoutPageRequest), typeof(AuthController)},
            {typeof(RegisterPageRequest), typeof(AuthController)},
            {typeof(RegisterUserRequest), typeof(AuthController)},

        };
    }

    public async Task<Page> RouteAsync(PageRequest request)
    {
        // Skapar ett nytt scope som används för den här requesten
        using var scope = _scopeFactory.CreateScope();

        RouteResult? result;
        if (request is SuccessfulLoginRequest ||
            request is LogoutRequest ||
            request is SuccesfulRegistrationRequest)
        {
            return HandleAuth(request);
        }
        request.User = _user;
        if (_routes.TryGetValue(request.GetType(), out Type? controllerType))
        {
            var controller = (IPageController)scope.ServiceProvider.GetRequiredService(controllerType);
            result = await controller.HandleRequest(request);
        }
        else
        {
            var controller = (IPageController)scope.ServiceProvider.GetRequiredService<SystemController>();
            result = await controller.HandleRequest(request);
        }
        if (result is PageResult pageResult)
        {
            Page page = pageResult.Page;
            page.User = _user;
            page.Init();
            return page;
        }
        else if (result is RedirectResult redirectResult)
        {
            return await RouteAsync(redirectResult.Request);
        }
        else if (result is null)
        {
            return new ErrorPage(request);
        }

        throw new InvalidOperationException($"Unexpected route result type: {result?.GetType().Name}");
    }

    private Page HandleAuth(PageRequest request)
    {
        if (request is SuccessfulLoginRequest)
        {
            _user = request.User!;
            return new MessagePage($"Succesfully logged in as {_user.UserName}");
        }
        else if (request is LogoutRequest)
        {
            _user = null;
            return new MessagePage("Succesfully logged out!");
        }
        else if (request is SuccesfulRegistrationRequest)
        {
            _user = request.User!;
            return new MessagePage($"Succesfully registered user {_user.UserName}");
        }
        else
        {
            return new ErrorPage(request);
        }
    }
}
