using Services.DTOs;
using Services.Interfaces;
using System.Globalization;

namespace Services;

public class QueryService(IBookingRepository bookingRepository) : IQueryService
{
    public async Task<RoomFillrateDto> GetRoomFillRateAsync(int year, int week)
    {
        (year, week) = CalculateYearAndWeek(year, week);
        DateOnly startOfWeek = ISOWeek.ToDateOnly(year, week, DayOfWeek.Monday);
        DateOnly endOfWeek = ISOWeek.ToDateOnly(year, week, DayOfWeek.Friday);

        var bookings = await bookingRepository
            .GetBookingsByDateRangeAsync(startOfWeek, endOfWeek);

        var rows = bookings
            .GroupBy(b => b.Room.Name)
            .Select(g => new RoomFillRateRowDto
            {
                RoomName = g.Key,
                BookedSlots = g.Count(),
                TotalSlots = 5,
                PercentFillRate = ((double)g.Count() / 5.0) * 100
            })
            .ToList();
        return new RoomFillrateDto
        {
            Rows = rows,
            Year = startOfWeek.Year,
            Week = ISOWeek.GetWeekOfYear(startOfWeek),
            TotalSlots = rows.Count * 5,
            FilledSlots = rows.Sum(r => r.BookedSlots),
            PercentFillRate = rows.Sum(r => r.PercentFillRate) / rows.Count
        };
    }
    public async Task<List<MostValuableBookerDto>> GetMostValuableBookersAsync()
    {
        return await bookingRepository.GetMostValuableBookersAsync();
    }
    public async Task<MostBookedRoomsDto> GetMostBookedRoomsInDateRangeAsync(int year, int week)
    {
        (year, week) = CalculateYearAndWeek(year, week);
        DateOnly startOfWeek = ISOWeek.ToDateOnly(year, week, DayOfWeek.Monday);
        DateOnly endOfWeek = ISOWeek.ToDateOnly(year, week, DayOfWeek.Friday);
        var bookers = await bookingRepository.GetMostBookedRoomsInDateRangeAsync(startOfWeek, endOfWeek);
        return new MostBookedRoomsDto
        {
            Year = year,
            Week = week,
            Rows = bookers
        };
    }

    public (int, int) CalculateYearAndWeek(int year, int week)
    {
        DateTime today = DateTime.Today;
        if (year == 0 && week == 0)
        {
            week = ISOWeek.GetWeekOfYear(today);
            year = today.Year;
        }
        else if (week == 0)
        {
            year--;
            week = ISOWeek.GetWeeksInYear(year);
        }
        else if (week == ISOWeek.GetWeeksInYear(year) + 1)
        {
            year++;
            week = 1;
        }
        else if (year == 0)
        {
            year = today.Year;
        }
        return (year, week);
    }

}
