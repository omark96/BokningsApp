using Entities;

namespace Services.Interfaces;

public interface IBookingService
{
    Task<List<Booking>> GetBookingsByDateRangeAsync(DateOnly start, DateOnly end);
}
