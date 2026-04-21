using Entities;

namespace Services.Interfaces;

public interface IRoomRepository
{
    Task AddRoomAsync(Room room);
    public Task<List<Room>> GetAllRoomsAsync();
    public Task<Room?> GetRoomAsync(int id);
}
