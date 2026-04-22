using BokningsApp.Requests;
using BokningsApp.UIComponents.Form;
using Services.DTOs;

namespace BokningsApp.Pages;

internal class DisplayUserBookings : Page
{
    public List<BookingDto> Bookings { get; }
    public Table<BookingDto> Table { get; set; } = null!;
    public DisplayUserBookings(List<BookingDto> bookings)
    {
        Bookings = bookings;
    }

    public override void Init()
    {
        string title = $"{User!.Name}s bookings";
        string header =
            $"{"#".PadRight(3)}" +
            $"{"Room name".PadRight(20)}" +
            $"{"Date".PadRight(15)}";

        Table = new(
            title,
            header,
            Bookings,
            (b, i) => $"{(i + 1).ToString().PadRight(3)}{b.RoomName.PadRight(20)}{b.Date.ToString().PadRight(15)}"
            );
    }

    public override void Draw()
    {
        Table.Draw();
    }

    public override PageRequest? Update()
    {
        ConsoleKey input = Console.ReadKey().Key;
        if (input == ConsoleKey.C)
        {
            return new MainMenuPageRequest();
        }
        return null;
    }
}
