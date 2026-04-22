namespace Services.DTOs;

public class RoomFillRateRowDto
{
    public string RoomName { get; set; } = string.Empty;
    public int BookedSlots { get; set; }
    public int TotalSlots { get; set; }
    public double PercentFillRate { get; set; }

}
