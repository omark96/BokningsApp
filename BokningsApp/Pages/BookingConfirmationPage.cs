using BokningsApp.Requests;
using Services.DTOs;

namespace BokningsApp.Pages;

internal class BookingConfirmationPage : Page
{
    private BookingDto _booking;

    public BookingConfirmationPage(BookingDto booking)
    {
        _booking = booking;
    }

    public override void Draw()
    {
        Console.WriteLine($"Tack för din bokning, {_booking.BookerName}!");
        Console.WriteLine($"Rum: {_booking.RoomName}");
        Console.WriteLine($"Datum: {_booking.Date}");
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