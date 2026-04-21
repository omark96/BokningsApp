using BokningsApp.Requests;
using BokningsApp.UIComponents;

namespace BokningsApp.Pages;

internal class MainMenuPage : Page
{
    NavMenu Menu { get; set; }

    public MainMenuPage()
    {
        Menu = new NavMenu([
            new NavOption("Display rooms", new DisplayRoomsRequest()),
            new NavOption("Display bookings", new DisplayBookingsRequest()),
            new NavOption("Test page", new TestPageRequest())
            ]);
    }

    public override void Draw()
    {
        Menu.Draw();
    }

    public override PageRequest? Update()
    {
        var input = Console.ReadKey().Key;
        if (input == ConsoleKey.UpArrow)
        {
            Menu.Previous();
        }
        else if (input == ConsoleKey.DownArrow)
        {
            Menu.Next();
        }
        else if (input == ConsoleKey.Enter)
        {
            return Menu.SelectedOption;
        }
        return null;
    }
}
