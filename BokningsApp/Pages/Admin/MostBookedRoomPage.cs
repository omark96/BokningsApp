using BokningsApp.Requests;
using BokningsApp.Requests.Admin;
using BokningsApp.UIComponents.Form;
using Services.DTOs;

namespace BokningsApp.Pages.Admin;

internal class MostBookedRoomPage : Page
{
    public MostBookedRoomsDto Rooms { get; }
    public Table<MostBookedRoomRowDto> Table { get; set; } = null!;
    public int Year;
    public int Week;

    public MostBookedRoomPage(MostBookedRoomsDto rooms, int year, int week)
    {
        Rooms = rooms;
        Year = rooms.Year;
        Week = rooms.Week;
    }

    public override void Draw()
    {
        Table.Draw();
    }

    public override PageRequest? Update()
    {
        var input = Console.ReadKey().Key;
        switch (input)
        {
            case ConsoleKey.LeftArrow:
                return new MostBookedRoomRequest(Year, Week - 1);
            case ConsoleKey.RightArrow:
                return new MostBookedRoomRequest(Year, Week + 1);
            case ConsoleKey.C:
                return new AdminMenuRequest();
            default:
                return null;
        }
    }
    public override void Init()
    {
        string title = $"{Year}, {Week}";
        string header =
            $"{"#".PadRight(3)}" +
            $"{"Room name".PadRight(20)}" +
            $"{"Count".PadRight(10)}";

        Table = new(
            title,
            header,
            Rooms.Rows,
            (r, i) => $"{(i + 1).ToString().PadRight(3)}{r.RoomName.PadRight(20)}{r.Count.ToString().PadRight(10)}"
            );
    }
}
