using Entities;

namespace Services.Interfaces;

public interface IBookingService
{
    Task<Booking?> CreateBookingAsync(int roomId, User user, DateOnly date);
    Task<List<Booking>> GetBookingsByDateRangeAsync(DateOnly start, DateOnly end);
}
