namespace Entities;

public class Booking
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public int BookerId { get; set; }
    public int RoomId { get; set; }
    public Booker Booker { get; set; } = null!;
    public Room Room { get; set; } = null!;
}
