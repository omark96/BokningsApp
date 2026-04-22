using Entities;

namespace Services.Interfaces;

public interface IUserRepository
{
    Task AddUserAsync(User user);
    public Task<User?> GetByUniqueFieldsAsync(string userName, string phoneNumber, string email);
    public Task<User?> GetUserAsync(int userId);
    public Task<User?> GetUserByUserNameAsync(string userName);
}
