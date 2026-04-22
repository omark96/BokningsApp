using Entities;

namespace Services.Interfaces;

public interface IBookingRepository
{
    Task AddBookingAsync(Booking booking);
    Task<Booking?> GetBookingAsync(int bookingId);
    Task<Booking?> GetBookingByRoomAndDateAsync(int roomId, DateOnly date);
    Task<List<Booking>> GetBookingsByDateRangeAsync(DateOnly start, DateOnly end);
    Task<List<Booking>> GetBookingsByUserIdAsync(int userId);
    Task RemoveBookingAsync(Booking booking);
}
