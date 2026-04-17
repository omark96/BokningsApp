using Entities;

namespace Services.Interfaces;

public interface IRoomRepository
{
    public Task<Room?> GetRoomAsync(int id);
}
