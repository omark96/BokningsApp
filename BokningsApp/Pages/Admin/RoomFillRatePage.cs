using BokningsApp.Requests;
using BokningsApp.Requests.Admin;
using BokningsApp.UIComponents.Form;
using Services.DTOs;

namespace BokningsApp.Pages.Admin;

internal class RoomFillRatePage : Page
{
    public RoomFillrateDto RoomFillrateDto { get; set; }
    public Table<RoomFillRateRowDto> Table { get; set; } = null!;
    public RoomFillRatePage(RoomFillrateDto roomFillrateDto)
    {
        RoomFillrateDto = roomFillrateDto;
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
                return new RoomFillrateRequest(RoomFillrateDto.Year, RoomFillrateDto.Week - 1);
            case ConsoleKey.RightArrow:
                return new RoomFillrateRequest(RoomFillrateDto.Year, RoomFillrateDto.Week + 1);
            case ConsoleKey.C:
                return new AdminMenuRequest();
            default:
                return null;
        }
    }

    public override void Init()
    {
        int year = RoomFillrateDto.Year;
        int week = RoomFillrateDto.Week;
        string title = $"{year}-{week}";
        string header =
            $"{"#".PadRight(3)}" +
            $"{"Room name".PadRight(20)}" +
            $"{"Booked Days".PadRight(15)}" +
            $"{"Total Slots".PadRight(15)}" +
            $"{"Fillrate (%)".PadRight(20)}";

        Table = new(
            title,
            header,
            RoomFillrateDto.Rows,
            (r, i) =>
                $"{(i + 1).ToString().PadRight(3)}" +
                $"{r.RoomName.PadRight(20)}" +
                $"{r.BookedSlots.ToString().PadRight(15)}" +
                $"{r.TotalSlots.ToString().PadRight(15)}" +
                $"{r.PercentFillRate.ToString().PadRight(20)}"
            );
    }
}
