using BokningsApp.Pages;
using BokningsApp.Requests;
using BokningsApp.Router;
using Services.Interfaces;

namespace BokningsApp.Controllers;

internal class BookingController : IPageController
{
    private readonly IWeeklyGridService _weeklyGridService;

    public BookingController(IWeeklyGridService weeklyGridService)
    {
        _weeklyGridService = weeklyGridService;
    }

    public async Task<RouteResult?> HandleRequest(PageRequest request) => request switch
    {
        DisplayBookingsRequest displayBookingsRequest => await HandleDisplayBookings(displayBookingsRequest),
        _ => null
    };

    private async Task<RouteResult?> HandleDisplayBookings(DisplayBookingsRequest request)
    {
        (int year, int week) = request.Data;
        var grid = await _weeklyGridService.GetGridAsync(year, week);
        return new PageResult(new DisplayBookingsPage(grid, year, week));
    }
}