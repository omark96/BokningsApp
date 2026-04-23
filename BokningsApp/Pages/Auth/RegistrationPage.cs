using BokningsApp.Requests;
using BokningsApp.Requests.Auth;
using BokningsApp.UIComponents.Form;
using Microsoft.IdentityModel.Tokens;
using Services.DTOs;

namespace BokningsApp.Pages.Auth;

internal class RegistrationPage : Page
{
    private Form Form { get; set; } = null!;
    private string _userName = string.Empty;
    private string _name = string.Empty;
    private string _password = string.Empty;
    private string _phoneNumber = string.Empty;
    private string _email = string.Empty;
    private string _errorMessage = string.Empty;
    private bool ShouldReturn { get; set; }
    private bool ShouldSave { get; set; }

    public RegistrationPage(UserDetailsDto? userDetails = null, string errorMessage = "")
    {
        if (userDetails != null)
        {
            _userName = userDetails.UserName;
            _name = userDetails.Name;
            _password = userDetails.Password;
            _phoneNumber = userDetails.PhoneNumber;
            _email = userDetails.Email;
        }
        _errorMessage = errorMessage;
    }


    public override void Draw()
    {
        Console.WriteLine("Please enter your information");
        Form.Draw();
        if (!_errorMessage.IsNullOrEmpty())
        {
            Console.WriteLine();
            Console.WriteLine(_errorMessage);
        }
    }

    public override void Init()
    {
        Form = new Form(
        [
            new TextInput("Username", _userName, isRequired: true),
            new TextInput("Password", _password, isRequired: true, isSecret: true),
            new TextInput("Name", _name, isRequired: true),
            new TextInput("Phone number", _phoneNumber, isRequired: true),
            new TextInput("Email", _email, isRequired: true),
        ],
        [
            new Button("Back", () => ShouldReturn = true),
            new Button("Register", () => ShouldSave = true)
        ]
    );
    }

    public override PageRequest? Update()
    {
        ConsoleKeyInfo input = Console.ReadKey(true);
        Form.HandleInput(input);
        if (ShouldReturn)
        {
            return new DisplayBookingsRequest();
        }
        if (ShouldSave && Form.IsAllInputValid())
        {
            var userNameInput = (TextInput)Form.Items[0];
            _userName = userNameInput.GetParsedValue() ?? "";
            var passwordInput = (TextInput)Form.Items[1];
            _password = passwordInput.GetParsedValue() ?? "";
            var nameInput = (TextInput)Form.Items[2];
            _name = nameInput.GetParsedValue() ?? "";
            var phoneNumberInput = (TextInput)Form.Items[3];
            _phoneNumber = phoneNumberInput.GetParsedValue() ?? "";
            var emailInput = (TextInput)Form.Items[4];
            _email = emailInput.GetParsedValue() ?? "";
            UserDetailsDto userDetails = new UserDetailsDto
            {
                UserName = _userName,
                Password = _password,
                Name = _name,
                PhoneNumber = _phoneNumber,
                Email = _email
            };
            return new RegisterUserRequest(userDetails);
        }
        ShouldSave = false;
        return null;
    }
}
