using Entities;
using Services.DTOs;

namespace Services.Interfaces;

public interface IBookingRepository
{
    Task AddBookingAsync(Booking booking);
    Task<Booking?> GetBookingAsync(int bookingId);
    Task<Booking?> GetBookingByRoomAndDateAsync(int roomId, DateOnly date);
    Task<List<Booking>> GetBookingsByDateRangeAsync(DateOnly start, DateOnly end);
    Task<List<Booking>> GetBookingsByUserIdAsync(int userId);
    Task<List<MostBookedRoomRowDto>> GetMostBookedRoomsInDateRangeAsync(DateOnly startOfWeek, DateOnly endOfWeek);
    Task<List<MostValuableBookerDto>> GetMostValuableBookersAsync();
    Task RemoveBookingAsync(Booking booking);
}
