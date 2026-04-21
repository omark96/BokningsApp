using BokningsApp.Requests;
using BokningsApp.UIComponents.Form;
using Entities;

namespace BokningsApp.Pages;

internal class BookingFormPage : Page
{
    private readonly DateOnly _date;
    private readonly Room _room;
    private Form Form { get; set; }
    private string _name = string.Empty;
    private bool ShouldReturn { get; set; }
    private bool ShouldSave { get; set; }

    public BookingFormPage(Room room, DateOnly date)
    {
        _date = date;
        _room = room;
        Form = new Form([
            new TextInput("Namn", _name, isRequired: true)
            ],
            [
                new Button("Back", () => ShouldReturn = true),
                new Button("Save", () => ShouldSave = true)
            ],
            y: 1
            );
    }

    public override void Draw()
    {
        Console.WriteLine($"Rum: {_room.Name}");
        Console.WriteLine($"Datum: {_date.ToString()}");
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
        if (ShouldSave && Form.IsAllInputValid())
        {
            var nameInput = (TextInput)Form.Items[0];
            _name = nameInput.GetParsedValue() ?? "";
            Console.Clear();
            Console.WriteLine(_name);
            Console.ReadKey();
        }
        ShouldSave = false;
        return null;
    }
}
