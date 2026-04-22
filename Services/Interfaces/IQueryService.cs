using Services.DTOs;

namespace Services.Interfaces;

public interface IQueryService
{
    Task<MostBookedRoomsDto> GetMostBookedRoomsInDateRangeAsync(int year, int week);
    Task<List<MostValuableBookerDto>> GetMostValuableBookersAsync();
    Task<RoomFillrateDto> GetRoomFillRateAsync(int year, int week);
}