using BokningsApp.Pages;
using BokningsApp.Pages.System;
using BokningsApp.Requests;
using BokningsApp.Requests.System;
using BokningsApp.Router;
using Entities;
using Services.DTOs;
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
        DisplayUserBookingsRequest displayUserBookingsRequest => await HandleDisplayUserBookings(displayUserBookingsRequest),
        BookingFormRequest bookingFormRequest => await HandleBookingForm(bookingFormRequest),
        CreateBookingRequest createBookingRequest => await HandleCreateBooking(createBookingRequest),
        EditBookingFormRequest editBookingFormRequest => await HandleEditBookingForm(editBookingFormRequest),
        DeleteBookingRequest deleteBookingRequest => await HandleDeleteBooking(deleteBookingRequest),
        _ => null
    };

    private async Task<RouteResult?> HandleDisplayUserBookings(DisplayUserBookingsRequest request)
    {
        int userId = request.User!.UserId;
        List<BookingDto> bookings = await _bookingService.GetBookingsByUserIdAsync(userId);
        return new PageResult(new DisplayUserBookings(bookings));
    }

    private async Task<RouteResult?> HandleDeleteBooking(DeleteBookingRequest request)
    {
        int bookingId = request.BookingId;
        try
        {
            await _bookingService.RemoveBookingAsync(bookingId);
        }
        catch (KeyNotFoundException)
        {
            return new RedirectResult(new ErrorPageRequest("Could not find a booking with that id."));
        }
        return new PageResult(new MessagePage("Succesfully removed booking"));
    }

    private async Task<RouteResult?> HandleEditBookingForm(EditBookingFormRequest request)
    {
        int roomId = request.RoomId;
        DateOnly date = request.Date;
        BookingDto? booking = await _bookingService.GetBookingByRoomAndDateAsync(roomId, date);
        if (booking == null)
        {
            return new RedirectResult(new ErrorPageRequest("No booking found"));
        }
        return new PageResult(new EditBookingFormPage(booking));
    }

    private async Task<RouteResult?> HandleCreateBooking(CreateBookingRequest request)
    {
        int roomId = request.RoomId;
        DateOnly date = request.Date;
        UserDto? user = request.User;
        if (user == null)
        {
            return new PageResult(new ErrorPage(request));
        }
        try
        {
            BookingDto? booking = await _bookingService.CreateBookingAsync(roomId, user, date);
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