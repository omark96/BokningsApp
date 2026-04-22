using Entities;
using Entities.Enums;
using Services.DTOs;
using Services.Interfaces;

namespace Services;

public class AuthService(IUserRepository userRepository) : IAuthService
{
    public async Task<UserDto> CreateUserAsync(UserDetailsDto userDetails)
    {
        string userName = userDetails.UserName;
        string password = userDetails.Password;
        string name = userDetails.Name;
        string phoneNumber = userDetails.PhoneNumber;
        string email = userDetails.Email;

        User? existingUser = await userRepository.GetByUniqueFieldsAsync(userName, phoneNumber, email);
        if (existingUser != null)
        {
            if (existingUser.UserName == userName)
            {
                throw new Exception("User name already taken");
            }
            if (existingUser.UserProfile.PhoneNumber == phoneNumber)
            {
                throw new Exception("Phone number already registered to a user");
            }
            if (existingUser.UserProfile.Email == email)
            {
                throw new Exception("Email already registered to a user");
            }
        }

        User user = new User
        {
            UserName = userName,
            Password = password,
            Role = UserRole.User,
            UserProfile = new UserProfile
            {
                Name = name,
                PhoneNumber = phoneNumber,
                Email = email
            }
        };
        await userRepository.AddUserAsync(user);

        return new UserDto()
        {
            UserId = user.Id,
            Role = user.Role,
            UserName = user.UserName,
            Name = user.UserProfile.Name,
            PhoneNumber = user.UserProfile.PhoneNumber,
            Email = user.UserProfile.Email
        };
    }

    public async Task<UserDto?> LoginUser(string userName, string password)
    {
        User? user = await userRepository.GetUserByUserNameAsync(userName);
        if (user == null)
        {
            return null;
        }
        if (user.Password != password)
        {
            return null;
        }
        return new UserDto
        {
            UserId = user.Id,
            Role = user.Role,
            UserName = user.UserName,
            Name = user.UserProfile.Name,
            PhoneNumber = user.UserProfile.PhoneNumber,
            Email = user.UserProfile.Email
        };
    }
}
