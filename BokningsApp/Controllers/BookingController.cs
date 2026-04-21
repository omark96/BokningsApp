using BokningsApp.Pages;
using BokningsApp.Requests;
using BokningsApp.Router;
using Entities;
using Services.Interfaces;

namespace BokningsApp.Controllers;

internal class BookingController : IPageController
{
    private readonly IWeeklyGridService _weeklyGridService;
    private readonly IRoomService _roomService;

    public BookingController(IWeeklyGridService weeklyGridService, IRoomService roomService)
    {
        _weeklyGridService = weeklyGridService;
        _roomService = roomService;
    }

    public async Task<RouteResult?> HandleRequest(PageRequest request) => request switch
    {
        DisplayBookingsRequest displayBookingsRequest => await HandleDisplayBookings(displayBookingsRequest),
        BookingFormRequest bookingFormRequest => await HandleBookingForm(bookingFormRequest),
        _ => null
    };

    private async Task<RouteResult?> HandleBookingForm(BookingFormRequest request)
    {
        int roomId = request.RoomId;
        DateOnly date = request.Date;
        Room? room = await _roomService.GetRoomAsync(roomId);
        if (room == null)
        {
            return new PageResult(new ErrorPage(request));
        }
        return new PageResult(new BookingFormPage(room, date));
    }

    private async Task<RouteResult?> HandleDisplayBookings(DisplayBookingsRequest request)
    {
        int year = request.Year;
        int week = request.Week;
        var grid = await _weeklyGridService.GetGridAsync(year, week);
        return new PageResult(new DisplayBookingsPage(grid));
    }
}