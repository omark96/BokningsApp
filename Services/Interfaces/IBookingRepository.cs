using Entities;

namespace Services.Interfaces;

public interface IBookingRepository
{
    Task<List<Booking>> GetBookingsByDateRangeAsync(DateOnly start, DateOnly end);
}
