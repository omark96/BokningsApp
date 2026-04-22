namespace Services.DTOs;

public class BookingSlotDto
{
    public bool IsBooked { get; set; }
    public string? UserName { get; set; }
    public int UserId { get; set; }
    public DateOnly Date { get; set; }
}