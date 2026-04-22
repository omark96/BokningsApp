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
    private readonly IBookingService _bookingService;

    public BookingController(IWeeklyGridService weeklyGridService, IRoomService roomService, IBookingService bookingService)
    {
        _weeklyGridService = weeklyGridService;
        _roomService = roomService;
        _bookingService = bookingService;
    }

    public async Task<RouteResult?> HandleRequest(PageRequest request) => request switch
    {
        DisplayBookingsRequest displayBookingsRequest => await HandleDisplayBookings(displayBookingsRequest),
        BookingFormRequest bookingFormRequest => await HandleBookingForm(bookingFormRequest),
        CreateBookingRequest createBookingRequest => await HandleCreateBooking(createBookingRequest),
        _ => null
    };

    private async Task<RouteResult?> HandleCreateBooking(CreateBookingRequest request)
    {
        int roomId = request.RoomId;
        DateOnly date = request.Date;
        User? user = request.User;
        if (user == null)
        {
            return new PageResult(new ErrorPage(request));
        }
        try
        {
            Booking? booking = await _bookingService.CreateBookingAsync(roomId, user, date);
            if (booking == null)
            {
                return new PageResult(new ErrorPage(request));
            }
            return new PageResult(new BookingConfirmationPage(booking));
        }
        catch
        {
            return new PageResult(new ErrorPage(request));
        }

    }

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