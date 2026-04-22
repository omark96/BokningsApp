using Entities;

namespace Services.Interfaces;

public interface IUserRepository
{
    Task AddUserAsync(User user);
    Task<List<User>> GetAllUsersAsync();
    public Task<User?> GetByUniqueFieldsAsync(string userName, string phoneNumber, string email);
    public Task<User?> GetUserAsync(int userId);
    public Task<User?> GetUserByUserNameAsync(string userName);
}
