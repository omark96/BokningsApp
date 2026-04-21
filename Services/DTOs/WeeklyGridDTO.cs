namespace Services.DTOs;

public class WeeklyGridDto
{
    public int Year { get; set; }
    public int Week { get; set; }
    public List<RoomWeeklyRowDto> Rows { get; set; } = [];
}
