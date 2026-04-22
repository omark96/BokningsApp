using Entities.Enums;

namespace Services.DTOs;

public class UserDto
{
    public int UserId { get; set; }
    public UserRole Role { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
