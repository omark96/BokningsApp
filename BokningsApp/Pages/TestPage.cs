using BokningsApp.Requests;
using Entities;

namespace BokningsApp.Pages;

internal class TestPage : Page
{
    private readonly Room? _room;
    public TestPage(Room? room)
    {
        _room = room;
    }

    public override void Draw()
    {
        Console.WriteLine(_room?.Name ?? "No room found");
    }

    public override PageRequest? Update()
    {
        char input = Console.ReadKey(true).KeyChar;
        if (int.TryParse(input.ToString(), out int id))
        {
            return new MainMenuPageRequest();
        }
        return null;
    }
}
