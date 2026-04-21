using Entities;

namespace Services.Interfaces;

public interface IRoomService
{
    Task<Room?> AddRoomAsync(string name);
    public Task<List<Room>> GetAllRoomsAsync();
    public Task<Room?> GetRoomAsync(int id);
}
