using Entities;
using Services.Interfaces;

namespace Services;

public class RoomService(IRoomRepository roomRepository) : IRoomService
{
    public Task<Room?> GetRoomAsync(int id)
    {
        return roomRepository.GetRoomAsync(id);
    }
}
