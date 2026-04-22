using BokningsApp.Requests;
using BokningsApp.Requests.Admin;
using BokningsApp.UIComponents.Form;
using Entities;

namespace BokningsApp.Pages.Admin;

internal class CreateRoomPage : Page
{
    private Form Form { get; set; } = null!;
    private string _name = string.Empty;
    private bool ShouldReturn { get; set; }
    private bool ShouldSave { get; set; }
    public List<Feature> Features { get; }

    public CreateRoomPage(List<Feature> features)
    {
        Features = features;
    }


    public override void Draw()
    {
        Console.WriteLine("Enter the info for the new room");
        Form.Draw();
    }
    public override void Init()
    {
        List<Input> inputs = new();
        inputs.Add(new TextInput("Name", _name, isRequired: true));
        foreach (var feature in Features)
        {
            inputs.Add(new BoolInput(feature.Name, false));
        }
        Form = new Form(inputs,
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
            List<int> featureIds = new();
            var nameInput = (TextInput)Form.Items[0];
            _name = nameInput.GetParsedValue() ?? "";
            for (int i = 0; i < Features.Count; i++)
            {
                var checkBox = (BoolInput)Form.Items[1 + i];
                if (checkBox.Value)
                {
                    featureIds.Add(Features[i].Id);
                }
            }
            return new CreateRoomRequest(_name, featureIds);
        }
        ShouldSave = false;
        return null;
    }
}
