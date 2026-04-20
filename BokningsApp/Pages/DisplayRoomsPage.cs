using BokningsApp.Requests;
using Entities;

namespace BokningsApp.Pages;

internal class DisplayRoomsPage : Page
{
    List<Room> Rooms { get; set; }

    public DisplayRoomsPage(List<Room> rooms)
    {
        Rooms = rooms;
    }

    public override void Draw()
    {
        foreach (var room in Rooms)
        {
            Console.WriteLine(room.Name);
        }
        Console.WriteLine("Press C to go back.");
    }

    public override PageRequest? Update()
    {
        if (Console.ReadKey().Key == ConsoleKey.C)
        {
            return new MainMenuPageRequest();
        }
        return null;
    }
}
