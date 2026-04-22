using Entities;
using Services.Interfaces;

namespace Services;

public class BookingService(IBookingRepository bookingRepository, IRoomRepository roomRepository) : IBookingService
{
    public async Task<Booking?> CreateBookingAsync(int roomId, User user, DateOnly date)
    {
        Room? room = await roomRepository.GetRoomAsync(roomId);
        if (room == null)
        {
            return null;
        }
        Booking booking = new Booking
        {
            Date = date,
            Room = room,
            User = user
        };
        await bookingRepository.AddBookingAsync(booking);
        return booking;
    }

    public async Task<List<Booking>> GetBookingsByDateRangeAsync(DateOnly start, DateOnly end)
    {
        return await bookingRepository.GetBookingsByDateRangeAsync(start, end);
    }
}
