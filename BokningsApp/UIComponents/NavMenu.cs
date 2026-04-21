using BokningsApp.Requests;

namespace BokningsApp.UIComponents;

internal class NavMenu
{
    List<NavOption> NavOptions { get; set; }
    public PageRequest SelectedOption => NavOptions[_selectedIndex].Request;
    int _selectedIndex = 0;

    public NavMenu(List<NavOption> menuOptions)
    {
        NavOptions = menuOptions;
    }

    public void Draw()
    {
        for (int i = 0; i < NavOptions.Count; i++)
        {
            if (i == _selectedIndex)
            {
                Console.BackgroundColor = ConsoleColor.DarkGray;
            }
            Console.WriteLine(NavOptions[i].Text);
            Console.ResetColor();
        }
    }

    public void Next()
    {
        _selectedIndex += 1;
        if (_selectedIndex >= NavOptions.Count)
        {
            _selectedIndex = 0;
        }
    }

    public void Previous()
    {
        _selectedIndex -= 1;
        if (_selectedIndex < 0)
        {
            _selectedIndex = NavOptions.Count - 1;
        }
    }

    public PageRequest? HandleInput(ConsoleKey key)
    {
        if (key == ConsoleKey.UpArrow)
        {
            Previous();
        }
        else if (key == ConsoleKey.DownArrow)
        {
            Next();
        }
        else if (key == ConsoleKey.Enter)
        {
            return SelectedOption;
        }
        return null;
    }
}
