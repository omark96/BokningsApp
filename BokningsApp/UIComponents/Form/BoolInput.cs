namespace BokningsApp.UIComponents.Form;

internal class BoolInput : Input<bool>
{
    public BoolInput(string fieldName, bool value, int x = 0, int y = 0, bool isRequired = false, string text = "", int width = 30) : base(fieldName, value, x, y, isRequired, text, width)
    {
        Value = value;
    }

    public override bool GetParsedValue()
    {
        return Value;
    }

    public override void HandleInput(ConsoleKeyInfo keyInfo)
    {
        if (keyInfo.Key == ConsoleKey.Enter)
        {
            Value = !Value;
        }
    }

    public override void Draw()
    {
        if (IsSelected)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
        }
        Console.WriteLine();
        Console.WriteLine($"{FieldName}: [{(Value ? "X" : " ")}]");
        Console.WriteLine();
        Console.ResetColor();
    }
}
