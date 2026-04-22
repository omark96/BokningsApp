using BokningsApp.Requests;
using BokningsApp.UIComponents.Form;
using Entities;

namespace BokningsApp.Pages;

internal class BookingFormPage : Page
{
    private readonly DateOnly _date;
    private readonly Room _room;
    private Form Form { get; set; } = null!;
    private bool ShouldReturn { get; set; }
    private bool ShouldSave { get; set; }

    public BookingFormPage(Room room, DateOnly date)
    {
        _date = date;
        _room = room;
    }

    public override void Draw()
    {
        Console.WriteLine($"Room: {_room.Name}");
        Console.WriteLine($"Date: {_date.ToString()}");
        Console.WriteLine($"Seats: {_room.Seats}");
        Console.WriteLine($"Features:");
        foreach (var feature in _room.Features)
        {
            Console.WriteLine($"\t{feature.Name}");
        }
        Form.Draw();
    }

    public override PageRequest? Update()
    {
        ConsoleKeyInfo input = Console.ReadKey(true);
        Form.HandleInput(input);
        if (ShouldReturn)
        {
            return new DisplayBookingsRequest();
        }
        if (ShouldSave)
        {
            return new CreateBookingRequest(_room.Id, _date);
        }
        ShouldSave = false;
        return null;
    }

    public override void Init()
    {
        Form = new Form(
        [],
        [
            new Button("Back", () => ShouldReturn = true),
            new Button("Book room", () => ShouldSave = true)
        ],
        y: _room.Features.Count + 2
        );
    }
}
