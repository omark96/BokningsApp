using Services.DTOs;

namespace Services.Interfaces;

public interface IAuthService
{
    public Task<UserDto> CreateUserAsync(UserDetailsDto userDetails);
    public Task<UserDto?> LoginUser(string userName, string password);
}