using Entities;

namespace Services.Interfaces;

public interface IRoomService
{
    public Task<List<Room>> GetAllRoomsAsync();
    public Task<Room?> GetRoomAsync(int id);
}
