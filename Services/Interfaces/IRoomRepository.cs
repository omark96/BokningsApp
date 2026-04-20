using Entities;

namespace Services.Interfaces;

public interface IRoomRepository
{
    public Task<List<Room>> GetAllRoomsAsync();
    public Task<Room?> GetRoomAsync(int id);
}
