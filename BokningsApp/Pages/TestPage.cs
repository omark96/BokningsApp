using BokningsApp.Requests;
using BokningsApp.UIComponents.Form;

namespace BokningsApp.Pages;

internal class TestPage : Page
{
    public Form Form { get; set; }
    public bool ShouldReturn { get; set; }
    public bool ShouldSave { get; set; }
    public string? Name { get; set; }
    public int? IntValue { get; set; }
    public int? IntValue2 { get; set; }

    public TestPage()
    {
        Form = new([
            new TextInput("Text input", Name),
            new IntInput("Int input", IntValue, isRequired: true),
            new IntInput("Int input 2", IntValue2),
            ],
            [
                new Button("Back", () => ShouldReturn = true),
                new Button("Save", () => ShouldSave = true)
            ]
            );
    }

    public override void Draw()
    {
        Form.Draw();
    }

    public override PageRequest? Update()
    {
        var input = Console.ReadKey();
        Form.HandleInput(input);
        if (ShouldReturn)
        {
            return new MainMenuPageRequest();
        }
        if (ShouldSave)
        {
            Console.Clear();
            var nameField = (Input<string>)Form.Items[0];
            Name = nameField.GetParsedValue();
            var intField = (Input<int?>)Form.Items[1];
            IntValue = intField.GetParsedValue();
            Console.WriteLine(Name ?? "Invalid");
            Console.WriteLine(IntValue?.ToString() ?? "Invalid");
            Console.ReadKey();
            ShouldSave = false;
        }
        return null;
    }
}
