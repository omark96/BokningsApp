namespace BokningsApp.UIComponents.Form;

internal abstract class Input : IUIElement
{
    public bool IsSelected { get; set; }
    protected string Text { get; set; } = string.Empty;
    protected bool IsRequired { get; set; }
    protected string FieldName { get; set; }
    protected bool IsSecret { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }

    public Input(string fieldName, int x = 0, int y = 0, bool isRequired = false, string text = "", int width = 30, bool isSecret = false)
    {
        Text = text;
        FieldName = fieldName;
        IsRequired = isRequired;
        IsSecret = isSecret;
        Width = width;
        X = x;
        Y = y;
    }

    public virtual bool IsValidInput()
    {
        if (IsRequired && Text.Length < 1)
        {
            return false;
        }
        return true;
    }

    public virtual void Draw()
    {
        if (IsSelected)
        {
            if (IsValidInput())
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
        }
        else if (!IsValidInput())
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
        }
        Console.SetCursorPosition(X, Y);
        Console.Write($"┌{new string('─', Width - 2)}┐");
        Console.SetCursorPosition(X + 2, Y);
        Console.Write($"{FieldName}{(IsRequired ? "*" : "")}");
        Console.SetCursorPosition(X, Y + 1);
        if (IsSecret)
        {
            Console.Write($"│ {new string('*', Text.Length).PadRight(Width - 4)} │");
        }
        else
        {
            Console.Write($"│ {$"{Text}".PadRight(Width - 4)} │");
        }
        Console.SetCursorPosition(X, Y + 2);
        Console.Write($"└{new string('─', Width - 2)}┘");
        Console.ResetColor();

    }

    public virtual void HandleInput(ConsoleKeyInfo keyInfo)
    {
        char inputChar = keyInfo.KeyChar;
        if (char.IsAsciiLetterOrDigit(inputChar) || char.IsSymbol(inputChar) || char.IsPunctuation(inputChar) || inputChar == ' ')
        {
            Text += inputChar;
        }
        if (keyInfo.Key == ConsoleKey.Backspace)
        {
            if (Text.Length > 0)
            {
                Text = Text.Substring(0, Text.Length - 1);
            }
        }
    }
}

internal abstract class Input<T> : Input
{
    public T Value { get; set; }
    protected Input(string fieldName, T value, int x = 0, int y = 0, bool isRequired = false, string text = "", int width = 30, bool isSecret = false)
        : base(fieldName, x, y, isRequired, text, width, isSecret)
    {
        Value = value;
    }


    public abstract T? GetParsedValue();
}