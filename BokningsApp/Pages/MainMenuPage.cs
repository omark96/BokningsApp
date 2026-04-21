using BokningsApp.Requests;
using BokningsApp.Requests.Admin;
using BokningsApp.UIComponents;

namespace BokningsApp.Pages;

internal class MainMenuPage : Page
{
    NavMenu Menu { get; set; }

    public MainMenuPage()
    {
        Menu = new NavMenu([
            new NavOption("Display bookings", new DisplayBookingsRequest()),
            new NavOption("Test page", new TestPageRequest()),
            new NavOption("Admin", new AdminMenuRequest()),
            ]);
    }

    public override void Draw()
    {
        Menu.Draw();
    }

    public override PageRequest? Update()
    {
        var input = Console.ReadKey().Key;
        return Menu.HandleInput(input);
    }
}
