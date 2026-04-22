using Entities.Enums;

namespace Entities;

public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = null!;
    public string Password { get; set; } = null!;
    public UserProfile UserProfile { get; set; } = null!;
    public UserRole Role { get; set; }
    public ICollection<Booking> Bookings { get; set; } = [];
}
