using Entities;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;

namespace EFCore.Repositories;

public class BookingRepository(BookingDBContext context) : IBookingRepository
{
    public async Task AddBookingAsync(Booking booking)
    {
        await context.Bookings.AddAsync(booking);
        await context.SaveChangesAsync();
    }

    public async Task<List<Booking>> GetBookingsByDateRangeAsync(DateOnly start, DateOnly end)
    {
        return await context.Bookings
            .Include(b => b.Booker)
            .Include(b => b.Room)
            .Where(b => b.Date >= start && b.Date <= end)
            .ToListAsync();
    }
}
