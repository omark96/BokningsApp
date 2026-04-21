using BokningsApp.Requests;
using BokningsApp.Requests.Admin;
using BokningsApp.UIComponents;

namespace BokningsApp.Pages.Admin;

internal class AdminMenuPage : Page
{
    NavMenu Menu { get; set; }
    public AdminMenuPage()
    {
        Menu = new NavMenu([
            new NavOption("Manage rooms", new ManageRoomsRequest()),
            new NavOption("Main menu", new MainMenuPageRequest())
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
