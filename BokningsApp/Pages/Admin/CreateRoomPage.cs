using BokningsApp.Requests;
using BokningsApp.Requests.Admin;
using BokningsApp.UIComponents.Form;

namespace BokningsApp.Pages.Admin;

internal class CreateRoomPage : Page
{
    private Form Form { get; set; } = null!;
    private string _name = string.Empty;
    private bool ShouldReturn { get; set; }
    private bool ShouldSave { get; set; }
    public CreateRoomPage() { }


    public override void Draw()
    {
        Console.WriteLine("Enter the info for the new room");
        Form.Draw();
    }
    public override void Init()
    {
        Form = new Form([
        new TextInput("Name", _name, isRequired: true)
        ],
        [
            new Button("Back", () => ShouldReturn = true),
                new Button("Save", () => ShouldSave =   true)
        ],
        y: 1
        );
    }

    public override PageRequest? Update()
    {
        ConsoleKeyInfo input = Console.ReadKey(true);
        Form.HandleInput(input);
        if (ShouldReturn)
        {
            return new ManageRoomsRequest();
        }
        if (ShouldSave && Form.IsAllInputValid())
        {
            var nameInput = (TextInput)Form.Items[0];
            _name = nameInput.GetParsedValue() ?? "";
            return new CreateRoomRequest(_name);
        }
        ShouldSave = false;
        return null;
    }
}
