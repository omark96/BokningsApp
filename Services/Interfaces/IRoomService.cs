using Entities;

namespace Services.Interfaces;

internal interface IRoomService
{
    public Task<Room?> GetRoomAsync(int id);
}
