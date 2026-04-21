namespace Services.DTOs;

public class BookingSlotDto
{
    public bool IsBooked { get; set; }
    public string? BookerName { get; set; }
    public DateOnly Date { get; set; }
}