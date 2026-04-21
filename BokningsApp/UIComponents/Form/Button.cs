namespace BokningsApp.UIComponents.Form;

internal class Button : IUIElement
{
    public string Text { get; set; } = string.Empty;
    public bool IsSelected { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public Action HandleClick { get; set; }

    public Button(string text, Action handleClick, int x = 0, int y = 0)
    {
        Text = text;
        X = x;
        Y = y;
        HandleClick = handleClick;
    }

    public void Draw()
    {
        if (IsSelected)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
        }
        Console.SetCursorPosition(X, Y);
        Console.Write($"┌{new string('─', Text.Length + 2)}┐");
        Console.SetCursorPosition(X, Y + 1);
        Console.Write($"│ {Text} │");
        Console.SetCursorPosition(X, Y + 2);
        Console.Write($"└{new string('─', Text.Length + 2)}┘");
        Console.ResetColor();
    }

    public void HandleInput(ConsoleKeyInfo keyInfo)
    {
        if (keyInfo.Key == ConsoleKey.Enter)
        {
            HandleClick();
        }
    }
}
