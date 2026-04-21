namespace Entities;

public class Booking
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public int UserId { get; set; }
    public int RoomId { get; set; }
    public User User { get; set; } = null!;
    public Room Room { get; set; } = null!;
}
