using Entities;
using Microsoft.EntityFrameworkCore;
using Services.DTOs;
using Services.Interfaces;

namespace EFCore.Repositories;

public class BookingRepository(BookingDBContext context) : IBookingRepository
{
    public async Task AddBookingAsync(Booking booking)
    {
        await context.Bookings.AddAsync(booking);
        await context.SaveChangesAsync();
    }

    public async Task<Booking?> GetBookingAsync(int bookingId)
    {
        return await context.Bookings
            .Include(b => b.User)
            .ThenInclude(u => u.UserProfile)
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => b.Id == bookingId);
    }

    public async Task<Booking?> GetBookingByRoomAndDateAsync(int roomId, DateOnly date)
    {
        return await context.Bookings
            .Include(b => b.User)
            .ThenInclude(u => u.UserProfile)
            .Include(b => b.Room)
            .FirstOrDefaultAsync(b => (b.RoomId == roomId && b.Date == date));
    }

    public async Task<List<Booking>> GetBookingsByDateRangeAsync(DateOnly start, DateOnly end)
    {
        return await context.Bookings
            .Include(b => b.User)
            .ThenInclude(b => b.UserProfile)
            .Include(b => b.Room)
            .Where(b => b.Date >= start && b.Date <= end)
            .ToListAsync();
    }

    public async Task<List<Booking>> GetBookingsByUserIdAsync(int userId)
    {
        return await context.Bookings
            .Include(b => b.User)
            .ThenInclude(b => b.UserProfile)
            .Include(b => b.Room)
            .Where(b => b.UserId == userId)
            .ToListAsync();
    }

    public async Task<List<MostBookedRoomRowDto>> GetMostBookedRoomsInDateRangeAsync(DateOnly startOfWeek, DateOnly endOfWeek)
    {
        return await context.Bookings
            .Include(b => b.Room)
            .Where(b => b.Date >= startOfWeek && b.Date <= endOfWeek)
            .GroupBy(b => b.Room.Name)
            .Select(g => new MostBookedRoomRowDto
            {
                RoomName = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(dto => dto.Count)
            .ToListAsync();
    }

    public async Task<List<MostValuableBookerDto>> GetMostValuableBookersAsync()
    {
        return await context.Bookings
            .Include(b => b.User)
            .ThenInclude(u => u.UserProfile)
            .GroupBy(b => b.User.UserProfile.Name)
            .Select(g => new MostValuableBookerDto
            {
                Name = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(mvb => mvb.Count)
            .ToListAsync();
    }

    public async Task RemoveBookingAsync(Booking booking)
    {
        context.Bookings.Remove(booking);
        await context.SaveChangesAsync();
    }
}
