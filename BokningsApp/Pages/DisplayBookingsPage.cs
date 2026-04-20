using BokningsApp.Requests;
using Services.DTOs;

namespace BokningsApp.Pages;

internal class DisplayBookingsPage : Page
{
    private readonly List<RoomWeeklyRowDto> weeklyRows;
    private readonly int year;
    private readonly int week;

    public DisplayBookingsPage(List<RoomWeeklyRowDto> weeklyRows, int year, int week)
    {
        this.weeklyRows = weeklyRows;
        this.year = year;
        this.week = week;
    }

    public override void Draw()
    {
        int innerWidth = 90;
        Console.WriteLine($"┌{new string('─', innerWidth)}┐");
        string title = $"<- {year} - {week} ->";
        Console.WriteLine($"│{title.PadLeft((innerWidth + title.Length) / 2).PadRight(innerWidth)}│");
        Console.WriteLine($"├{new string('─', innerWidth)}┤");
        Console.WriteLine($"│{"".PadRight(15)}{"Monday".PadRight(15)}{"Tuesday".PadRight(15)}{"Wednesday".PadRight(15)}{"Thursday".PadRight(15)}{"Friday".PadRight(15)}│");
        foreach (var row in weeklyRows)
        {
            Console.WriteLine($"├{new string('─', innerWidth)}┤");
            Console.Write($"│{row.RoomName.PadRight(15)}");
            foreach (var slot in row.BookingSlots)
            {
                if (slot.IsBooked)
                {
                    Console.Write($"{slot.BookerName.PadRight(15)}");
                }
                else
                {
                    Console.Write("Free".PadRight(15));
                }
            }
            Console.WriteLine("│");
        }
        Console.WriteLine($"└{new string('─', innerWidth)}┘");
    }

    public override PageRequest? Update()
    {
        Console.ReadKey();
        return null;
    }
}
