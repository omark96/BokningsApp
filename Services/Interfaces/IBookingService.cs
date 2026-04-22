using Entities;
using Services.DTOs;

namespace Services.Interfaces;

public interface IBookingService
{
    Task<BookingDto?> CreateBookingAsync(int roomId, UserDto user, DateOnly date);
    Task<BookingDto?> GetBookingByRoomAndDateAsync(int roomId, DateOnly date);
    Task<List<Booking>> GetBookingsByDateRangeAsync(DateOnly start, DateOnly end);
    Task<List<BookingDto>> GetBookingsByUserIdAsync(int userId);
    Task RemoveBookingAsync(int bookingId);
}
