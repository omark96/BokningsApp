using BokningsApp.Requests;
using Services.DTOs;

namespace BokningsApp.Pages;

internal class DisplayBookingsPage : Page
{
    private readonly WeeklyGridDto _grid;
    private readonly int _year;
    private readonly int _week;
    private bool _weekSelected;
    private int _dayIndex;
    private int _roomIndex;

    private BookingSlotDto SelectedSlot => _grid.Rows[_roomIndex].BookingSlots[_dayIndex];

    public DisplayBookingsPage(WeeklyGridDto grid)
    {
        _grid = grid;
        _year = grid.Year;
        _week = grid.Week;
    }

    public override void Draw()
    {
        int innerWidth = 90;
        Console.WriteLine($"┌{new string('─', innerWidth)}┐");
        string title = $"<- {_year} - v.{_week} ->";
        Console.WriteLine($"│{title.PadLeft((innerWidth + title.Length) / 2).PadRight(innerWidth)}│");
        Console.WriteLine($"├{new string('─', innerWidth)}┤");
        Console.WriteLine($"│{"".PadRight(15)}{"Monday".PadRight(15)}{"Tuesday".PadRight(15)}{"Wednesday".PadRight(15)}{"Thursday".PadRight(15)}{"Friday".PadRight(15)}│");
        foreach (var row in _grid.Rows)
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
            switch (input)
            {
                case ConsoleKey.LeftArrow:
                    _dayIndex = int.Max(_dayIndex - 1, 0);
                    break;
                case ConsoleKey.RightArrow:
                    _dayIndex = int.Min(_dayIndex + 1, 4);
                    break;
                case ConsoleKey.UpArrow:
                    _roomIndex = int.Max(_roomIndex - 1, 0);
                    break;
                case ConsoleKey.DownArrow:
                    _roomIndex = int.Min(_roomIndex + 1, _grid.Rows.Count - 1);
                    break;
                case ConsoleKey.Enter:
                    if (!SelectedSlot.IsBooked)
                    {
                        return new BookingFormRequest(_grid.Rows[_roomIndex].RoomId, SelectedSlot.Date);
                    }
                    break;
                case ConsoleKey.C:
                    _weekSelected = false;
                    break;
            }
            return null;
        }
        switch (input)
        {
            case ConsoleKey.C:
                return new MainMenuPageRequest();

            case ConsoleKey.LeftArrow:
                return new DisplayBookingsRequest(_year, _week - 1);

            case ConsoleKey.RightArrow:
                return new DisplayBookingsRequest(_year, _week + 1);
            case ConsoleKey.Enter:
                _weekSelected = true;
                _dayIndex = 0;
                _roomIndex = 0;
                break;
            default:
                return null;

        }
        return null;
    }
}
