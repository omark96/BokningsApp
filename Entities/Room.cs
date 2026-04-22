namespace Entities;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int Seats { get; set; }

    public ICollection<Booking> Bookings { get; set; } = [];
    public ICollection<Feature> Features { get; set; } = [];
}
