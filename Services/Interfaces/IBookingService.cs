using Entities;

namespace Services.Interfaces;

public interface IBookingService
{
    Task<Booking?> CreateBookingAsync(int roomId, DateOnly date, string bookerName);
    Task<List<Booking>> GetBookingsByDateRangeAsync(DateOnly start, DateOnly end);
}
