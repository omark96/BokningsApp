using BokningsApp.Requests;

namespace BokningsApp.Pages.System;

internal class MessagePage : Page
{
    public string Message { get; }
    public MessagePage(string message)
    {
        Message = message;
    }
    public override void Draw()
    {
        Console.WriteLine(Message);
        Console.WriteLine();
        Console.WriteLine("Press ENTER to go back to the menu");
    }

    public override PageRequest? Update()
    {
        if (Console.ReadKey().Key == ConsoleKey.Enter)
        {
            return new MainMenuPageRequest();
        }
        return null;
    }
}
