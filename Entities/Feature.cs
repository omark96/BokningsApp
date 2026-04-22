namespace Entities;

public class Feature
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    public ICollection<Room> Rooms { get; set; } = [];
}
