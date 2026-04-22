using BokningsApp.Requests;
using BokningsApp.Requests.Admin;
using BokningsApp.UIComponents;

namespace BokningsApp.Pages.Admin;

internal class AdminMenuPage : Page
{
    NavMenu Menu { get; set; } = null!;
    public AdminMenuPage() { }

    public override void Draw()
    {
        Menu.Draw();
    }
    public override void Init()
    {
        Menu = new NavMenu([
            new NavOption("Manage rooms", new ManageRoomsRequest()),
            new NavOption("Main menu", new MainMenuPageRequest())
            ]);
    }

    public override PageRequest? Update()
    {
        var input = Console.ReadKey().Key;
        return Menu.HandleInput(input);
    }
}
