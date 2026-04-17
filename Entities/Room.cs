namespace Entities;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = [];
}
