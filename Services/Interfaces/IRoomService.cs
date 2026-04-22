using Entities;

namespace Services.Interfaces;

public interface IRoomService
{
    Task<Room?> AddRoomAsync(string name, int seats, List<int> featureIds);
    Task<List<Feature>> GetAllFeaturesAsync();
    public Task<List<Room>> GetAllRoomsAsync();
    public Task<Room?> GetRoomAsync(int id);
}
