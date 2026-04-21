namespace BokningsApp.UIComponents.Form;

internal class Form
{

    public List<IUIElement> Items { get; set; } = [];
    public int X { get; set; }
    public int Y { get; set; }
    public int SelectedIndex { get; set; }
    public IUIElement SelectedItem => Items[SelectedIndex];
    public Form(List<Input> inputs, List<Button> buttons, int x = 0, int y = 0)
    {
        foreach (var input in inputs)
        {
            Items.Add(input);
        }

        foreach (var button in buttons)
        {
            Items.Add(button);
        }

        X = x;
        Y = y;
        int elementCount = 0;
        foreach (var item in Items)
        {
            item.X = X;
            item.Y = Y + 3 * elementCount + 2;
            elementCount++;
        }
        SelectedItem.IsSelected = true;
    }

    public void Draw()
    {
        foreach (var item in Items)
        {
            item.Draw();
        }
    }

    public void HandleInput(ConsoleKeyInfo keyInfo)
    {
        SelectedItem.HandleInput(keyInfo);
        switch (keyInfo.Key)
        {
            case ConsoleKey.DownArrow:
                SelectedItem.IsSelected = false;
                SelectedIndex++;
                if (SelectedIndex >= Items.Count)
                {
                    SelectedIndex = Items.Count - 1;
                }
                SelectedItem.IsSelected = true;
                break;
            case ConsoleKey.UpArrow:
                SelectedItem.IsSelected = false;
                SelectedIndex--;
                if (SelectedIndex < 0)
                {
                    SelectedIndex = 0;
                }
                SelectedItem.IsSelected = true;
                break;
        }
    }
    public bool IsAllInputValid()
    {
        foreach (var item in Items)
        {
            if (item is Input input)
            {
                if (!input.IsValidInput())
                {
                    return false;
                }
            }
        }
        return true;
    }
}
