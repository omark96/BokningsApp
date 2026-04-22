using Entities;
using Services.DTOs;
using Services.Interfaces;

namespace Services;

public class BookingService(IBookingRepository bookingRepository, IRoomRepository roomRepository, IUserRepository userRepository) : IBookingService
{
    public async Task<BookingDto?> CreateBookingAsync(int roomId, UserDto userDto, DateOnly date)
    {
        Room? room = await roomRepository.GetRoomAsync(roomId);
        if (room == null)
        {
            return null;
        }
        User? user = await userRepository.GetUserAsync(userDto.UserId);
        if (user == null)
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
        return new BookingDto
        {
            BookingId = booking.Id,
            BookerName = userDto.Name,
            RoomName = room.Name,
            Date = date
        };
    }

    public async Task<BookingDto?> GetBookingByRoomAndDateAsync(int roomId, DateOnly date)
    {
        Booking? booking = await bookingRepository.GetBookingByRoomAndDateAsync(roomId, date);
        if (booking == null)
        {
            return null;
        }
        return new BookingDto
        {
            BookingId = booking.Id,
            BookerName = booking.User.UserProfile.Name,
            RoomName = booking.Room.Name,
            Date = booking.Date
        };
    }

    public async Task<List<Booking>> GetBookingsByDateRangeAsync(DateOnly start, DateOnly end)
    {
        return await bookingRepository.GetBookingsByDateRangeAsync(start, end);
    }

    public async Task<List<BookingDto>> GetBookingsByUserIdAsync(int userId)
    {
        List<Booking> bookings = await bookingRepository.GetBookingsByUserIdAsync(userId);

        return bookings.Select(b => new BookingDto
        {
            RoomName = b.Room.Name,
            Date = b.Date,
            BookingId = b.Id,
            BookerName = b.User.UserProfile.Name
        })
        .ToList();
    }

    public async Task RemoveBookingAsync(int bookingId)
    {
        Booking? booking = await bookingRepository.GetBookingAsync(bookingId);
        if (booking == null)
        {
            throw new KeyNotFoundException();
        }
        await bookingRepository.RemoveBookingAsync(booking);
    }
}
