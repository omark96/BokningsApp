using BokningsApp.Requests;
using BokningsApp.Requests.Auth;
using BokningsApp.UIComponents.Form;

namespace BokningsApp.Pages.Auth;

internal class LogoutPage : Page
{
    private Form Form { get; set; } = null!;
    private bool ShouldReturn { get; set; }
    private bool ShouldLogout { get; set; }
    public LogoutPage()
    {
    }

    public override void Draw()
    {
        Console.WriteLine("Do you want to logout?");
        Form.Draw();
    }

    public override void Init()
    {
        Form = new Form(
        [],
        [
            new Button("Yes", () => ShouldLogout = true),
            new Button("No", () => ShouldReturn = true)
        ]
    );
    }

    public override PageRequest? Update()
    {
        ConsoleKeyInfo input = Console.ReadKey(true);
        Form.HandleInput(input);
        if (ShouldReturn)
        {
            return new MainMenuPageRequest();
        }
        if (ShouldLogout)
        {
            return new LogoutRequest();
        }
        return null;
    }
}
