using EFCore;
using Microsoft.EntityFrameworkCore;

namespace BokningsApp;

internal class Program
{
    static void Main(string[] args)
    {
        using (var context = new BookingDBContext())
        {
            foreach (var booker in context.Bookers)
            {
                Console.WriteLine(booker.Name);
            }
            foreach (var room in context.Rooms)
            {
                Console.WriteLine(room.Name);
            }
            foreach (var booking in context.Bookings.Include(b => b.Booker).Include(b => b.Room))
            {
                Console.WriteLine(booking.Booker.Name + " - " + booking.Room.Name);
            }
        }
    }
}
