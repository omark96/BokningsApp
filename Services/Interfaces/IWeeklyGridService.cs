using Services.DTOs;

namespace Services.Interfaces;

public interface IWeeklyGridService
{
    Task<WeeklyGridDto> GetGridAsync(int year, int week);
}
