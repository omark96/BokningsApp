using BokningsApp.Controllers;
using BokningsApp.Pages;
using BokningsApp.Requests;
using BokningsApp.Requests.Admin;
using Microsoft.Extensions.DependencyInjection;

namespace BokningsApp.Router;

internal class PageRouter
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly Dictionary<Type, Type> _routes;

    public PageRouter(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;

        _routes = new Dictionary<Type, Type>
        {
            {typeof(MainMenuPageRequest), typeof(MenuController)},
            {typeof(DisplayRoomsRequest), typeof(RoomController)},
            {typeof(DisplayBookingsRequest), typeof(BookingController)},
            {typeof(BookingFormRequest), typeof(BookingController)},
            {typeof(CreateBookingRequest), typeof(BookingController)},
            {typeof(TestPageRequest), typeof(TestController)},
            {typeof(AdminMenuRequest), typeof(AdminController)},
            {typeof(ManageRoomsRequest), typeof(RoomController)},
            {typeof(CreateRoomFormRequest), typeof(RoomController)},
            {typeof(CreateRoomRequest), typeof(RoomController)},
        };
    }

    public async Task<Page> RouteAsync(PageRequest request)
    {
        // Skapar ett nytt scope som används för den här requesten
        using var scope = _scopeFactory.CreateScope();

        RouteResult? result;
        if (_routes.TryGetValue(request.GetType(), out Type? controllerType))
        {
            var controller = (IPageController)scope.ServiceProvider.GetRequiredService(controllerType);
            result = await controller.HandleRequest(request);
        }
        else
        {
            var controller = (IPageController)scope.ServiceProvider.GetRequiredService<ErrorController>();
            result = await controller.HandleRequest(request);
        }
        if (result is PageResult pageResult)
        {
            return pageResult.Page;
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
}
