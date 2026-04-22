using Entities;
using Services.DTOs;
using Services.Interfaces;
using System.Globalization;

namespace Services;

public class WeeklyGridService(IRoomRepository roomRepository, IBookingRepository bookingRepository) : IWeeklyGridService
{
    public async Task<WeeklyGridDto> GetGridAsync(int year, int week)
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
        DateOnly startOfWeek = ISOWeek.ToDateOnly(year, week, DayOfWeek.Monday);
        DateOnly endOfWeek = ISOWeek.ToDateOnly(year, week, DayOfWeek.Friday);

        List<Room> rooms = await roomRepository.GetAllRoomsAsync();
        List<Booking> bookings = await bookingRepository.GetBookingsByDateRangeAsync(startOfWeek, endOfWeek);

        var rows = rooms.Select(r => new RoomWeeklyRowDto
        {
            RoomId = r.Id,
            RoomName = r.Name,
            BookingSlots = CreateBookingSlots(r.Bookings.ToList(), startOfWeek, endOfWeek)
        })
        .ToList();

        var grid = new WeeklyGridDto
        {
            Year = year,
            Week = week,
            Rows = rows
        };

        return grid;
    }

    private List<BookingSlotDto> CreateBookingSlots(List<Booking> bookings, DateOnly startOfWeek, DateOnly endOfWeek)
    {
        List<BookingSlotDto> bookingSlots = new();
        for (DateOnly day = startOfWeek; day <= endOfWeek; day = day.AddDays(1))
        {
            Booking? booking = bookings.FirstOrDefault(b => b.Date == day);
            if (booking != null)
            {
                bookingSlots.Add(new BookingSlotDto
                {
                    UserId = booking.UserId,
                    UserName = booking.User.UserProfile.Name,
                    IsBooked = true,
                    Date = day
                });
            }
            else
            {
                bookingSlots.Add(new BookingSlotDto
                {
                    Date = day
                });
            }
        }
        return bookingSlots;
    }
}
