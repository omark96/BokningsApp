using BokningsApp.Requests;
using BokningsApp.Requests.Auth;
using BokningsApp.UIComponents.Form;

namespace BokningsApp.Pages.Auth;

internal class LoginPage : Page
{
    private Form Form { get; set; } = null!;
    private string _userName = string.Empty;
    private string _password = string.Empty;
    private bool ShouldReturn { get; set; }
    private bool ShouldSave { get; set; }
    public LoginPage() { }


    public override void Draw()
    {
        Console.WriteLine("Please enter your login information");
        Form.Draw();
    }
    public override void Init()
    {
        Form = new Form(
            [
                new TextInput("Username", _userName, isRequired: true),
                new TextInput("Password", _password, isRequired: true, isSecret: true)
            ],
            [
                new Button("Back", () => ShouldReturn = true),
                new Button("Login", () => ShouldSave = true)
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
        if (ShouldSave && Form.IsAllInputValid())
        {
            var userNameInput = (TextInput)Form.Items[0];
            _userName = userNameInput.GetParsedValue() ?? "";
            var passwordInput = (TextInput)Form.Items[1];
            _password = passwordInput.GetParsedValue() ?? "";
            return new LoginAttemptRequest(_userName, _password);
        }
        ShouldSave = false;
        return null;
    }
}
