using Entities;
using Services.Interfaces;

namespace Services;

public class BookingService(IBookingRepository bookingRepository) : IBookingService
{
    public async Task<List<Booking>> GetBookingsByDateRangeAsync(DateOnly start, DateOnly end)
    {
        return await bookingRepository.GetBookingsByDateRangeAsync(start, end);
    }
}
