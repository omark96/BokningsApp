using Entities.Enums;

namespace Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public UserRole Role { get; set; }
    public ICollection<Booking> Bookings { get; set; } = [];
}
