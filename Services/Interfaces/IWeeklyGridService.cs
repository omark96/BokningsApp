using Services.DTOs;

namespace Services.Interfaces;

public interface IWeeklyGridService
{
    Task<List<RoomWeeklyRowDto>> GetGridAsync(int year, int week);
}
