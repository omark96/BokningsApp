namespace BokningsApp.UIComponents.Form;

internal class TextInput : Input<string>
{
    public TextInput(string fieldName, string? value, int x = 0, int y = 0, bool isRequired = false, string text = "", int width = 30) : base(fieldName, value, x, y, isRequired, text, width)
    {
        if (value != null)
        {
            Text = value;
        }
    }

    public override string? GetParsedValue()
    {
        return Text;
    }
}
