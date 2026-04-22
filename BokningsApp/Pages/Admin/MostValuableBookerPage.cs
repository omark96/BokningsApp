using BokningsApp.Requests;
using BokningsApp.Requests.Admin;
using BokningsApp.UIComponents.Form;
using Services.DTOs;

namespace BokningsApp.Pages.Admin;

internal class MostValuableBookerPage : Page
{
    public List<MostValuableBookerDto> Bookers { get; set; }
    public Table<MostValuableBookerDto> Table { get; set; } = null!;
    public MostValuableBookerPage(List<MostValuableBookerDto> bookers)
    {
        Bookers = bookers;
    }

    public override void Draw()
    {
        Table.Draw();
    }

    public override PageRequest? Update()
    {
        if (Console.ReadKey().Key == ConsoleKey.C)
        {
            return new AdminMenuRequest();
        }
        return null;
    }

    public override void Init()
    {
        string title = $"Most valuable bookers";
        string header =
            $"{"#".PadRight(3)}" +
            $"{"Name".PadRight(20)}" +
            $"{"Count".PadRight(10)}";

        Table = new(
            title,
            header,
            Bookers,
            (r, i) => $"{(i + 1).ToString().PadRight(3)}{r.Name.PadRight(20)}{r.Count.ToString().PadRight(10)}"
            );
    }
}
