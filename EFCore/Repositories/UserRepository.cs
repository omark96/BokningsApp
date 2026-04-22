using Entities;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;

namespace EFCore.Repositories;

public class UserRepository(BookingDBContext context) : IUserRepository
{
    public async Task AddUserAsync(User user)
    {
        await context.AddAsync(user);
        await context.SaveChangesAsync();
    }

    public Task<List<User>> GetAllUsersAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<User?> GetByUniqueFieldsAsync(string userName, string phoneNumber, string email)
    {
        return await context.Users
            .Include(u => u.UserProfile)
            .FirstOrDefaultAsync(
            u => u.UserName == userName ||
            u.UserProfile.PhoneNumber == phoneNumber ||
            u.UserProfile.Email == email
            );
    }

    public async Task<User?> GetUserAsync(int userId)
    {
        return await context.Users
            .Include(u => u.UserProfile)
            .FirstOrDefaultAsync(u => u.Id == userId);
    }

    public async Task<User?> GetUserByUserNameAsync(string userName)
    {
        return await context.Users
            .Include(u => u.UserProfile)
            .FirstOrDefaultAsync(u => u.UserName == userName);
    }
}
