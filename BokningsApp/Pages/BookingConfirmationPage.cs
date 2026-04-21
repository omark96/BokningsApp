using BokningsApp.Requests;
using Entities;

namespace BokningsApp.Pages;

internal class BookingConfirmationPage : Page
{
    private Booking booking;

    public BookingConfirmationPage(Booking booking)
    {
        this.booking = booking;
    }

    public override void Draw()
    {
        Console.WriteLine($"Tack för din bokning, {booking.Booker.Name}!");
        Console.WriteLine($"Rum: {booking.Room.Name}");
        Console.WriteLine($"Datum: {booking.Date}");
        Console.WriteLine();
        Console.WriteLine($"Tryck ENTER för att gå tillbaks till menyn");
    }

    public override PageRequest? Update()
    {
        if (Console.ReadKey().Key == ConsoleKey.Enter)
        {
            return new MainMenuPageRequest();
        }
        return null;
    }
}