using WordWell.Models;

namespace WordWell.Data
{
    /// <summary>
    /// Interface for UserRepository to enable proper dependency injection and testing
    /// </summary>
    public interface IUserRepository
    {
        Task<List<User>> GetAllUsersAsync();
        List<User> GetAllUsers();
        Task<PagedResult<User>> GetUsersWithFilterAsync(UserFilterRequest filter);
        PagedResult<User> GetUsersWithFilter(UserFilterRequest filter);
        Task<User?> GetUserByIdAsync(int id);
        User? GetUserById(int id);
        Task<User?> GetUserByUsernameAsync(string username);
        User? GetUserByUsername(string username);
        Task<User> CreateUserAsync(User user);
        User CreateUser(User user);
        Task<bool> UpdateUserAsync(User user);
        bool UpdateUser(User user);
        Task<bool> DeleteUserAsync(int id);
        bool DeleteUser(int id);
        List<string> GetAllRoles();
        Task<bool> UserExistsAsync(int id);
        bool UserExists(int id);
        Task<bool> UsernameExistsAsync(string username);
        bool UsernameExists(string username);
        Task<bool> EmailExistsAsync(string email);
        bool EmailExists(string email);
    }
}
