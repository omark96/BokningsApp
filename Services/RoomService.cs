using Entities;
using Services.Interfaces;

namespace Services;

public class RoomService(IRoomRepository roomRepository) : IRoomService
{
    public async Task<Room?> AddRoomAsync(string name, List<int> featureIds)
    {
        List<Feature> features = await roomRepository.GetFeaturesByIdAsync(featureIds);
        Room room = new Room
        {
            Name = name,
            Features = features
        };
        await roomRepository.AddRoomAsync(room);
        return room;
    }

    public async Task<List<Feature>> GetAllFeaturesAsync()
    {
        return await roomRepository.GetAllFeaturesAsync();
    }

    public async Task<List<Room>> GetAllRoomsAsync()
    {
        return await roomRepository.GetAllRoomsAsync();
    }

    public async Task<Room?> GetRoomAsync(int id)
    {
        return await roomRepository.GetRoomAsync(id);
    }
}
