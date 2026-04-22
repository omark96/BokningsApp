namespace Services.DTOs;

public class BookingDto
{
    public int BookingId { get; set; }
    public string BookerName { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
}
