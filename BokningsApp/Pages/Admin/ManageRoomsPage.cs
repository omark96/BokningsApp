using BokningsApp.Requests;
using BokningsApp.Requests.Admin;
using BokningsApp.UIComponents;

namespace BokningsApp.Pages.Admin;

internal class ManageRoomsPage : Page
{
    NavMenu Menu { get; set; } = null!;
    public ManageRoomsPage() { }


    public override void Draw()
    {
        Menu.Draw();
    }
    public override void Init()
    {
        Menu = new NavMenu([
            new NavOption("New room", new CreateRoomFormRequest()),
            new NavOption("Back", new AdminMenuRequest()),
        ]);
    }

    public override PageRequest? Update()
    {
        var input = Console.ReadKey().Key;
        return Menu.HandleInput(input);
    }
}
