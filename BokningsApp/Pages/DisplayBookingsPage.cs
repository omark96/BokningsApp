using BokningsApp.Requests;
using Services.DTOs;

namespace BokningsApp.Pages;

internal class DisplayBookingsPage : Page
{
    private readonly List<RoomWeeklyRowDto> _weeklyRows;
    private readonly int _year;
    private readonly int _week;
    private bool _weekSelected;
    private int _dayIndex;
    private int _roomIndex;

    private BookingSlotDto SelectedSlot => _weeklyRows[_roomIndex].BookingSlots[_dayIndex];

    public DisplayBookingsPage(List<RoomWeeklyRowDto> weeklyRows, int year, int week)
    {
        _weeklyRows = weeklyRows;
        _year = year;
        _week = week;
    }

    public override void Draw()
    {
        int innerWidth = 90;
        Console.WriteLine($"┌{new string('─', innerWidth)}┐");
        string title = $"<- {_year} - v.{_week} ->";
        Console.WriteLine($"│{title.PadLeft((innerWidth + title.Length) / 2).PadRight(innerWidth)}│");
        Console.WriteLine($"├{new string('─', innerWidth)}┤");
        Console.WriteLine($"│{"".PadRight(15)}{"Monday".PadRight(15)}{"Tuesday".PadRight(15)}{"Wednesday".PadRight(15)}{"Thursday".PadRight(15)}{"Friday".PadRight(15)}│");
        foreach (var row in _weeklyRows)
        {
            Console.WriteLine($"├{new string('─', innerWidth)}┤");
            Console.Write($"│{row.RoomName.PadRight(15)}");
            foreach (var slot in row.BookingSlots)
            {
                if (slot == SelectedSlot && _weekSelected)
                {
                    if (slot.IsBooked)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkRed;
                    }
                    else
                    {
                        Console.BackgroundColor = ConsoleColor.DarkGray;
                    }
                }
                if (slot.IsBooked)
                {
                    Console.Write($"{slot.BookerName.PadRight(15)}");
                }
                else
                {
                    Console.Write("Free".PadRight(15));
                }
                Console.ResetColor();
            }
            Console.WriteLine("│");
        }
        Console.WriteLine($"└{new string('─', innerWidth)}┘");
    }

    public override PageRequest? Update()
    {
        var input = Console.ReadKey().Key;
        if (_weekSelected)
        {
            if (input == ConsoleKey.LeftArrow)
            {
                _dayIndex = int.Max(_dayIndex - 1, 0);

            }
            else if (input == ConsoleKey.RightArrow)
            {
                _dayIndex = int.Min(_dayIndex + 1, 4);
            }
            else if (input == ConsoleKey.UpArrow)
            {
                _roomIndex = int.Max(_roomIndex - 1, 0);
            }
            else if (input == ConsoleKey.DownArrow)
            {
                _roomIndex = int.Min(_roomIndex + 1, _weeklyRows.Count - 1);
            }
        }
        else
        {
            if (input == ConsoleKey.C)
            {
                return new MainMenuPageRequest();
            }
            else if (input == ConsoleKey.LeftArrow)
            {
                return new DisplayBookingsRequest(_year, _week - 1);
            }
            else if (input == ConsoleKey.RightArrow)
            {
                return new DisplayBookingsRequest(_year, _week + 1);
            }
            else if (input == ConsoleKey.Enter)
            {
                _weekSelected = true;
                _dayIndex = 0;
                _roomIndex = 0;
            }
        }
        return null;
    }
}
