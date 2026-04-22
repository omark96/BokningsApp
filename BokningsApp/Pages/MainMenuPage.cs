using BokningsApp.Requests;
using BokningsApp.Requests.Admin;
using BokningsApp.Requests.Auth;
using BokningsApp.UIComponents;
using Entities.Enums;

namespace BokningsApp.Pages;

internal class MainMenuPage : Page
{
    NavMenu Menu { get; set; } = null!;

    public MainMenuPage() { }

    public override void Draw()
    {
        Menu.Draw();
    }

    public override PageRequest? Update()
    {
        var input = Console.ReadKey().Key;
        return Menu.HandleInput(input);
    }

    public override void Init()
    {
        List<NavOption> navOptions = new();

        if (User == null)
        {
            navOptions.Add(new NavOption("Login", new LoginPageRequest()));
            navOptions.Add(new NavOption("Register", new RegisterPageRequest()));
        }
        else
        {
            navOptions.Add(new NavOption("Display bookings", new DisplayBookingsRequest()));
            navOptions.Add(new NavOption("Display your bookings", new DisplayUserBookingsRequest()));
            if (User.Role == UserRole.Admin)
            {
                navOptions.Add(new NavOption("Admin", new AdminMenuRequest()));
            }
            navOptions.Add(new NavOption("Logout", new LogoutPageRequest()));
        }
        Menu = new NavMenu(navOptions);
    }
}
