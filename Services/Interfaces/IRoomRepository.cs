using Entities;

namespace Services.Interfaces;

public interface IRoomRepository
{
    Task AddRoomAsync(Room room);
    Task<List<Feature>> GetAllFeaturesAsync();
    public Task<List<Room>> GetAllRoomsAsync();
    Task<List<Feature>> GetFeaturesByIdAsync(List<int> featureIds);
    public Task<Room?> GetRoomAsync(int id);
}
