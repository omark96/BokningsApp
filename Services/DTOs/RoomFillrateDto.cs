namespace Services.DTOs;

public class RoomFillrateDto
{
    public List<RoomFillRateRowDto> Rows { get; set; } = [];
    public int Year { get; set; }
    public int Week { get; set; }
    public int TotalSlots { get; set; }
    public int FilledSlots { get; set; }
    public double PercentFillRate { get; set; }
}
