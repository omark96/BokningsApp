using Entities;

namespace Services.Interfaces;

public interface IBookingRepository
{
    Task AddBookingAsync(Booking booking);
    Task<List<Booking>> GetBookingsByDateRangeAsync(DateOnly start, DateOnly end);
}
