namespace BokningsApp.UIComponents.Form;

internal class IntInput : Input<int?>
{
    public IntInput(string fieldName, int? value, int x = 0, int y = 0, bool isRequired = false, string text = "", int width = 30) : base(fieldName, value, x, y, isRequired, text, width)
    {
    }

    public override int? GetParsedValue()
    {
        if (int.TryParse(Text, out int parsedInt))
        {
            return parsedInt;
        }
        return null;
    }

    public override bool IsValidInput()
    {
        if (!IsRequired && Text == "")
        {
            return true;
        }
        return int.TryParse(Text, out int parsedInt);
    }
}
