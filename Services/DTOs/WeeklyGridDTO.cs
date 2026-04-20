namespace Services.DTOs;


public class RoomWeeklyRowDto
{
    public int RoomId { get; set; }
    public string RoomName { get; set; } = null!;
    public List<BookingSlotDto> BookingSlots { get; set; } = [];
}
