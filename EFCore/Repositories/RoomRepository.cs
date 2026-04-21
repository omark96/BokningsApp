using Entities;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;

namespace EFCore.Repositories;

public class RoomRepository(BookingDBContext context) : IRoomRepository
{
    public async Task AddRoomAsync(Room room)
    {
        await context.Rooms.AddAsync(room);
        await context.SaveChangesAsync();
    }

    public async Task<List<Room>> GetAllRoomsAsync()
    {
        return await context.Rooms
            .Include(r => r.Bookings)
            .ToListAsync();
    }

    public async Task<Room?> GetRoomAsync(int id)
    {
        return await context.Rooms
            .Include(r => r.Bookings)
            .FirstOrDefaultAsync(r => r.Id == id);
    }
}
