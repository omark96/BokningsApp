using Entities;
using Services.Interfaces;

namespace Services;

public class RoomService(IRoomRepository roomRepository) : IRoomService
{
    public async Task<List<Room>> GetAllRoomsAsync()
    {
        return await roomRepository.GetAllRoomsAsync();
    }

    public async Task<Room?> GetRoomAsync(int id)
    {
        return await roomRepository.GetRoomAsync(id);
    }
}
