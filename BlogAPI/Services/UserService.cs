using BlogAPI.Models;
using BlogAPI.Repositories;

namespace BlogAPI.Services.Interfaces;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> UserExists(string username)
    {
        return await _userRepository.UserExists(username);
    }

    public async Task<bool> VerifyPasswordAsync(string username, string password)
    {
        var user = await _userRepository.GetUserByUsernameAsync(username);
        
        if (user is null)
            return false;

        return BCrypt.Net.BCrypt.Verify(password, user.Password);
    }

    public async Task CreateUserAsync(User user)
    {
        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(user.Password);

        user.Password = hashedPassword;
        await _userRepository.CreateUserAsync(user);
    }

    public async Task<IEnumerable<User>> GetUsersAsync()
    {
        return await _userRepository.GetUsers();
    }
}
